package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerPlayer;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.MenuProvider;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.state.BlockState;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.event.entity.living.LivingIncomingDamageEvent;
import net.neoforged.neoforge.event.entity.player.PlayerEvent;
import net.neoforged.neoforge.event.entity.player.PlayerInteractEvent;
import net.neoforged.neoforge.event.level.BlockEvent;
import net.neoforged.neoforge.event.level.ExplosionEvent;

import java.util.Map;
import java.util.UUID;
import java.util.concurrent.ConcurrentHashMap;

/** Protection rules: claims, spawn safety, PvP grace. */
@EventBusSubscriber(modid = WatermeloniaWarfront.MOD_ID)
public final class WarfrontEvents {
    private static final Map<UUID, Long> RESPAWN_GRACE = new ConcurrentHashMap<>();

    private WarfrontEvents() {
    }

    private static void deny(Player player, TerritoryCoreBlockEntity claim) {
        player.displayClientMessage(Component.literal("Protected territory of " + claim.getOwnerName()
                + " (tier " + claim.getTier() + "). Breach it first."), true);
    }

    @SubscribeEvent
    public static void onBreak(BlockEvent.BreakEvent event) {
        if (!(event.getLevel() instanceof Level level) || level.isClientSide()) {
            return;
        }
        BlockPos worldPos = com.watermelonia.warfront.compat.SableBridge.toWorldPos(level, event.getPos());
        TerritoryCoreBlockEntity claim = TerritoryManager.claimAt(level, worldPos);
        if (claim != null && !claim.canModify(event.getPlayer())) {
            event.setCanceled(true);
            deny(event.getPlayer(), claim);
        }
    }

    @SubscribeEvent
    public static void onPlace(BlockEvent.EntityPlaceEvent event) {
        if (!(event.getLevel() instanceof Level level) || level.isClientSide()) {
            return;
        }
        BlockState placed = event.getPlacedBlock();
        BlockPos pos = event.getPos();

        if (placed.getBlock() instanceof BreachChargeBlock) {
            if (TerritoryManager.inSpawn(level, pos) && event.getEntity() instanceof Player p) {
                p.displayClientMessage(Component.literal("Breach charges do nothing in the spawn zone."), true);
            }
            return;
        }

        if (placed.getBlock() instanceof TerritoryCoreBlock newCore) {
            int radius = WarfrontConfig.RADIUS[Math.min(3, newCore.getTier() - 1)];
            for (TerritoryCoreBlockEntity other : TerritoryManager.cores(level)) {
                if (!other.isActive()) {
                    continue;
                }
                int dx = Math.abs(other.getBlockPos().getX() - pos.getX());
                int dz = Math.abs(other.getBlockPos().getZ() - pos.getZ());
                boolean overlaps = Math.max(dx, dz) <= radius + other.getRadius();
                boolean sameOwner = event.getEntity() instanceof Player p && other.isMember(p.getUUID());
                if (overlaps && !sameOwner) {
                    event.setCanceled(true);
                    if (event.getEntity() instanceof Player p) {
                        p.displayClientMessage(Component.literal("Too close to the territory of " + other.getOwnerName() + "."), true);
                    }
                    return;
                }
            }
            return;
        }

        TerritoryCoreBlockEntity claim = TerritoryManager.claimAt(level, pos);
        if (claim != null && event.getEntity() instanceof Player player && !claim.canModify(player)) {
            event.setCanceled(true);
            deny(player, claim);
        }
    }

    @SubscribeEvent
    public static void onUse(PlayerInteractEvent.RightClickBlock event) {
        Level level = event.getLevel();
        if (level.isClientSide()) {
            return;
        }
        BlockPos pos = event.getPos();
        if (level.getBlockState(pos).getBlock() instanceof TerritoryCoreBlock) {
            return;
        }
        if (!(level.getBlockEntity(pos) instanceof MenuProvider)) {
            return;
        }
        TerritoryCoreBlockEntity claim = TerritoryManager.claimAt(level, pos);
        if (claim != null && !claim.canModify(event.getEntity())) {
            event.setCanceled(true);
            event.setCancellationResult(InteractionResult.FAIL);
            deny(event.getEntity(), claim);
        }
    }

    @SubscribeEvent
    public static void onExplosion(ExplosionEvent.Detonate event) {
        Level level = event.getLevel();
        if (level.isClientSide()) {
            return;
        }
        event.getAffectedBlocks().removeIf(pos -> WarfrontProtection.isProtectedFromExplosion(level, pos));
    }

    @SubscribeEvent
    public static void onRespawn(PlayerEvent.PlayerRespawnEvent event) {
        if (event.getEntity() instanceof ServerPlayer player) {
            RESPAWN_GRACE.put(player.getUUID(), player.level().getGameTime() + WarfrontConfig.RESPAWN_GRACE_TICKS);
        }
    }

    @SubscribeEvent
    public static void onDamage(LivingIncomingDamageEvent event) {
        if (!(event.getEntity() instanceof ServerPlayer victim)) {
            return;
        }
        if (!(event.getSource().getEntity() instanceof ServerPlayer attacker) || attacker == victim) {
            return;
        }
        Level level = victim.level();
        if (TerritoryManager.inSpawn(level, victim.blockPosition()) || TerritoryManager.inSpawn(level, attacker.blockPosition())) {
            event.setCanceled(true);
            attacker.displayClientMessage(Component.literal("PvP is disabled at spawn."), true);
            return;
        }
        long now = level.getGameTime();
        Long victimGrace = RESPAWN_GRACE.get(victim.getUUID());
        if (victimGrace != null && victimGrace > now) {
            event.setCanceled(true);
            attacker.displayClientMessage(Component.literal("That player just respawned and is protected for a moment."), true);
            return;
        }
        // Attacking ends your own respawn grace.
        RESPAWN_GRACE.remove(attacker.getUUID());
    }

    @SubscribeEvent
    public static void onDeath(net.neoforged.neoforge.event.entity.living.LivingDeathEvent event) {
        if (!(event.getEntity() instanceof ServerPlayer victim)) {
            return;
        }
        if (!(event.getSource().getEntity() instanceof ServerPlayer killer) || killer == victim) {
            return;
        }
        // Drop a stamped Sovereign Dog Tag redeemable at any Bounty Board for Diamonds
        int bounty = TerritoryManager.inSpawn(victim.level(), victim.blockPosition()) ? 1 : 3;
        net.minecraft.world.item.ItemStack tag =
                com.watermelonia.arsenal.SovereignDogTagItem.createForKill(victim.getGameProfile().getName(), bounty);
        victim.spawnAtLocation(tag);
    }
}

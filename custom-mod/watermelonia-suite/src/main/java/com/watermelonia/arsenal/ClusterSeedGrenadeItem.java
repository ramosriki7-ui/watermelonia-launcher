package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryCoreBlockEntity;
import com.watermelonia.warfront.TerritoryManager;
import com.watermelonia.warfront.WarfrontProtection;
import com.watermelonia.warfront.compat.SableBridge;
import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResultHolder;
import net.minecraft.world.entity.EntityType;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.entity.projectile.ThrowableItemProjectile;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;
import net.minecraft.world.phys.HitResult;
import net.minecraft.world.phys.Vec3;

import java.util.List;

/**
 * Throwable PvP cluster seed grenade (Tier 2).
 * Respects spawn safe zones, unbreached claims, and Create Aeronautics / Sable ship positions.
 */
public class ClusterSeedGrenadeItem extends Item {
    public ClusterSeedGrenadeItem(Properties properties) {
        super(properties);
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        level.playSound(null, player.blockPosition(), SoundEvents.SNOWBALL_THROW, SoundSource.PLAYERS,
                0.5f, 0.4f / (level.getRandom().nextFloat() * 0.4f + 0.8f));

        if (level instanceof ServerLevel serverLevel) {
            SeedGrenadeProjectile proj = new SeedGrenadeProjectile(serverLevel, player);
            proj.setItem(stack.copyWithCount(1));
            proj.shootFromRotation(player, player.getXRot(), player.getYRot(), 0.0f, 1.45f, 1.0f);
            serverLevel.addFreshEntity(proj);
        }

        if (!player.getAbilities().instabuild) {
            stack.shrink(1);
        }
        player.getCooldowns().addCooldown(this, 40);
        return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        tooltip.add(Component.literal("Throwable cluster burst (Tier 2)").withStyle(ChatFormatting.GOLD));
        tooltip.add(Component.literal("Respects Spawn, Claims & Aeronautics Ships").withStyle(ChatFormatting.DARK_GRAY));
    }

    private static final class SeedGrenadeProjectile extends ThrowableItemProjectile {
        SeedGrenadeProjectile(ServerLevel level, Player shooter) {
            super(EntityType.SNOWBALL, shooter, level);
        }

        @Override
        protected Item getDefaultItem() {
            return ModItems.CLUSTER_SEED_GRENADE.get();
        }

        @Override
        protected void onHit(HitResult result) {
            super.onHit(result);
            if (!(level() instanceof ServerLevel serverLevel)) {
                return;
            }
            this.discard();
            BlockPos rawPos = BlockPos.containing(result.getLocation());
            BlockPos worldPos = SableBridge.toWorldPos(serverLevel, rawPos);

            if (TerritoryManager.inSpawn(serverLevel, worldPos)) {
                serverLevel.sendParticles(ParticleTypes.SMOKE, rawPos.getX() + 0.5, rawPos.getY() + 0.5, rawPos.getZ() + 0.5, 10, 0.25, 0.25, 0.25, 0.02);
                return;
            }

            serverLevel.playSound(null, rawPos, SoundEvents.GENERIC_EXPLODE.value(), SoundSource.BLOCKS, 1.6f, 1.15f);
            for (int i = 0; i < 3; i++) {
                double ox = (serverLevel.random.nextDouble() - 0.5) * 2.2;
                double oz = (serverLevel.random.nextDouble() - 0.5) * 2.2;
                serverLevel.sendParticles(ParticleTypes.FLAME, rawPos.getX() + 0.5 + ox, rawPos.getY() + 0.5, rawPos.getZ() + 0.5 + oz, 8, 0.2, 0.2, 0.2, 0.04);
                serverLevel.sendParticles(ParticleTypes.CRIT, rawPos.getX() + 0.5 + ox, rawPos.getY() + 0.6, rawPos.getZ() + 0.5 + oz, 6, 0.3, 0.2, 0.3, 0.05);
            }

            // Entity damage (respects spawn protection; no friendly block-griefing!)
            Vec3 hit = result.getLocation();
            for (LivingEntity target : serverLevel.getEntitiesOfClass(LivingEntity.class, this.getBoundingBox().inflate(4.5))) {
                if (!target.isAlive() || target == this.getOwner()) {
                    continue;
                }
                if (target instanceof Player && TerritoryManager.inSpawn(serverLevel, target.blockPosition())) {
                    continue;
                }
                if (target.position().distanceToSqr(hit) <= 20.25) {
                    target.hurt(serverLevel.damageSources().explosion(this, this.getOwner()), 5.0f);
                }
            }

            // Damage active Territory Cores in range (tier 2, obeys offline 50% reduction).
            // Fast check via TerritoryManager.cores() — zero 13x13x13 world block scan!
            for (TerritoryCoreBlockEntity core : TerritoryManager.cores(serverLevel)) {
                if (core.isActive() && !TerritoryManager.inSpawn(serverLevel, core.getBlockPos())
                        && core.getBlockPos().distSqr(worldPos) <= 36.0) {
                    core.damage(serverLevel, 150, 2);
                }
            }
        }
    }
}

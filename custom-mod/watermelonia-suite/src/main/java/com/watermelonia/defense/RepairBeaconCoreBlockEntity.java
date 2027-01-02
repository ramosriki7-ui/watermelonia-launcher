package com.watermelonia.defense;

import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.AABB;
import net.minecraft.world.phys.Vec3;

import java.util.List;

/**
 * Block entity backing {@link RepairBeaconCoreBlock}. Every 40 ticks, restores
 * 2 durability to damaged armor, mainhand, and offhand items of players within
 * 10 blocks and emits a happy-villager sparkle ring when anything is mended.
 */
public class RepairBeaconCoreBlockEntity extends BlockEntity {
    private static final int REPAIR_INTERVAL_TICKS = 40;
    private static final double RANGE = 10.0;
    private static final double RANGE_SQ = RANGE * RANGE;
    private static final int REPAIR_AMOUNT = 2;
    private static final int RING_PARTICLES = 12;
    private static final double RING_RADIUS = 0.85;

    private int tickCounter = 0;

    public RepairBeaconCoreBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.REPAIR_BEACON_CORE.get(), pos, state);
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, RepairBeaconCoreBlockEntity blockEntity) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }
        if (++blockEntity.tickCounter < REPAIR_INTERVAL_TICKS) {
            return;
        }
        blockEntity.tickCounter = 0;

        Vec3 origin = Vec3.atCenterOf(pos);
        AABB searchBox = new AABB(pos).inflate(RANGE);

        List<Player> players = serverLevel.getEntitiesOfClass(
                Player.class,
                searchBox,
                player -> player.isAlive() && !player.isSpectator() && player.distanceToSqr(origin) <= RANGE_SQ
        );
        if (players.isEmpty()) {
            return;
        }

        boolean repairedAny = false;
        for (Player player : players) {
            for (ItemStack armor : player.getInventory().armor) {
                repairedAny |= repairStack(armor);
            }
            repairedAny |= repairStack(player.getMainHandItem());
            repairedAny |= repairStack(player.getOffhandItem());
        }

        if (repairedAny) {
            for (int i = 0; i < RING_PARTICLES; i++) {
                double angle = (Math.PI * 2.0 * i) / RING_PARTICLES;
                double px = origin.x + Math.cos(angle) * RING_RADIUS;
                double pz = origin.z + Math.sin(angle) * RING_RADIUS;
                serverLevel.sendParticles(
                        ParticleTypes.HAPPY_VILLAGER, px, origin.y + 0.2, pz, 1, 0.0, 0.05, 0.0, 0.0);
            }
        }
    }

    private static boolean repairStack(ItemStack stack) {
        if (!stack.isEmpty() && stack.isDamaged()) {
            stack.setDamageValue(Math.max(0, stack.getDamageValue() - REPAIR_AMOUNT));
            return true;
        }
        return false;
    }
}

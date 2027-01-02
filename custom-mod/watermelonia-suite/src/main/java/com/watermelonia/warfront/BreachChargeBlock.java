package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.util.RandomSource;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Tiered breach charge. After a short fuse it destroys nearby blocks it is strong enough
 * to break (even inside protected claims) and damages Territory Cores in range.
 */
public class BreachChargeBlock extends Block {
    private final int tier;

    public BreachChargeBlock(Properties properties, int tier) {
        super(properties);
        this.tier = tier;
    }

    public int getTier() {
        return tier;
    }

    @Override
    protected void onPlace(BlockState state, Level level, BlockPos pos, BlockState oldState, boolean movedByPiston) {
        super.onPlace(state, level, pos, oldState, movedByPiston);
        if (!level.isClientSide() && !oldState.is(this)) {
            level.scheduleTick(pos, this, WarfrontConfig.CHARGE_FUSE_TICKS);
            level.playSound(null, pos, SoundEvents.TNT_PRIMED, SoundSource.BLOCKS, 1.0f, 0.8f);
        }
    }

    @Override
    protected void tick(BlockState state, ServerLevel level, BlockPos pos, RandomSource random) {
        level.removeBlock(pos, false);
        BlockPos worldPos = com.watermelonia.warfront.compat.SableBridge.toWorldPos(level, pos);
        if (TerritoryManager.inSpawn(level, worldPos)) {
            level.sendParticles(ParticleTypes.SMOKE, pos.getX() + 0.5, pos.getY() + 0.5, pos.getZ() + 0.5, 12, 0.2, 0.2, 0.2, 0.01);
            return;
        }
        level.explode(null, pos.getX() + 0.5, pos.getY() + 0.5, pos.getZ() + 0.5, 1.5f, Level.ExplosionInteraction.NONE);

        int r = WarfrontConfig.CHARGE_BLAST_RADIUS;
        float cap = WarfrontConfig.CHARGE_RESISTANCE_CAP[Math.min(3, tier - 1)];
        for (BlockPos p : BlockPos.betweenClosed(pos.offset(-r, -r, -r), pos.offset(r, r, r))) {
            if (p.distSqr(pos) > r * r) {
                continue;
            }
            BlockState s = level.getBlockState(p);
            if (s.isAir() || s.getDestroySpeed(level, p) < 0f || s.getBlock() instanceof TerritoryCoreBlock) {
                continue;
            }
            if (s.getBlock().getExplosionResistance() > cap) {
                continue;
            }
            level.destroyBlock(p.immutable(), true);
        }

        for (TerritoryCoreBlockEntity core : TerritoryManager.cores(level)) {
            if (core.isActive() && core.getBlockPos().distSqr(pos) <= WarfrontConfig.CHARGE_CORE_RANGE * WarfrontConfig.CHARGE_CORE_RANGE) {
                core.damage(level, WarfrontConfig.CHARGE_BASE_DAMAGE * tier, tier);
            }
        }
    }
}

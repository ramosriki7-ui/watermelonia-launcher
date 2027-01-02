package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryCoreBlock;
import com.watermelonia.warfront.TerritoryCoreBlockEntity;
import com.watermelonia.warfront.TerritoryManager;
import com.watermelonia.warfront.compat.SableBridge;
import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.util.RandomSource;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.level.block.state.StateDefinition;
import net.minecraft.world.level.block.state.properties.IntegerProperty;

/** Sticky timed Tier-3 wall breacher with escalating ticks & sparks. Respects spawn safe zone & Aeronautics ships. */
public class ArcaneBreacherChargeBlock extends Block {
    public static final IntegerProperty FUSE = IntegerProperty.create("fuse", 0, 6);

    public ArcaneBreacherChargeBlock(Properties properties) {
        super(properties);
        this.registerDefaultState(this.stateDefinition.any().setValue(FUSE, 0));
    }

    @Override
    protected void createBlockStateDefinition(StateDefinition.Builder<Block, BlockState> builder) {
        builder.add(FUSE);
    }

    @Override
    protected void onPlace(BlockState state, Level level, BlockPos pos, BlockState oldState, boolean movedByPiston) {
        super.onPlace(state, level, pos, oldState, movedByPiston);
        if (!level.isClientSide() && !oldState.is(this)) {
            level.scheduleTick(pos, this, 10);
            level.playSound(null, pos, SoundEvents.TNT_PRIMED, SoundSource.BLOCKS, 1.0f, 1.1f);
        }
    }

    @Override
    protected void tick(BlockState state, ServerLevel level, BlockPos pos, RandomSource random) {
        int fuse = state.getValue(FUSE);
        if (fuse < 6) {
            level.setBlock(pos, state.setValue(FUSE, fuse + 1), 3);
            level.playSound(null, pos, SoundEvents.NOTE_BLOCK_HAT.value(), SoundSource.BLOCKS, 0.9f, 0.8f + fuse * 0.18f);
            level.sendParticles(ParticleTypes.FLAME, pos.getX() + 0.5, pos.getY() + 0.8, pos.getZ() + 0.5, 4, 0.15, 0.15, 0.15, 0.02);
            level.sendParticles(ParticleTypes.ENCHANT, pos.getX() + 0.5, pos.getY() + 0.8, pos.getZ() + 0.5, 6, 0.25, 0.25, 0.25, 0.05);
            level.scheduleTick(pos, this, 10);
            return;
        }

        level.removeBlock(pos, false);
        BlockPos worldPos = SableBridge.toWorldPos(level, pos);
        if (TerritoryManager.inSpawn(level, worldPos)) {
            level.sendParticles(ParticleTypes.SMOKE, pos.getX() + 0.5, pos.getY() + 0.5, pos.getZ() + 0.5, 16, 0.3, 0.3, 0.3, 0.02);
            return;
        }

        level.explode(null, pos.getX() + 0.5, pos.getY() + 0.5, pos.getZ() + 0.5, 1.8f, Level.ExplosionInteraction.NONE);
        for (BlockPos p : BlockPos.betweenClosed(pos.offset(-2, -2, -2), pos.offset(2, 2, 2))) {
            if (p.distSqr(pos) > 4.0) {
                continue;
            }
            BlockState s = level.getBlockState(p);
            if (s.isAir() || s.getDestroySpeed(level, p) < 0f || s.getBlock() instanceof TerritoryCoreBlock) {
                continue;
            }
            if (s.getBlock().getExplosionResistance() <= 1200.0f) {
                level.destroyBlock(p.immutable(), true);
            }
        }
        for (TerritoryCoreBlockEntity core : TerritoryManager.cores(level)) {
            if (core.isActive() && !TerritoryManager.inSpawn(level, core.getEffectiveWorldPos())
                    && core.getEffectiveWorldPos().distSqr(worldPos) <= 64.0) {
                core.damage(level, 450, 3);
            }
        }
    }
}

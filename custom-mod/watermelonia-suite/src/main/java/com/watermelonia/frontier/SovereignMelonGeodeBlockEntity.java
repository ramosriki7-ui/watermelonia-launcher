package com.watermelonia.frontier;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Lightweight block entity backing {@link SovereignMelonGeodeBlock} so the client
 * can render an animated floating crystal spire and orbiting shards above the geode.
 */
public class SovereignMelonGeodeBlockEntity extends BlockEntity {
    public SovereignMelonGeodeBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.SOVEREIGN_MELON_GEODE.get(), pos, state);
    }
}

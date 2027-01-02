package com.watermelonia.agriculture;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Lightweight block entity backing {@link GrowthAcceleratorBlock} so the client
 * can render a Create-style rotating brass spray-arm and glowing emerald seed core animation.
 */
public class GrowthAcceleratorBlockEntity extends BlockEntity {
    public GrowthAcceleratorBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.GROWTH_ACCELERATOR.get(), pos, state);
    }
}

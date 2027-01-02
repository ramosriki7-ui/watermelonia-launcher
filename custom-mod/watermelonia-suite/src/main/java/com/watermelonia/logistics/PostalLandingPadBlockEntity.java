package com.watermelonia.logistics;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Block entity backing {@link PostalLandingPadBlock} to drive its 4 rotating
 * corner signal beacon pulses and hovering holographic landing chevron.
 */
public class PostalLandingPadBlockEntity extends BlockEntity {
    public PostalLandingPadBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.POSTAL_LANDING_PAD.get(), pos, state);
    }
}

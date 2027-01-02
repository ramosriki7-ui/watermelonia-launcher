package com.watermelonia.logistics;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

/**
 * Postal landing pad block with an associated {@link PostalLandingPadBlockEntity}
 * for its animated Create-style corner signal beacons and holographic landing chevron.
 */
public class PostalLandingPadBlock extends Block implements EntityBlock {
    public PostalLandingPadBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new PostalLandingPadBlockEntity(pos, state);
    }
}

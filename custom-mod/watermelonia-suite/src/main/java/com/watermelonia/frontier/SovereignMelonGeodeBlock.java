package com.watermelonia.frontier;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

/**
 * Sovereign Melon Geode block backed by {@link SovereignMelonGeodeBlockEntity}
 * for Create-style animated 3D crystal spire rendering.
 */
public class SovereignMelonGeodeBlock extends Block implements EntityBlock {
    public SovereignMelonGeodeBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new SovereignMelonGeodeBlockEntity(pos, state);
    }
}

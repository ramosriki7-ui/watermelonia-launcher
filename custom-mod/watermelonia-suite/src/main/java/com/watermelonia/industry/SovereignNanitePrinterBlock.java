package com.watermelonia.industry;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

/**
 * Sovereign Nanite Printer block backed by {@link SovereignNanitePrinterBlockEntity}
 * for Create-style animated 3D gantry head and glowing nanite hologram rendering.
 */
public class SovereignNanitePrinterBlock extends Block implements EntityBlock {
    public SovereignNanitePrinterBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new SovereignNanitePrinterBlockEntity(pos, state);
    }
}

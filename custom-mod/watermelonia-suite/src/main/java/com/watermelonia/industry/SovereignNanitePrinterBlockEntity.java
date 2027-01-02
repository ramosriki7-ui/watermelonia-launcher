package com.watermelonia.industry;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Lightweight block entity backing {@link SovereignNanitePrinterBlock} so the client
 * can render a sweeping print gantry head and rotating golden nanite lattice.
 */
public class SovereignNanitePrinterBlockEntity extends BlockEntity {
    public SovereignNanitePrinterBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.SOVEREIGN_NANITE_PRINTER.get(), pos, state);
    }
}

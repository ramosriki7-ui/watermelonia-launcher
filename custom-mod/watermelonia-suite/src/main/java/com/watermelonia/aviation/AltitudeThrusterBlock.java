package com.watermelonia.aviation;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

/**
 * Altitude Thruster block backed by {@link AltitudeThrusterBlockEntity}
 * for Create-style animated spinning fan blades and cyan exhaust ring rendering.
 */
public class AltitudeThrusterBlock extends Block implements EntityBlock {
    public AltitudeThrusterBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new AltitudeThrusterBlockEntity(pos, state);
    }
}

package com.watermelonia.aviation;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Lightweight block entity backing {@link AltitudeThrusterBlock} so the client
 * can render spinning rotor fan blades and a pulsing cyan exhaust ring underneath.
 */
public class AltitudeThrusterBlockEntity extends BlockEntity {
    public AltitudeThrusterBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.ALTITUDE_THRUSTER.get(), pos, state);
    }
}

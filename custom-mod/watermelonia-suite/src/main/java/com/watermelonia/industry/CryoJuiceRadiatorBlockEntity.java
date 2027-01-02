package com.watermelonia.industry;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Lightweight block entity backing {@link CryoJuiceRadiatorBlock} so the client
 * can render an oscillating/pulsing cyan cryo ring and spinning cooling fan blades.
 */
public class CryoJuiceRadiatorBlockEntity extends BlockEntity {
    public CryoJuiceRadiatorBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.CRYO_JUICE_RADIATOR.get(), pos, state);
    }
}

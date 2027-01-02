package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/** Backing block entity for the indestructible Spawn Citadel showcase core. */
public class SpawnCitadelCoreBlockEntity extends BlockEntity {
    public SpawnCitadelCoreBlockEntity(BlockPos pos, BlockState state) {
        super(WarfrontRegistry.SPAWN_CITADEL_CORE_BE.get(), pos, state);
    }
}

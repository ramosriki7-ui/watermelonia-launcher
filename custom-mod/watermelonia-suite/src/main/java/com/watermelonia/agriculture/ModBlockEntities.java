package com.watermelonia.agriculture;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * BlockEntityType registrations for Watermelonia Agriculture.
 */
public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaAgriculture.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<GrowthAcceleratorBlockEntity>> GROWTH_ACCELERATOR =
            BLOCK_ENTITIES.register("growth_accelerator",
                    () -> BlockEntityType.Builder.of(
                            GrowthAcceleratorBlockEntity::new,
                            ModBlocks.GROWTH_ACCELERATOR_BLOCK.get()
                    ).build(null));
}

package com.watermelonia.citadel;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaCitadel.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<RindVendingKioskBlockEntity>> RIND_VENDING_KIOSK =
            BLOCK_ENTITIES.register("rind_vending_kiosk",
                    () -> BlockEntityType.Builder.of(RindVendingKioskBlockEntity::new, ModBlocks.RIND_VENDING_KIOSK.get()).build(null));
}

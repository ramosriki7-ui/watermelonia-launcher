package com.watermelonia.defense;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaDefense.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SentryFrameBlockEntity>> SENTRY_FRAME =
            BLOCK_ENTITIES.register("sentry_frame",
                    () -> BlockEntityType.Builder.of(SentryFrameBlockEntity::new, ModBlocks.SENTRY_FRAME.get()).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<RepairBeaconCoreBlockEntity>> REPAIR_BEACON_CORE =
            BLOCK_ENTITIES.register("repair_beacon_core",
                    () -> BlockEntityType.Builder.of(RepairBeaconCoreBlockEntity::new, ModBlocks.REPAIR_BEACON_CORE.get()).build(null));
}

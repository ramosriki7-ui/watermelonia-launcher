package com.watermelonia.aviation;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * BlockEntityType registrations for Watermelonia Aviation.
 */
public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaAviation.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SkyDockBeaconBlockEntity>> SKY_DOCK_BEACON =
            BLOCK_ENTITIES.register("sky_dock_beacon",
                    () -> BlockEntityType.Builder.of(
                            SkyDockBeaconBlockEntity::new,
                            ModBlocks.SKY_DOCK_BEACON.get()
                    ).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<AltitudeThrusterBlockEntity>> ALTITUDE_THRUSTER =
            BLOCK_ENTITIES.register("altitude_thruster",
                    () -> BlockEntityType.Builder.of(
                            AltitudeThrusterBlockEntity::new,
                            ModBlocks.ALTITUDE_THRUSTER.get()
                    ).build(null));
}

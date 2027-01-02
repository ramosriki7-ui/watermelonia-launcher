package com.watermelonia.machines;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * BlockEntityType registrations for Watermelonia Machines.
 */
public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaMachines.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<MelonJuicerBlockEntity>> MELON_JUICER =
            BLOCK_ENTITIES.register("melon_juicer",
                    () -> BlockEntityType.Builder.of(
                            MelonJuicerBlockEntity::new,
                            ModBlocks.MELON_JUICER.get()
                    ).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<BioMelonGeneratorBlockEntity>> BIO_MELON_GENERATOR =
            BLOCK_ENTITIES.register("bio_melon_generator",
                    () -> BlockEntityType.Builder.of(
                            BioMelonGeneratorBlockEntity::new,
                            ModBlocks.BIO_MELON_GENERATOR.get()
                    ).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<AutoHarvesterBlockEntity>> AUTO_HARVESTER =
            BLOCK_ENTITIES.register("auto_harvester",
                    () -> BlockEntityType.Builder.of(
                            AutoHarvesterBlockEntity::new,
                            ModBlocks.AUTO_HARVESTER.get()
                    ).build(null));
}

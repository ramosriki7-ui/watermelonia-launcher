package com.watermelonia.frontier;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * BlockEntityType registrations for Watermelonia Frontier.
 */
public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaFrontier.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SovereignMelonGeodeBlockEntity>> SOVEREIGN_MELON_GEODE =
            BLOCK_ENTITIES.register("sovereign_melon_geode",
                    () -> BlockEntityType.Builder.of(
                            SovereignMelonGeodeBlockEntity::new,
                            ModBlocks.SOVEREIGN_MELON_GEODE.get()
                    ).build(null));
}

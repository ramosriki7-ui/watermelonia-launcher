package com.watermelonia.logistics;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaLogistics.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<PostalLandingPadBlockEntity>> POSTAL_LANDING_PAD =
            BLOCK_ENTITIES.register("postal_landing_pad",
                    () -> BlockEntityType.Builder.of(PostalLandingPadBlockEntity::new, ModBlocks.POSTAL_LANDING_PAD.get()).build(null));
}

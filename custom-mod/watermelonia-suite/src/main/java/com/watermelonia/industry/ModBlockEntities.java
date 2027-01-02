package com.watermelonia.industry;

import net.minecraft.core.registries.Registries;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * BlockEntityType registrations for Watermelonia Industry.
 */
public class ModBlockEntities {
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaIndustry.MOD_ID);

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SovereignJuiceReactorBlockEntity>> SOVEREIGN_JUICE_REACTOR =
            BLOCK_ENTITIES.register("sovereign_juice_reactor",
                    () -> BlockEntityType.Builder.of(
                            SovereignJuiceReactorBlockEntity::new,
                            ModBlocks.SOVEREIGN_JUICE_REACTOR.get()
                    ).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<CryoJuiceRadiatorBlockEntity>> CRYO_JUICE_RADIATOR =
            BLOCK_ENTITIES.register("cryo_juice_radiator",
                    () -> BlockEntityType.Builder.of(
                            CryoJuiceRadiatorBlockEntity::new,
                            ModBlocks.CRYO_JUICE_RADIATOR.get()
                    ).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SovereignNanitePrinterBlockEntity>> SOVEREIGN_NANITE_PRINTER =
            BLOCK_ENTITIES.register("sovereign_nanite_printer",
                    () -> BlockEntityType.Builder.of(
                            SovereignNanitePrinterBlockEntity::new,
                            ModBlocks.SOVEREIGN_NANITE_PRINTER.get()
                    ).build(null));
}

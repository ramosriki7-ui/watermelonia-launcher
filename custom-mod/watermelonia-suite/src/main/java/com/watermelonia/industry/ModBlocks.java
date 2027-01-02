package com.watermelonia.industry;

import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.minecraft.world.level.material.MapColor;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * Block registrations for Watermelonia Industry.
 * Note: BlockItems are registered strictly in {@link ModItems} to avoid ModBlocks -> ModItems <clinit> cycles.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS =
            DeferredRegister.createBlocks(WatermeloniaIndustry.MOD_ID);

    public static final DeferredBlock<Block> SOVEREIGN_JUICE_REACTOR = BLOCKS.register(
            "sovereign_juice_reactor",
            () -> new SovereignJuiceReactorBlock(machineProps(6.0f, 120.0f, 14, MapColor.EMERALD).noOcclusion()));

    public static final DeferredBlock<Block> MANA_FE_CONVERTER = registerMachineBlock(
            "mana_fe_converter", 5.0f, 50.0f, 10, MapColor.COLOR_PURPLE);

    public static final DeferredBlock<Block> PRESSURIZED_ORE_WASHER = registerMachineBlock(
            "pressurized_ore_washer", 4.5f, 40.0f, 0, MapColor.COLOR_CYAN);

    public static final DeferredBlock<Block> CRYO_JUICE_RADIATOR = BLOCKS.register(
            "cryo_juice_radiator",
            () -> new CryoJuiceRadiatorBlock(machineProps(4.5f, 40.0f, 0, MapColor.ICE).noOcclusion()));

    public static final DeferredBlock<Block> SOVEREIGN_NANITE_PRINTER = BLOCKS.register(
            "sovereign_nanite_printer",
            () -> new SovereignNanitePrinterBlock(machineProps(6.0f, 120.0f, 12, MapColor.GOLD).noOcclusion()));

    public static final DeferredBlock<Block> BIO_SLAG_COMPRESSOR = registerMachineBlock(
            "bio_slag_compressor", 4.5f, 45.0f, 0, MapColor.COLOR_GREEN);

    private static DeferredBlock<Block> registerMachineBlock(
            String name, float hardness, float resistance, int lightLevel, MapColor mapColor) {
        return BLOCKS.register(name, () -> new Block(machineProps(hardness, resistance, lightLevel, mapColor)));
    }

    private static BlockBehaviour.Properties machineProps(
            float hardness, float resistance, int lightLevel, MapColor mapColor) {
        return BlockBehaviour.Properties.of()
                .mapColor(mapColor)
                .strength(hardness, resistance)
                .requiresCorrectToolForDrops()
                .lightLevel(state -> lightLevel)
                .sound(SoundType.METAL);
    }
}

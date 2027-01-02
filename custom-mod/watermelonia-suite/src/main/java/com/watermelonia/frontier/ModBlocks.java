package com.watermelonia.frontier;

import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.minecraft.world.level.material.MapColor;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.function.Function;

/**
 * Block registrations for Watermelonia Frontier.
 * BlockItem registrations are kept strictly in {@link ModItems} to avoid class-init cycles.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS =
            DeferredRegister.createBlocks(WatermeloniaFrontier.MOD_ID);

    public static final DeferredBlock<Block> SOVEREIGN_MELON_GEODE = registerFrontierBlock(
            "sovereign_melon_geode", 5.5f, 120.0f, 8, SoundType.AMETHYST, MapColor.EMERALD, true, SovereignMelonGeodeBlock::new);

    public static final DeferredBlock<Block> RIFT_BEACON = registerFrontierBlock(
            "rift_beacon", 6.0f, 600.0f, 14, SoundType.METAL, MapColor.COLOR_PURPLE, false, Block::new);

    public static final DeferredBlock<Block> GLOW_SEED_LANTERN = registerFrontierBlock(
            "glow_seed_lantern", 3.0f, 15.0f, 15, SoundType.GLASS, MapColor.COLOR_LIGHT_GREEN, false, Block::new);

    public static final DeferredBlock<Block> WEATHER_VANE_STATION = registerFrontierBlock(
            "weather_vane_station", 4.5f, 50.0f, 0, SoundType.METAL, MapColor.GOLD, false, Block::new);

    private static DeferredBlock<Block> registerFrontierBlock(
            String name, float hardness, float resistance, int lightLevel, SoundType soundType,
            MapColor mapColor, boolean noOcclusion, Function<BlockBehaviour.Properties, ? extends Block> factory) {
        return BLOCKS.register(name, () -> {
            BlockBehaviour.Properties props = BlockBehaviour.Properties.of()
                    .mapColor(mapColor)
                    .strength(hardness, resistance)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> lightLevel)
                    .sound(soundType);
            if (noOcclusion) {
                props.noOcclusion();
            }
            return factory.apply(props);
        });
    }
}

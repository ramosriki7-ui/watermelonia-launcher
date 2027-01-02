package com.watermelonia.aviation;

import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.Item;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.function.Function;
import java.util.function.Supplier;

public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaAviation.MOD_ID);

    public static final DeferredBlock<Block> SKY_DOCK_BEACON = registerAviationBlock(
            "sky_dock_beacon", 4.0f, 30.0f, 15, SoundType.METAL, true, SkyDockBeaconBlock::new);

    public static final DeferredBlock<Block> RIND_HULL_PLATING = registerAviationBlock(
            "rind_hull_plating", 6.0f, 600.0f, 0, SoundType.METAL, false, Block::new);

    public static final DeferredBlock<Block> MOORING_CLEAT = registerAviationBlock(
            "mooring_cleat", 5.0f, 50.0f, 0, SoundType.METAL, false, Block::new);

    public static final DeferredBlock<Block> ALTITUDE_THRUSTER = registerAviationBlock(
            "altitude_thruster", 6.0f, 45.0f, 10, SoundType.METAL, false, AltitudeThrusterBlock::new);

    private static DeferredBlock<Block> registerAviationBlock(
            String name, float hardness, float resistance, int lightLevel, SoundType soundType,
            boolean noOcclusion, Function<BlockBehaviour.Properties, ? extends Block> factory) {
        return registerBlock(name, () -> {
            BlockBehaviour.Properties props = BlockBehaviour.Properties.of()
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

    private static <T extends Block> DeferredBlock<T> registerBlock(String name, Supplier<T> block) {
        DeferredBlock<T> registered = BLOCKS.register(name, block);
        ModItems.ITEMS.register(name, () -> new BlockItem(registered.get(), new Item.Properties()));
        return registered;
    }
}

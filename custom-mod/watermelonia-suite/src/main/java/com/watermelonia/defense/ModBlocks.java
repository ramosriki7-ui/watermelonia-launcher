package com.watermelonia.defense;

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
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaDefense.MOD_ID);

    public static final DeferredBlock<Block> SENTRY_FRAME = registerDefenseBlock(
            "sentry_frame", 6.0f, 600.0f, 0, SoundType.METAL, true, SentryFrameBlock::new);

    public static final DeferredBlock<Block> BUNKER_BLAST_PLATE = registerDefenseBlock(
            "bunker_blast_plate", 8.0f, 1200.0f, 0, SoundType.METAL, false, Block::new);

    public static final DeferredBlock<Block> REPAIR_BEACON_CORE = registerDefenseBlock(
            "repair_beacon_core", 5.0f, 200.0f, 12, SoundType.METAL, true, RepairBeaconCoreBlock::new);

    private static DeferredBlock<Block> registerDefenseBlock(
            String name, float hardness, float resistance, int lightLevel, SoundType soundType,
            boolean noOcclusion, Function<BlockBehaviour.Properties, ? extends Block> factory) {
        return registerBlock(name, () -> {
            BlockBehaviour.Properties props = BlockBehaviour.Properties.of()
                    .strength(hardness, resistance)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> lightLevel)
                    .sound(soundType);
            if (noOcclusion) {
                props = props.noOcclusion();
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

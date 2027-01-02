package com.watermelonia.armory;

import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.Item;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.function.Supplier;

public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaArmory.MOD_ID);

    public static final DeferredBlock<Block> REINFORCED_RIND_WALL = registerBlock(
            "reinforced_rind_wall",
            () -> new Block(BlockBehaviour.Properties.of()
                    .strength(25.0f, 600.0f)
                    .requiresCorrectToolForDrops()
                    .sound(SoundType.METAL))
    );

    public static final DeferredBlock<Block> ALLOY_BUNKER_WALL = registerBlock(
            "alloy_bunker_wall",
            () -> new Block(BlockBehaviour.Properties.of()
                    .strength(50.0f, 1200.0f)
                    .requiresCorrectToolForDrops()
                    .sound(SoundType.NETHERITE_BLOCK))
    );

    public static final DeferredBlock<Block> AUTO_REPAIR_BEACON = registerBlock(
            "auto_repair_beacon",
            () -> new Block(BlockBehaviour.Properties.of()
                    .strength(15.0f, 200.0f)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> 12)
                    .sound(SoundType.METAL))
    );

    public static final DeferredBlock<Block> SEED_TURRET = registerBlock(
            "seed_turret",
            () -> new Block(BlockBehaviour.Properties.of()
                    .strength(12.0f, 120.0f)
                    .requiresCorrectToolForDrops()
                    .noOcclusion()
                    .sound(SoundType.METAL))
    );

    private static <T extends Block> DeferredBlock<T> registerBlock(String name, Supplier<T> block) {
        DeferredBlock<T> registered = BLOCKS.register(name, block);
        ModItems.ITEMS.register(name, () -> new BlockItem(registered.get(), new Item.Properties()));
        return registered;
    }
}

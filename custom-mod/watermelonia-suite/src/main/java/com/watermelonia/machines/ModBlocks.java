package com.watermelonia.machines;

import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.Item;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.function.Supplier;

public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaMachines.MOD_ID);

    public static final DeferredBlock<Block> BIO_MELON_GENERATOR = registerBlock(
            "bio_melon_generator",
            () -> new BioMelonGeneratorBlock(machineProps(4.0f, 30.0f, 6, true))
    );
    public static final DeferredBlock<Block> MELON_JUICER = registerBlock(
            "melon_juicer",
            () -> new MelonJuicerBlock(machineProps(4.5f, 35.0f, 0, true))
    );
    public static final DeferredBlock<Block> RIND_SMELTER = registerMachine("rind_smelter", 4.5f, 35.0f, 4, false);
    public static final DeferredBlock<Block> HYDRO_RIND_INFUSER = registerMachine("hydro_rind_infuser", 5.0f, 40.0f, 4, false);
    public static final DeferredBlock<Block> SEED_SYNTHESIZER = registerMachine("seed_synthesizer", 5.0f, 40.0f, 3, false);
    public static final DeferredBlock<Block> PRESSURIZED_JUICE_PIPE = registerBlock(
            "pressurized_juice_pipe",
            () -> new Block(BlockBehaviour.Properties.of()
                    .strength(2.5f, 15.0f)
                    .requiresCorrectToolForDrops()
                    .sound(SoundType.METAL))
    );
    public static final DeferredBlock<Block> AUTO_HARVESTER = registerBlock(
            "auto_harvester",
            () -> new AutoHarvesterBlock(machineProps(4.0f, 30.0f, 2, true))
    );
    public static final DeferredBlock<Block> JUICE_BATTERY_CUBE = registerMachine("juice_battery_cube", 6.0f, 60.0f, 8, false);

    private static BlockBehaviour.Properties machineProps(float hardness, float resistance, int lightLevel, boolean noOcclusion) {
        BlockBehaviour.Properties props = BlockBehaviour.Properties.of()
                .strength(hardness, resistance)
                .requiresCorrectToolForDrops()
                .lightLevel(state -> lightLevel)
                .sound(SoundType.METAL);
        if (noOcclusion) {
            props = props.noOcclusion();
        }
        return props;
    }

    private static DeferredBlock<Block> registerMachine(String name, float hardness, float resistance, int lightLevel, boolean noOcclusion) {
        return registerBlock(name, () -> new Block(machineProps(hardness, resistance, lightLevel, noOcclusion)));
    }

    private static <T extends Block> DeferredBlock<T> registerBlock(String name, Supplier<T> block) {
        DeferredBlock<T> registered = BLOCKS.register(name, block);
        ModItems.ITEMS.register(name, () -> new BlockItem(registered.get(), new Item.Properties()));
        return registered;
    }
}

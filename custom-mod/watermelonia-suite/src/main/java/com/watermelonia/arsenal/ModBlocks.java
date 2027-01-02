package com.watermelonia.arsenal;

import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * Block registry for Watermelonia Arsenal.
 * BlockItems are intentionally registered in {@link ModItems} to avoid any class-init cycle.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaArsenal.MOD_ID);

    public static final DeferredBlock<Block> BOUNTY_BOARD = BLOCKS.register("bounty_board",
            () -> new BountyBoardBlock(BlockBehaviour.Properties.of()
                    .strength(4.5f, 30.0f)
                    .requiresCorrectToolForDrops()
                    .sound(SoundType.WOOD)));

    public static final DeferredBlock<Block> ARENA_RIND_TOTEM = registerArsenalBlock(
            "arena_rind_totem", 6.0f, 120.0f, 12, SoundType.AMETHYST);

    public static final DeferredBlock<Block> ARCANE_BREACHER_CHARGE = registerArsenalBlock(
            "arcane_breacher_charge", 3.0f, 15.0f, 0, SoundType.METAL);

    private static DeferredBlock<Block> registerArsenalBlock(
            String name, float hardness, float resistance, int lightLevel, SoundType soundType) {
        return BLOCKS.register(name, () -> new Block(BlockBehaviour.Properties.of()
                .strength(hardness, resistance)
                .requiresCorrectToolForDrops()
                .lightLevel(state -> lightLevel)
                .sound(soundType)));
    }
}

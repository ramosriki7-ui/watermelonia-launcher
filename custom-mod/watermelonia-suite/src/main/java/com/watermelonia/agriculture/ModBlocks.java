package com.watermelonia.agriculture;

import net.minecraft.world.level.ItemLike;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.minecraft.world.level.material.MapColor;
import net.minecraft.world.level.material.PushReaction;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.function.Supplier;

/**
 * Block registrations for Watermelonia Agriculture.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS =
            DeferredRegister.createBlocks(WatermeloniaAgriculture.MOD_ID);

    public static final DeferredBlock<Block> GROWTH_ACCELERATOR_BLOCK = BLOCKS.register(
            "growth_accelerator_block",
            () -> new GrowthAcceleratorBlock(BlockBehaviour.Properties.of()
                    .mapColor(MapColor.EMERALD)
                    .strength(4.0f, 30.0f)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> 7)
                    .randomTicks()
                    .noOcclusion()
                    .sound(SoundType.METAL))
    );

    // Vanilla ore crops
    public static final DeferredBlock<Block> IRON_MELON_CROP = registerCrop("iron_melon_crop", () -> ModItems.IRON_MELON_SEED.get());
    public static final DeferredBlock<Block> GOLD_MELON_CROP = registerCrop("gold_melon_crop", () -> ModItems.GOLD_MELON_SEED.get());
    public static final DeferredBlock<Block> DIAMOND_MELON_CROP = registerCrop("diamond_melon_crop", () -> ModItems.DIAMOND_MELON_SEED.get());
    public static final DeferredBlock<Block> EMERALD_MELON_CROP = registerCrop("emerald_melon_crop", () -> ModItems.EMERALD_MELON_SEED.get());
    public static final DeferredBlock<Block> NETHERITE_MELON_CROP = registerCrop("netherite_melon_crop", () -> ModItems.NETHERITE_MELON_SEED.get());

    // Modded ore crops (Create, Mekanism, AE2, Powah!, Silent Gear)
    public static final DeferredBlock<Block> ZINC_MELON_CROP = registerCrop("zinc_melon_crop", () -> ModItems.ZINC_MELON_SEED.get());
    public static final DeferredBlock<Block> OSMIUM_MELON_CROP = registerCrop("osmium_melon_crop", () -> ModItems.OSMIUM_MELON_SEED.get());
    public static final DeferredBlock<Block> CERTUS_MELON_CROP = registerCrop("certus_melon_crop", () -> ModItems.CERTUS_MELON_SEED.get());
    public static final DeferredBlock<Block> URANINITE_MELON_CROP = registerCrop("uraninite_melon_crop", () -> ModItems.URANINITE_MELON_SEED.get());
    public static final DeferredBlock<Block> AZURE_SILVER_MELON_CROP = registerCrop("azure_silver_melon_crop", () -> ModItems.AZURE_SILVER_MELON_SEED.get());

    private static DeferredBlock<Block> registerCrop(String name, Supplier<ItemLike> seedSupplier) {
        return BLOCKS.register(name, () -> new MelonOreCropBlock(
                BlockBehaviour.Properties.of()
                        .mapColor(MapColor.PLANT)
                        .noCollission()
                        .randomTicks()
                        .instabreak()
                        .sound(SoundType.CROP)
                        .pushReaction(PushReaction.DESTROY),
                seedSupplier
        ));
    }
}

package com.watermelonia.agriculture;

import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemNameBlockItem;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.minecraft.world.level.block.Block;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.Objects;

/**
 * Item and creative tab registrations for Watermelonia Agriculture.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS =
            DeferredRegister.createItems(WatermeloniaAgriculture.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaAgriculture.MOD_ID);

    // Block items
    public static final DeferredItem<BlockItem> GROWTH_ACCELERATOR_BLOCK = ITEMS.register(
            "growth_accelerator_block",
            () -> new BlockItem(ModBlocks.GROWTH_ACCELERATOR_BLOCK.get(), new Item.Properties())
    );

    // Universal growth drop
    public static final DeferredItem<Item> MELON_ESSENCE = ITEMS.register("melon_essence",
            () -> new Item(new Item.Properties().rarity(Rarity.UNCOMMON)));

    // Vanilla Melon Ore Seeds
    public static final DeferredItem<Item> IRON_MELON_SEED = registerSeed("iron_melon_seed", ModBlocks.IRON_MELON_CROP, Rarity.COMMON);
    public static final DeferredItem<Item> GOLD_MELON_SEED = registerSeed("gold_melon_seed", ModBlocks.GOLD_MELON_CROP, Rarity.COMMON);
    public static final DeferredItem<Item> DIAMOND_MELON_SEED = registerSeed("diamond_melon_seed", ModBlocks.DIAMOND_MELON_CROP, Rarity.RARE);
    public static final DeferredItem<Item> EMERALD_MELON_SEED = registerSeed("emerald_melon_seed", ModBlocks.EMERALD_MELON_CROP, Rarity.RARE);
    public static final DeferredItem<Item> NETHERITE_MELON_SEED = registerSeed("netherite_melon_seed", ModBlocks.NETHERITE_MELON_CROP, Rarity.EPIC);

    // Modded Melon Ore Seeds (Create, Mekanism, AE2, Powah!, Silent Gear)
    public static final DeferredItem<Item> ZINC_MELON_SEED = registerSeed("zinc_melon_seed", ModBlocks.ZINC_MELON_CROP, Rarity.COMMON);
    public static final DeferredItem<Item> OSMIUM_MELON_SEED = registerSeed("osmium_melon_seed", ModBlocks.OSMIUM_MELON_CROP, Rarity.UNCOMMON);
    public static final DeferredItem<Item> CERTUS_MELON_SEED = registerSeed("certus_melon_seed", ModBlocks.CERTUS_MELON_CROP, Rarity.UNCOMMON);
    public static final DeferredItem<Item> URANINITE_MELON_SEED = registerSeed("uraninite_melon_seed", ModBlocks.URANINITE_MELON_CROP, Rarity.RARE);
    public static final DeferredItem<Item> AZURE_SILVER_MELON_SEED = registerSeed("azure_silver_melon_seed", ModBlocks.AZURE_SILVER_MELON_CROP, Rarity.RARE);

    // Vanilla Melon Ore Essences
    public static final DeferredItem<Item> IRON_MELON_ESSENCE = registerEssence("iron_melon_essence", Rarity.COMMON);
    public static final DeferredItem<Item> GOLD_MELON_ESSENCE = registerEssence("gold_melon_essence", Rarity.COMMON);
    public static final DeferredItem<Item> DIAMOND_MELON_ESSENCE = registerEssence("diamond_melon_essence", Rarity.RARE);
    public static final DeferredItem<Item> EMERALD_MELON_ESSENCE = registerEssence("emerald_melon_essence", Rarity.RARE);
    public static final DeferredItem<Item> NETHERITE_MELON_ESSENCE = registerEssence("netherite_melon_essence", Rarity.EPIC);

    // Modded Melon Ore Essences
    public static final DeferredItem<Item> ZINC_MELON_ESSENCE = registerEssence("zinc_melon_essence", Rarity.COMMON);
    public static final DeferredItem<Item> OSMIUM_MELON_ESSENCE = registerEssence("osmium_melon_essence", Rarity.UNCOMMON);
    public static final DeferredItem<Item> CERTUS_MELON_ESSENCE = registerEssence("certus_melon_essence", Rarity.UNCOMMON);
    public static final DeferredItem<Item> URANINITE_MELON_ESSENCE = registerEssence("uraninite_melon_essence", Rarity.RARE);
    public static final DeferredItem<Item> AZURE_SILVER_MELON_ESSENCE = registerEssence("azure_silver_melon_essence", Rarity.RARE);

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> AGRICULTURE_TAB =
            CREATIVE_MODE_TABS.register("agriculture", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_agriculture.agriculture"))
                    .icon(() -> new ItemStack(MELON_ESSENCE.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(MELON_ESSENCE.get());
                        output.accept(ModBlocks.GROWTH_ACCELERATOR_BLOCK.get());
                        // Seeds
                        output.accept(IRON_MELON_SEED.get());
                        output.accept(GOLD_MELON_SEED.get());
                        output.accept(DIAMOND_MELON_SEED.get());
                        output.accept(EMERALD_MELON_SEED.get());
                        output.accept(NETHERITE_MELON_SEED.get());
                        output.accept(ZINC_MELON_SEED.get());
                        output.accept(OSMIUM_MELON_SEED.get());
                        output.accept(CERTUS_MELON_SEED.get());
                        output.accept(URANINITE_MELON_SEED.get());
                        output.accept(AZURE_SILVER_MELON_SEED.get());
                        // Essences
                        output.accept(IRON_MELON_ESSENCE.get());
                        output.accept(GOLD_MELON_ESSENCE.get());
                        output.accept(DIAMOND_MELON_ESSENCE.get());
                        output.accept(EMERALD_MELON_ESSENCE.get());
                        output.accept(NETHERITE_MELON_ESSENCE.get());
                        output.accept(ZINC_MELON_ESSENCE.get());
                        output.accept(OSMIUM_MELON_ESSENCE.get());
                        output.accept(CERTUS_MELON_ESSENCE.get());
                        output.accept(URANINITE_MELON_ESSENCE.get());
                        output.accept(AZURE_SILVER_MELON_ESSENCE.get());
                    })
                    .build());

    private static DeferredItem<Item> registerSeed(String name, DeferredBlock<Block> cropBlock, Rarity rarity) {
        Objects.requireNonNull(cropBlock, () -> "Crop block holder was null for seed: " + name);
        return ITEMS.register(name, () -> new ItemNameBlockItem(cropBlock.get(), new Item.Properties().rarity(rarity)));
    }

    private static DeferredItem<Item> registerEssence(String name, Rarity rarity) {
        return ITEMS.register(name, () -> new Item(new Item.Properties().rarity(rarity)));
    }
}

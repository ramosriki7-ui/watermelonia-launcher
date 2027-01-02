package com.watermelonia.frontier;

import net.minecraft.ChatFormatting;
import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.minecraft.world.level.block.Block;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.Objects;

/**
 * Item, BlockItem, and creative tab registrations for Watermelonia Frontier.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS =
            DeferredRegister.createItems(WatermeloniaFrontier.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaFrontier.MOD_ID);

    // Block items (strictly registered in ModItems)
    public static final DeferredItem<BlockItem> SOVEREIGN_MELON_GEODE =
            registerBlockItem("sovereign_melon_geode", ModBlocks.SOVEREIGN_MELON_GEODE, Rarity.RARE);

    public static final DeferredItem<BlockItem> RIFT_BEACON =
            registerBlockItem("rift_beacon", ModBlocks.RIFT_BEACON, Rarity.EPIC);

    public static final DeferredItem<BlockItem> GLOW_SEED_LANTERN =
            registerBlockItem("glow_seed_lantern", ModBlocks.GLOW_SEED_LANTERN, Rarity.UNCOMMON);

    public static final DeferredItem<BlockItem> WEATHER_VANE_STATION =
            registerBlockItem("weather_vane_station", ModBlocks.WEATHER_VANE_STATION, Rarity.UNCOMMON);

    // Frontier exploration, dungeon, boss & relic items
    public static final DeferredItem<Item> SEED_FORGED_KEYCARD = registerTooltipItem(
            "seed_forged_keycard", 16, Rarity.RARE, ChatFormatting.GOLD);

    public static final DeferredItem<Item> RIND_TITAN_TROPHY = registerTooltipItem(
            "rind_titan_trophy", 1, Rarity.RARE, ChatFormatting.GREEN);

    public static final DeferredItem<Item> SOVEREIGN_WEAVER_CORE = registerTooltipItem(
            "sovereign_weaver_core", 16, Rarity.EPIC, ChatFormatting.LIGHT_PURPLE);

    public static final DeferredItem<Item> ANCIENT_JUICE_CHALICE = registerTooltipItem(
            "ancient_juice_chalice", 1, Rarity.EPIC, ChatFormatting.AQUA);

    public static final DeferredItem<Item> JUICE_GRAPPLE_HOOK = registerTooltipItem(
            "juice_grapple_hook", 1, Rarity.UNCOMMON, ChatFormatting.YELLOW);

    public static final DeferredItem<Item> COMPASS_FIRST_VINE = registerTooltipItem(
            "compass_first_vine", 1, Rarity.RARE, ChatFormatting.DARK_GREEN);

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> FRONTIER_TAB =
            CREATIVE_MODE_TABS.register("frontier", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_frontier.frontier"))
                    .icon(() -> new ItemStack(RIFT_BEACON.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(SOVEREIGN_MELON_GEODE.get());
                        output.accept(RIFT_BEACON.get());
                        output.accept(GLOW_SEED_LANTERN.get());
                        output.accept(WEATHER_VANE_STATION.get());
                        output.accept(SEED_FORGED_KEYCARD.get());
                        output.accept(RIND_TITAN_TROPHY.get());
                        output.accept(SOVEREIGN_WEAVER_CORE.get());
                        output.accept(ANCIENT_JUICE_CHALICE.get());
                        output.accept(JUICE_GRAPPLE_HOOK.get());
                        output.accept(COMPASS_FIRST_VINE.get());
                    })
                    .build());

    private static DeferredItem<BlockItem> registerBlockItem(
            String name, DeferredBlock<Block> block, Rarity rarity) {
        Objects.requireNonNull(block, () -> "Block holder was null for item: " + name);
        return ITEMS.register(name, () -> new BlockItem(block.get(), new Item.Properties().rarity(rarity)));
    }

    private static DeferredItem<Item> registerTooltipItem(
            String name, int maxStackSize, Rarity rarity, ChatFormatting color) {
        String tooltipKey = "item." + WatermeloniaFrontier.MOD_ID + "." + name + ".tooltip";
        return ITEMS.register(name, () -> new FrontierTooltipItem(
                new Item.Properties().stacksTo(maxStackSize).rarity(rarity),
                tooltipKey,
                color));
    }
}

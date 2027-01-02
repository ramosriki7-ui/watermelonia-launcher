package com.watermelonia.industry;

import net.minecraft.ChatFormatting;
import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.block.Block;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.List;

/**
 * Item, BlockItem, and CreativeModeTab registrations for Watermelonia Industry.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS =
            DeferredRegister.createItems(WatermeloniaIndustry.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaIndustry.MOD_ID);

    // Block items (kept strictly in ModItems to prevent ModBlocks -> ModItems <clinit> cycle)
    public static final DeferredItem<BlockItem> SOVEREIGN_JUICE_REACTOR =
            registerBlockItem("sovereign_juice_reactor", ModBlocks.SOVEREIGN_JUICE_REACTOR, Rarity.EPIC);
    public static final DeferredItem<BlockItem> MANA_FE_CONVERTER =
            registerBlockItem("mana_fe_converter", ModBlocks.MANA_FE_CONVERTER, Rarity.RARE);
    public static final DeferredItem<BlockItem> PRESSURIZED_ORE_WASHER =
            registerBlockItem("pressurized_ore_washer", ModBlocks.PRESSURIZED_ORE_WASHER, Rarity.UNCOMMON);
    public static final DeferredItem<BlockItem> CRYO_JUICE_RADIATOR =
            registerBlockItem("cryo_juice_radiator", ModBlocks.CRYO_JUICE_RADIATOR, Rarity.UNCOMMON);
    public static final DeferredItem<BlockItem> SOVEREIGN_NANITE_PRINTER =
            registerBlockItem("sovereign_nanite_printer", ModBlocks.SOVEREIGN_NANITE_PRINTER, Rarity.EPIC);
    public static final DeferredItem<BlockItem> BIO_SLAG_COMPRESSOR =
            registerBlockItem("bio_slag_compressor", ModBlocks.BIO_SLAG_COMPRESSOR, Rarity.UNCOMMON);

    // Industrial & Magitek Items
    public static final DeferredItem<Item> QUANTUM_REPEATER_CORE =
            registerTooltipItem("quantum_repeater_core", 16, Rarity.RARE, ChatFormatting.LIGHT_PURPLE);
    public static final DeferredItem<Item> HIGH_TORQUE_GEARBOX =
            registerTooltipItem("high_torque_gearbox", 16, Rarity.UNCOMMON, ChatFormatting.GOLD);
    public static final DeferredItem<Item> TELEMETRY_TABLET =
            registerTooltipItem("telemetry_tablet", 1, Rarity.RARE, ChatFormatting.AQUA);
    public static final DeferredItem<Item> WORKER_BOT_CHIP =
            registerTooltipItem("worker_bot_chip", 16, Rarity.UNCOMMON, ChatFormatting.GREEN);
    public static final DeferredItem<Item> LIQUID_CRYO_JUICE =
            registerTooltipItem("liquid_cryo_juice", 16, Rarity.UNCOMMON, ChatFormatting.AQUA);

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> INDUSTRY_TAB =
            CREATIVE_MODE_TABS.register("industry", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_industry.industry"))
                    .icon(() -> new ItemStack(SOVEREIGN_JUICE_REACTOR.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(SOVEREIGN_JUICE_REACTOR.get());
                        output.accept(MANA_FE_CONVERTER.get());
                        output.accept(PRESSURIZED_ORE_WASHER.get());
                        output.accept(CRYO_JUICE_RADIATOR.get());
                        output.accept(SOVEREIGN_NANITE_PRINTER.get());
                        output.accept(BIO_SLAG_COMPRESSOR.get());
                        output.accept(QUANTUM_REPEATER_CORE.get());
                        output.accept(HIGH_TORQUE_GEARBOX.get());
                        output.accept(TELEMETRY_TABLET.get());
                        output.accept(WORKER_BOT_CHIP.get());
                        output.accept(LIQUID_CRYO_JUICE.get());
                    })
                    .build());

    private static DeferredItem<BlockItem> registerBlockItem(
            String name, DeferredBlock<Block> block, Rarity rarity) {
        return ITEMS.register(name, () -> new BlockItem(block.get(), new Item.Properties().rarity(rarity)));
    }

    private static DeferredItem<Item> registerTooltipItem(
            String name, int maxStackSize, Rarity rarity, ChatFormatting tooltipColor) {
        String tooltipKey = "item." + WatermeloniaIndustry.MOD_ID + "." + name + ".tooltip";
        return ITEMS.register(name, () -> new Item(new Item.Properties().stacksTo(maxStackSize).rarity(rarity)) {
            @Override
            public void appendHoverText(ItemStack stack, TooltipContext context,
                                        List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
                tooltipComponents.add(Component.translatable(tooltipKey).withStyle(tooltipColor));
            }
        });
    }
}

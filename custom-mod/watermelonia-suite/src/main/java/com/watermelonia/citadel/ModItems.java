package com.watermelonia.citadel;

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
 * Item, BlockItem, and CreativeModeTab registrations for Watermelonia Citadel.
 * All BlockItems live strictly here to prevent any ModBlocks -> ModItems class-init cycle.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS =
            DeferredRegister.createItems(WatermeloniaCitadel.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaCitadel.MOD_ID);

    // Block items
    public static final DeferredItem<BlockItem> SOVEREIGN_TOWN_BANNER =
            registerBlockItem("sovereign_town_banner", ModBlocks.SOVEREIGN_TOWN_BANNER);
    public static final DeferredItem<BlockItem> RIND_VENDING_KIOSK =
            registerBlockItem("rind_vending_kiosk", ModBlocks.RIND_VENDING_KIOSK);
    public static final DeferredItem<BlockItem> RIND_CASK_DISTILLER =
            registerBlockItem("rind_cask_distiller", ModBlocks.RIND_CASK_DISTILLER);
    public static final DeferredItem<BlockItem> TAILOR_RIND_LOOM =
            registerBlockItem("tailor_rind_loom", ModBlocks.TAILOR_RIND_LOOM);
    public static final DeferredItem<BlockItem> HALL_TROPHY_PLAQUE =
            registerBlockItem("hall_trophy_plaque", ModBlocks.HALL_TROPHY_PLAQUE);
    public static final DeferredItem<BlockItem> GRAND_PRIX_GATE =
            registerBlockItem("grand_prix_gate", ModBlocks.GRAND_PRIX_GATE);

    // Items
    public static final DeferredItem<Item> SQUAD_RADIO = registerTooltipItem(
            "squad_radio", 1, Rarity.UNCOMMON, ChatFormatting.AQUA);

    public static final DeferredItem<Item> JUICE_ENERGY_FIZZ = ITEMS.register("juice_energy_fizz",
            () -> new JuiceEnergyFizzItem(new Item.Properties()
                    .stacksTo(16)
                    .rarity(Rarity.UNCOMMON)
                    .food(JuiceEnergyFizzItem.FOOD_PROPERTIES)));

    public static final DeferredItem<Item> SEED_FORGED_OMNIPOUCH = registerTooltipItem(
            "seed_forged_omnipouch", 1, Rarity.RARE, ChatFormatting.LIGHT_PURPLE);

    public static final DeferredItem<Item> WATERMELONIA_FIELD_GUIDE = registerTooltipItem(
            "watermelonia_field_guide", 1, Rarity.UNCOMMON, ChatFormatting.GOLD);

    public static final DeferredItem<Item> SOVEREIGN_FIREWORK_ROCKET = registerTooltipItem(
            "sovereign_firework_rocket", 64, Rarity.RARE, ChatFormatting.GOLD);

    // Creative Tab
    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> CITADEL_TAB =
            CREATIVE_MODE_TABS.register("citadel", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_citadel.citadel"))
                    .icon(() -> new ItemStack(SOVEREIGN_TOWN_BANNER.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(SOVEREIGN_TOWN_BANNER.get());
                        output.accept(RIND_VENDING_KIOSK.get());
                        output.accept(RIND_CASK_DISTILLER.get());
                        output.accept(TAILOR_RIND_LOOM.get());
                        output.accept(HALL_TROPHY_PLAQUE.get());
                        output.accept(GRAND_PRIX_GATE.get());
                        output.accept(SQUAD_RADIO.get());
                        output.accept(JUICE_ENERGY_FIZZ.get());
                        output.accept(SEED_FORGED_OMNIPOUCH.get());
                        output.accept(WATERMELONIA_FIELD_GUIDE.get());
                        output.accept(SOVEREIGN_FIREWORK_ROCKET.get());
                    })
                    .build());

    private static DeferredItem<BlockItem> registerBlockItem(String name, DeferredBlock<Block> block) {
        return ITEMS.register(name, () -> new BlockItem(block.get(), new Item.Properties()));
    }

    private static DeferredItem<Item> registerTooltipItem(
            String name, int stackSize, Rarity rarity, ChatFormatting tooltipColor) {
        String tooltipKey = "item." + WatermeloniaCitadel.MOD_ID + "." + name + ".tooltip";
        return ITEMS.register(name, () -> new Item(new Item.Properties().stacksTo(stackSize).rarity(rarity)) {
            @Override
            public void appendHoverText(ItemStack stack, TooltipContext context,
                                        List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
                tooltipComponents.add(Component.translatable(tooltipKey).withStyle(tooltipColor));
            }
        });
    }
}

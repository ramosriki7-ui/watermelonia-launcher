package com.watermelonia.aviation;

import net.minecraft.ChatFormatting;
import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.minecraft.world.item.TooltipFlag;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.List;

public class ModItems {
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaAviation.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaAviation.MOD_ID);

    public static final DeferredItem<Item> MELON_PROPELLER = ITEMS.register("melon_propeller",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> AERO_FUEL_CANISTER = ITEMS.register("aero_fuel_canister",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> SKY_CHART = ITEMS.register("sky_chart",
            () -> new Item(new Item.Properties().stacksTo(1).rarity(Rarity.RARE)) {
                @Override
                public void appendHoverText(ItemStack stack, TooltipContext context,
                                            List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
                    tooltipComponents.add(Component.translatable("item.watermelonia_aviation.sky_chart.tooltip")
                            .withStyle(ChatFormatting.AQUA));
                }
            });

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> AVIATION_TAB =
            CREATIVE_MODE_TABS.register("aviation", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_aviation.aviation"))
                    .icon(() -> new ItemStack(ModBlocks.SKY_DOCK_BEACON.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(ModBlocks.SKY_DOCK_BEACON.get());
                        output.accept(ModBlocks.RIND_HULL_PLATING.get());
                        output.accept(ModBlocks.MOORING_CLEAT.get());
                        output.accept(ModBlocks.ALTITUDE_THRUSTER.get());
                        output.accept(MELON_PROPELLER.get());
                        output.accept(AERO_FUEL_CANISTER.get());
                        output.accept(SKY_CHART.get());
                    })
                    .build());
}

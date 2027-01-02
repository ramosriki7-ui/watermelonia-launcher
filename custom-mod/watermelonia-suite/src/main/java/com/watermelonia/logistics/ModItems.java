package com.watermelonia.logistics;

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
 * Registers Watermelonia Logistics items, block items, and creative mode tab.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaLogistics.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaLogistics.MOD_ID);

    // Block items registered strictly inside ModItems
    public static final DeferredItem<BlockItem> COMPRESSED_RIND_ASPHALT = registerBlockItem(
            "compressed_rind_asphalt", ModBlocks.COMPRESSED_RIND_ASPHALT, Rarity.COMMON);

    public static final DeferredItem<BlockItem> INDUCTIVE_LANE_MARKER = registerBlockItem(
            "inductive_lane_marker", ModBlocks.INDUCTIVE_LANE_MARKER, Rarity.UNCOMMON);

    public static final DeferredItem<BlockItem> POSTAL_LANDING_PAD = registerBlockItem(
            "postal_landing_pad", ModBlocks.POSTAL_LANDING_PAD, Rarity.UNCOMMON);

    public static final DeferredItem<BlockItem> VEHICLE_REPAIR_LIFT = registerBlockItem(
            "vehicle_repair_lift", ModBlocks.VEHICLE_REPAIR_LIFT, Rarity.UNCOMMON);

    public static final DeferredItem<BlockItem> SOVEREIGN_TRANSIT_ARCH = registerBlockItem(
            "sovereign_transit_arch", ModBlocks.SOVEREIGN_TRANSIT_ARCH, Rarity.EPIC);

    // Standalone items
    public static final DeferredItem<Item> REFINED_MELON_ETHANOL = registerTooltipItem(
            "refined_melon_ethanol", 16, Rarity.UNCOMMON, ChatFormatting.GREEN);

    public static final DeferredItem<Item> ASTRAL_JUICE_OCTANE = registerTooltipItem(
            "astral_juice_octane", 16, Rarity.RARE, ChatFormatting.AQUA);

    public static final DeferredItem<Item> MELON_ALLOY_SUSPENSION = ITEMS.register(
            "melon_alloy_suspension", () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> NITROUS_JUICE_BOOSTER = registerTooltipItem(
            "nitrous_juice_booster", 16, Rarity.RARE, ChatFormatting.GOLD);

    public static final DeferredItem<Item> AUTOPILOT_GYRO = registerTooltipItem(
            "autopilot_gyro", 16, Rarity.RARE, ChatFormatting.AQUA);

    public static final DeferredItem<Item> VEHICLE_CAPSULE = registerTooltipItem(
            "vehicle_capsule", 1, Rarity.EPIC, ChatFormatting.LIGHT_PURPLE);

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> LOGISTICS_TAB =
            CREATIVE_MODE_TABS.register("logistics", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_logistics.logistics"))
                    .icon(() -> new ItemStack(SOVEREIGN_TRANSIT_ARCH.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(COMPRESSED_RIND_ASPHALT.get());
                        output.accept(INDUCTIVE_LANE_MARKER.get());
                        output.accept(POSTAL_LANDING_PAD.get());
                        output.accept(VEHICLE_REPAIR_LIFT.get());
                        output.accept(SOVEREIGN_TRANSIT_ARCH.get());
                        output.accept(REFINED_MELON_ETHANOL.get());
                        output.accept(ASTRAL_JUICE_OCTANE.get());
                        output.accept(MELON_ALLOY_SUSPENSION.get());
                        output.accept(NITROUS_JUICE_BOOSTER.get());
                        output.accept(AUTOPILOT_GYRO.get());
                        output.accept(VEHICLE_CAPSULE.get());
                    })
                    .build());

    private static DeferredItem<BlockItem> registerBlockItem(
            String name, DeferredBlock<Block> block, Rarity rarity) {
        return ITEMS.register(name, () -> new BlockItem(block.get(), new Item.Properties().rarity(rarity)));
    }

    private static DeferredItem<Item> registerTooltipItem(
            String name, int maxStack, Rarity rarity, ChatFormatting color) {
        String tooltipKey = "item." + WatermeloniaLogistics.MOD_ID + "." + name + ".tooltip";
        return ITEMS.register(name, () -> new Item(new Item.Properties().stacksTo(maxStack).rarity(rarity)) {
            @Override
            public void appendHoverText(ItemStack stack, TooltipContext context,
                                        List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
                tooltipComponents.add(Component.translatable(tooltipKey).withStyle(color));
            }
        });
    }
}

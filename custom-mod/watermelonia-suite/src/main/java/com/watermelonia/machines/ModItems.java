package com.watermelonia.machines;

import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

public class ModItems {
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaMachines.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaMachines.MOD_ID);

    // 4 shared core items
    public static final DeferredItem<Item> RIND_PLATE = ITEMS.registerSimpleItem("rind_plate");
    public static final DeferredItem<Item> MELON_ALLOY_INGOT = ITEMS.registerSimpleItem("melon_alloy_ingot");
    public static final DeferredItem<Item> JUICE_CELL = ITEMS.register("juice_cell",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));
    public static final DeferredItem<Item> SEED_CIRCUIT = ITEMS.register("seed_circuit",
            () -> new Item(new Item.Properties().rarity(Rarity.UNCOMMON)));

    // 4 Allthemodium-style in-place tier upgrades
    public static final DeferredItem<Item> TIER_RIND_UPGRADE = ITEMS.register("tier_rind_upgrade",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.COMMON)));
    public static final DeferredItem<Item> TIER_ALLOY_UPGRADE = ITEMS.register("tier_alloy_upgrade",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));
    public static final DeferredItem<Item> TIER_SEED_FORGED_UPGRADE = ITEMS.register("tier_seed_forged_upgrade",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.RARE)));
    public static final DeferredItem<Item> TIER_SOVEREIGN_UPGRADE = ITEMS.register("tier_sovereign_upgrade",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.EPIC)));

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> MACHINES_TAB =
            CREATIVE_MODE_TABS.register("machines", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_machines.machines"))
                    .icon(() -> new ItemStack(ModBlocks.BIO_MELON_GENERATOR.get()))
                    .displayItems((parameters, output) -> {
                        // Core items
                        output.accept(RIND_PLATE.get());
                        output.accept(MELON_ALLOY_INGOT.get());
                        output.accept(JUICE_CELL.get());
                        output.accept(SEED_CIRCUIT.get());
                        // Tier upgrades
                        output.accept(TIER_RIND_UPGRADE.get());
                        output.accept(TIER_ALLOY_UPGRADE.get());
                        output.accept(TIER_SEED_FORGED_UPGRADE.get());
                        output.accept(TIER_SOVEREIGN_UPGRADE.get());
                        // Signature machines
                        output.accept(ModBlocks.BIO_MELON_GENERATOR.get());
                        output.accept(ModBlocks.MELON_JUICER.get());
                        output.accept(ModBlocks.RIND_SMELTER.get());
                        output.accept(ModBlocks.HYDRO_RIND_INFUSER.get());
                        output.accept(ModBlocks.SEED_SYNTHESIZER.get());
                        output.accept(ModBlocks.PRESSURIZED_JUICE_PIPE.get());
                        output.accept(ModBlocks.AUTO_HARVESTER.get());
                        output.accept(ModBlocks.JUICE_BATTERY_CUBE.get());
                    })
                    .build());
}

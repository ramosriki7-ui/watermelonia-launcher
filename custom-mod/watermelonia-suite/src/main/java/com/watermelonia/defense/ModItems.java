package com.watermelonia.defense;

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
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaDefense.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaDefense.MOD_ID);

    public static final DeferredItem<Item> SUPPLY_DROP_FLARE = ITEMS.register("supply_drop_flare",
            () -> new SupplyDropFlareItem(new Item.Properties().stacksTo(16).rarity(Rarity.RARE)));

    public static final DeferredItem<Item> TURRET_TARGETING_CHIP = ITEMS.register("turret_targeting_chip",
            () -> new TurretTargetingChipItem(new Item.Properties().stacksTo(1).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> DEFENSE_ARMOR_PLATE = ITEMS.register("defense_armor_plate",
            () -> new Item(new Item.Properties().rarity(Rarity.COMMON)));

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> DEFENSE_TAB =
            CREATIVE_MODE_TABS.register("defense", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_defense.defense"))
                    .icon(() -> new ItemStack(ModBlocks.SENTRY_FRAME.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(ModBlocks.SENTRY_FRAME.get());
                        output.accept(ModBlocks.BUNKER_BLAST_PLATE.get());
                        output.accept(ModBlocks.REPAIR_BEACON_CORE.get());
                        output.accept(SUPPLY_DROP_FLARE.get());
                        output.accept(TURRET_TARGETING_CHIP.get());
                        output.accept(DEFENSE_ARMOR_PLATE.get());
                    })
                    .build());
}

package com.watermelonia.armory;

import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.ArmorItem;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;

public class ModItems {
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaArmory.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaArmory.MOD_ID);

    public static final DeferredItem<Item> RIND_ARMOR_HELMET = ITEMS.register("rind_armor_helmet",
            () -> new ArmorItem(ModArmorMaterials.RIND_ARMOR, ArmorItem.Type.HELMET,
                    new Item.Properties().durability(ArmorItem.Type.HELMET.getDurability(35))));

    public static final DeferredItem<Item> RIND_ARMOR_CHESTPLATE = ITEMS.register("rind_armor_chestplate",
            () -> new ArmorItem(ModArmorMaterials.RIND_ARMOR, ArmorItem.Type.CHESTPLATE,
                    new Item.Properties().durability(ArmorItem.Type.CHESTPLATE.getDurability(35))));

    public static final DeferredItem<Item> RIND_ARMOR_LEGGINGS = ITEMS.register("rind_armor_leggings",
            () -> new ArmorItem(ModArmorMaterials.RIND_ARMOR, ArmorItem.Type.LEGGINGS,
                    new Item.Properties().durability(ArmorItem.Type.LEGGINGS.getDurability(35))));

    public static final DeferredItem<Item> RIND_ARMOR_BOOTS = ITEMS.register("rind_armor_boots",
            () -> new ArmorItem(ModArmorMaterials.RIND_ARMOR, ArmorItem.Type.BOOTS,
                    new Item.Properties().durability(ArmorItem.Type.BOOTS.getDurability(35))));

    public static final DeferredItem<Item> SUPPLY_DROP_FLARE = ITEMS.register("supply_drop_flare",
            () -> new Item(new Item.Properties().stacksTo(16).rarity(Rarity.RARE)));

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> WATERMELONIA_TAB =
            CREATIVE_MODE_TABS.register("armory", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia.armory"))
                    .icon(() -> new ItemStack(ModBlocks.REINFORCED_RIND_WALL.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(ModBlocks.REINFORCED_RIND_WALL.get());
                        output.accept(ModBlocks.ALLOY_BUNKER_WALL.get());
                        output.accept(ModBlocks.AUTO_REPAIR_BEACON.get());
                        output.accept(ModBlocks.SEED_TURRET.get());
                        output.accept(RIND_ARMOR_HELMET.get());
                        output.accept(RIND_ARMOR_CHESTPLATE.get());
                        output.accept(RIND_ARMOR_LEGGINGS.get());
                        output.accept(RIND_ARMOR_BOOTS.get());
                        output.accept(SUPPLY_DROP_FLARE.get());
                    })
                    .build());
}

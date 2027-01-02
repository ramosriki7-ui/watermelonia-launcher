package com.watermelonia.arsenal;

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

/**
 * Item, BlockItem, and CreativeModeTab registry for Watermelonia Arsenal.
 */
public class ModItems {
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaArsenal.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> CREATIVE_MODE_TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaArsenal.MOD_ID);

    // BlockItems (kept strictly inside ModItems to avoid ModBlocks -> ModItems <clinit> cycle)
    public static final DeferredItem<BlockItem> BOUNTY_BOARD_ITEM =
            registerBlockItem("bounty_board", ModBlocks.BOUNTY_BOARD, Rarity.COMMON);

    public static final DeferredItem<BlockItem> ARENA_RIND_TOTEM_ITEM =
            registerBlockItem("arena_rind_totem", ModBlocks.ARENA_RIND_TOTEM, Rarity.RARE);

    public static final DeferredItem<BlockItem> ARCANE_BREACHER_CHARGE_ITEM =
            registerBlockItem("arcane_breacher_charge", ModBlocks.ARCANE_BREACHER_CHARGE, Rarity.UNCOMMON);

    // Combat, Arcane & Tactical Items
    public static final DeferredItem<Item> SEED_FORGED_AP_ROUNDS = ITEMS.register("seed_forged_ap_rounds",
            () -> new Item(new Item.Properties().stacksTo(64).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> JUICE_THERMAL_SCOPE = ITEMS.register("juice_thermal_scope",
            () -> new JuiceThermalScopeItem(new Item.Properties().stacksTo(1).rarity(Rarity.RARE)));

    public static final DeferredItem<Item> SOVEREIGN_JUICE_GRIMOIRE = ITEMS.register("sovereign_juice_grimoire",
            () -> new SovereignJuiceGrimoireItem(new Item.Properties().stacksTo(1).rarity(Rarity.EPIC)));

    public static final DeferredItem<Item> RIND_RUNESTONE = ITEMS.register("rind_runestone",
            () -> new RindRunestoneItem(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> ADRENALINE_INJECTOR = ITEMS.register("adrenaline_injector",
            () -> new AdrenalineInjectorItem(new Item.Properties().stacksTo(16).rarity(Rarity.RARE)));

    public static final DeferredItem<Item> CLUSTER_SEED_GRENADE = ITEMS.register("cluster_seed_grenade",
            () -> new ClusterSeedGrenadeItem(new Item.Properties().stacksTo(16).rarity(Rarity.UNCOMMON)));

    public static final DeferredItem<Item> SOVEREIGN_DOG_TAG = ITEMS.register("sovereign_dog_tag",
            () -> new SovereignDogTagItem(new Item.Properties().stacksTo(16).rarity(Rarity.RARE)));

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> ARSENAL_TAB =
            CREATIVE_MODE_TABS.register("arsenal", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_arsenal.arsenal"))
                    .icon(() -> new ItemStack(SOVEREIGN_JUICE_GRIMOIRE.get()))
                    .displayItems((parameters, output) -> {
                        output.accept(BOUNTY_BOARD_ITEM.get());
                        output.accept(ARENA_RIND_TOTEM_ITEM.get());
                        output.accept(ARCANE_BREACHER_CHARGE_ITEM.get());
                        output.accept(SEED_FORGED_AP_ROUNDS.get());
                        output.accept(JUICE_THERMAL_SCOPE.get());
                        output.accept(SOVEREIGN_JUICE_GRIMOIRE.get());
                        output.accept(RIND_RUNESTONE.get());
                        output.accept(ADRENALINE_INJECTOR.get());
                        output.accept(CLUSTER_SEED_GRENADE.get());
                        output.accept(SOVEREIGN_DOG_TAG.get());
                    })
                    .build());

    private static DeferredItem<BlockItem> registerBlockItem(
            String name, DeferredBlock<Block> block, Rarity rarity) {
        return ITEMS.register(name, () -> new BlockItem(block.get(), new Item.Properties().rarity(rarity)));
    }
}

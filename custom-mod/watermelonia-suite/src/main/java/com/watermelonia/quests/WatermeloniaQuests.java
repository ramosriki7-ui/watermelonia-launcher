package com.watermelonia.quests;

import com.mojang.logging.LogUtils;
import com.watermelonia.armory.ModItems;
import net.minecraft.world.item.CreativeModeTabs;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.Rarity;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.neoforge.common.NeoForge;
import net.neoforged.neoforge.event.BuildCreativeModeTabContentsEvent;
import net.neoforged.neoforge.registries.DeferredItem;
import net.neoforged.neoforge.registries.DeferredRegister;
import org.slf4j.Logger;

/**
 * Entry hook for the Watermelonia v4.0 Graphical Quest Codex system.
 * Kept 100% free of net.minecraft.client.* references for dedicated server safety.
 */
public final class WatermeloniaQuests {
    public static final String MOD_ID = "watermelonia";
    public static final Logger LOGGER = LogUtils.getLogger();

    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(MOD_ID);

    public static final DeferredItem<Item> QUEST_CODEX = ITEMS.register("quest_codex",
            () -> new QuestCodexItem(new Item.Properties().stacksTo(1).rarity(Rarity.EPIC)));

    private WatermeloniaQuests() {
    }

    public static void init(IEventBus modEventBus) {
        ITEMS.register(modEventBus);
        modEventBus.addListener(WatermeloniaQuests::onBuildCreativeTabs);
        modEventBus.addListener(QuestNetwork::registerPayloads);

        NeoForge.EVENT_BUS.addListener(QuestNetwork::onPlayerLoggedIn);
        NeoForge.EVENT_BUS.addListener(QuestNetwork::onRightClickBlock);

        LOGGER.info("Watermelonia Quest Codex initialized (8-Chapter v4.0 Campaign).");
    }

    private static void onBuildCreativeTabs(BuildCreativeModeTabContentsEvent event) {
        if (event.getTabKey() == ModItems.WATERMELONIA_TAB.getKey()
                || event.getTabKey() == CreativeModeTabs.TOOLS_AND_UTILITIES) {
            event.accept(QUEST_CODEX.get());
        }
    }
}

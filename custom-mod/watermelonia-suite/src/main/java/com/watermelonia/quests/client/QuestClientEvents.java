package com.watermelonia.quests.client;

import com.mojang.blaze3d.platform.InputConstants;
import com.watermelonia.quests.ClientQuestState;
import com.watermelonia.quests.WatermeloniaQuests;
import net.minecraft.client.KeyMapping;
import net.minecraft.client.Minecraft;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.fml.event.lifecycle.FMLClientSetupEvent;
import net.neoforged.neoforge.client.event.ClientTickEvent;
import net.neoforged.neoforge.client.event.RegisterKeyMappingsEvent;
import org.lwjgl.glfw.GLFW;

/**
 * Client-only event subscriber for the Watermelonia Quest Codex ([H] hotkey & screen bridge).
 * NeoForge FML 4.x automatically routes IModBusEvent vs game-bus @SubscribeEvent methods.
 * Never loaded on a dedicated server (Dist.CLIENT).
 */
@EventBusSubscriber(modid = WatermeloniaQuests.MOD_ID, value = Dist.CLIENT)
public final class QuestClientEvents {
    public static final KeyMapping OPEN_CODEX_KEY = new KeyMapping(
            "key.watermelonia.open_quest_codex",
            InputConstants.Type.KEYSYM,
            GLFW.GLFW_KEY_H,
            "key.categories.watermelonia"
    );

    private QuestClientEvents() {
    }

    @SubscribeEvent
    public static void onRegisterKeyMappings(RegisterKeyMappingsEvent event) {
        event.register(OPEN_CODEX_KEY);
        ClientQuestState.setOpenScreenHandler(QuestClientEvents::openCodexScreen);
    }

    @SubscribeEvent
    public static void onClientSetup(FMLClientSetupEvent event) {
        event.enqueueWork(() -> ClientQuestState.setOpenScreenHandler(QuestClientEvents::openCodexScreen));
    }

    @SubscribeEvent
    public static void onClientTick(ClientTickEvent.Post event) {
        Minecraft mc = Minecraft.getInstance();
        while (OPEN_CODEX_KEY.consumeClick()) {
            if (mc.player != null && mc.screen == null) {
                openCodexScreen();
            }
        }
    }

    public static void openCodexScreen() {
        Minecraft mc = Minecraft.getInstance();
        if (mc.player == null) {
            return;
        }
        if (!(mc.screen instanceof QuestCodexScreen)) {
            mc.setScreen(new QuestCodexScreen());
        }
    }
}

package com.watermelonia.warfront.client;

import com.watermelonia.warfront.WarfrontRegistry;
import com.watermelonia.warfront.WatermeloniaWarfront;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaWarfront.MOD_ID, value = Dist.CLIENT)
public final class WarfrontClientEvents {
    private WarfrontClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(WarfrontRegistry.TERRITORY_CORE_BE.get(), TerritoryCoreRenderer::new);
        event.registerBlockEntityRenderer(WarfrontRegistry.SPAWN_CITADEL_CORE_BE.get(), SpawnCitadelCoreRenderer::new);
    }
}

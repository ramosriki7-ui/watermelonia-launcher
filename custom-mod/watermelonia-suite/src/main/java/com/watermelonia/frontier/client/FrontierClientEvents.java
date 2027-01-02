package com.watermelonia.frontier.client;

import com.watermelonia.frontier.ModBlockEntities;
import com.watermelonia.frontier.WatermeloniaFrontier;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaFrontier.MOD_ID, value = Dist.CLIENT)
public final class FrontierClientEvents {
    private FrontierClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.SOVEREIGN_MELON_GEODE.get(), FrontierGeodeRenderer::new);
    }
}

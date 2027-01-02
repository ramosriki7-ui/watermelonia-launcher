package com.watermelonia.logistics.client;

import com.watermelonia.logistics.ModBlockEntities;
import com.watermelonia.logistics.WatermeloniaLogistics;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaLogistics.MOD_ID, value = Dist.CLIENT)
public final class LogisticsClientEvents {
    private LogisticsClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.POSTAL_LANDING_PAD.get(), PostalLandingPadRenderer::new);
    }
}

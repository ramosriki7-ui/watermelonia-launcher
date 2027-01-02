package com.watermelonia.defense.client;

import com.watermelonia.defense.ModBlockEntities;
import com.watermelonia.defense.WatermeloniaDefense;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaDefense.MOD_ID, value = Dist.CLIENT)
public final class DefenseClientEvents {
    private DefenseClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.SENTRY_FRAME.get(), SentryFrameRenderer::new);
        event.registerBlockEntityRenderer(ModBlockEntities.REPAIR_BEACON_CORE.get(), RepairBeaconCoreRenderer::new);
    }
}

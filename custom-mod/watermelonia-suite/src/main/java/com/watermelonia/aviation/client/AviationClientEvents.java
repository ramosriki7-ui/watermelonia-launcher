package com.watermelonia.aviation.client;

import com.watermelonia.aviation.ModBlockEntities;
import com.watermelonia.aviation.WatermeloniaAviation;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaAviation.MOD_ID, value = Dist.CLIENT)
public final class AviationClientEvents {
    private AviationClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.SKY_DOCK_BEACON.get(), SkyDockBeaconRenderer::new);
        event.registerBlockEntityRenderer(ModBlockEntities.ALTITUDE_THRUSTER.get(), AltitudeThrusterRenderer::new);
    }
}

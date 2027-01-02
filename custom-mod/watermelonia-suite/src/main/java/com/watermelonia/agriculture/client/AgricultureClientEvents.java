package com.watermelonia.agriculture.client;

import com.watermelonia.agriculture.ModBlockEntities;
import com.watermelonia.agriculture.WatermeloniaAgriculture;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaAgriculture.MOD_ID, value = Dist.CLIENT)
public final class AgricultureClientEvents {
    private AgricultureClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.GROWTH_ACCELERATOR.get(), GrowthAcceleratorRenderer::new);
    }
}

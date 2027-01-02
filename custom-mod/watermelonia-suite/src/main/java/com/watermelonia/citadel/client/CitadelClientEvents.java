package com.watermelonia.citadel.client;

import com.watermelonia.citadel.ModBlockEntities;
import com.watermelonia.citadel.WatermeloniaCitadel;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaCitadel.MOD_ID, value = Dist.CLIENT)
public final class CitadelClientEvents {
    private CitadelClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.RIND_VENDING_KIOSK.get(), RindVendingKioskRenderer::new);
    }
}

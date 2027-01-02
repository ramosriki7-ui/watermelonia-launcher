package com.watermelonia.industry.client;

import com.watermelonia.industry.ModBlockEntities;
import com.watermelonia.industry.WatermeloniaIndustry;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaIndustry.MOD_ID, value = Dist.CLIENT)
public final class IndustryClientEvents {
    private IndustryClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(
                ModBlockEntities.SOVEREIGN_JUICE_REACTOR.get(), SovereignJuiceReactorRenderer::new);
        event.registerBlockEntityRenderer(
                ModBlockEntities.CRYO_JUICE_RADIATOR.get(), CryoJuiceRadiatorRenderer::new);
        event.registerBlockEntityRenderer(
                ModBlockEntities.SOVEREIGN_NANITE_PRINTER.get(), SovereignNanitePrinterRenderer::new);
    }
}

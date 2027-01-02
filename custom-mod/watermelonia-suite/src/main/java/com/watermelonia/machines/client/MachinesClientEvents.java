package com.watermelonia.machines.client;

import com.watermelonia.machines.ModBlockEntities;
import com.watermelonia.machines.WatermeloniaMachines;
import net.neoforged.api.distmarker.Dist;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.client.event.EntityRenderersEvent;

@EventBusSubscriber(modid = WatermeloniaMachines.MOD_ID, value = Dist.CLIENT)
public final class MachinesClientEvents {
    private MachinesClientEvents() {
    }

    @SubscribeEvent
    public static void registerRenderers(EntityRenderersEvent.RegisterRenderers event) {
        event.registerBlockEntityRenderer(ModBlockEntities.MELON_JUICER.get(), MelonJuicerRenderer::new);
        event.registerBlockEntityRenderer(ModBlockEntities.BIO_MELON_GENERATOR.get(), BioMelonGeneratorRenderer::new);
        event.registerBlockEntityRenderer(ModBlockEntities.AUTO_HARVESTER.get(), AutoHarvesterRenderer::new);
    }
}

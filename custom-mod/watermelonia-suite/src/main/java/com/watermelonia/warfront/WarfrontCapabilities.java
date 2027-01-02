package com.watermelonia.warfront;

import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.capabilities.Capabilities;
import net.neoforged.neoforge.capabilities.RegisterCapabilitiesEvent;

/** Lets pipes, hoppers, belts and storage buses insert upkeep items into Territory Cores (all sides). */
@EventBusSubscriber(modid = WatermeloniaWarfront.MOD_ID)
public final class WarfrontCapabilities {
    private WarfrontCapabilities() {
    }

    @SubscribeEvent
    public static void register(RegisterCapabilitiesEvent event) {
        event.registerBlockEntity(Capabilities.ItemHandler.BLOCK,
                WarfrontRegistry.TERRITORY_CORE_BE.get(),
                (core, side) -> core.getUpkeepHandler());
    }
}
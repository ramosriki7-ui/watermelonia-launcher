package com.watermelonia.machines;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import net.neoforged.neoforge.capabilities.Capabilities;
import net.neoforged.neoforge.capabilities.RegisterCapabilitiesEvent;
import org.slf4j.Logger;

@Mod(WatermeloniaMachines.MOD_ID)
public class WatermeloniaMachines {
    public static final String MOD_ID = "watermelonia_machines";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaMachines(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        modEventBus.addListener(WatermeloniaMachines::registerCapabilities);
        LOGGER.info("Watermelonia Machines initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }

    private static void registerCapabilities(RegisterCapabilitiesEvent event) {
        event.registerBlockEntity(
                Capabilities.EnergyStorage.BLOCK,
                ModBlockEntities.BIO_MELON_GENERATOR.get(),
                (be, side) -> be.getEnergyStorage(side)
        );
    }
}

package com.watermelonia.industry;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import net.neoforged.neoforge.capabilities.Capabilities;
import net.neoforged.neoforge.capabilities.RegisterCapabilitiesEvent;
import org.slf4j.Logger;

/**
 * Entry point for Watermelonia Industry (Power, Magitek & Automation).
 */
@Mod(WatermeloniaIndustry.MOD_ID)
public class WatermeloniaIndustry {
    public static final String MOD_ID = "watermelonia_industry";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaIndustry(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        modEventBus.addListener(WatermeloniaIndustry::registerCapabilities);
        LOGGER.info("Watermelonia Industry initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }

    private static void registerCapabilities(RegisterCapabilitiesEvent event) {
        event.registerBlockEntity(
                Capabilities.EnergyStorage.BLOCK,
                ModBlockEntities.SOVEREIGN_JUICE_REACTOR.get(),
                (be, side) -> be.getEnergyStorage(side)
        );
    }
}

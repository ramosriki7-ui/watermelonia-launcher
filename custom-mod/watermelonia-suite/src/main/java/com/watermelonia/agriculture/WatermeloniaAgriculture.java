package com.watermelonia.agriculture;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

/**
 * Entry point for Watermelonia Agriculture (ATM/Allthemodium-style Melon Ore Seeds).
 */
@Mod(WatermeloniaAgriculture.MOD_ID)
public class WatermeloniaAgriculture {
    public static final String MOD_ID = "watermelonia_agriculture";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaAgriculture(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Agriculture initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

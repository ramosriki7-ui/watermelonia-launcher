package com.watermelonia.citadel;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

/**
 * Entry point for Watermelonia Citadel (Social, Towns, Brews & Endgame QoL).
 */
@Mod(WatermeloniaCitadel.MOD_ID)
public class WatermeloniaCitadel {
    public static final String MOD_ID = "watermelonia_citadel";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaCitadel(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Citadel initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

package com.watermelonia.frontier;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

/**
 * Entry point for Watermelonia Frontier (World, Exploration, Rifts & Bosses).
 */
@Mod(WatermeloniaFrontier.MOD_ID)
public class WatermeloniaFrontier {
    public static final String MOD_ID = "watermelonia_frontier";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaFrontier(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Frontier initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

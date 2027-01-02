package com.watermelonia.defense;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

@Mod(WatermeloniaDefense.MOD_ID)
public class WatermeloniaDefense {
    public static final String MOD_ID = "watermelonia_defense";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaDefense(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Defense initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

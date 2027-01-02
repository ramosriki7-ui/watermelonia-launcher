package com.watermelonia.aviation;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

@Mod(WatermeloniaAviation.MOD_ID)
public class WatermeloniaAviation {
    public static final String MOD_ID = "watermelonia_aviation";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaAviation(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModBlockEntities.BLOCK_ENTITIES.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Aviation initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

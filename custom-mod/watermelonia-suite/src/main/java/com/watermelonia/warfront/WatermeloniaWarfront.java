package com.watermelonia.warfront;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

/** Watermelonia Warfront: territory claims, upkeep, raids and breach charges. */
@Mod(WatermeloniaWarfront.MOD_ID)
public class WatermeloniaWarfront {
    public static final String MOD_ID = "watermelonia_warfront";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaWarfront(IEventBus modEventBus) {
        WarfrontRegistry.BLOCKS.register(modEventBus);
        WarfrontRegistry.ITEMS.register(modEventBus);
        WarfrontRegistry.BLOCK_ENTITIES.register(modEventBus);
        WarfrontRegistry.TABS.register(modEventBus);
        LOGGER.info("Watermelonia Warfront initialized (mod id: {}).", MOD_ID);
    }
}

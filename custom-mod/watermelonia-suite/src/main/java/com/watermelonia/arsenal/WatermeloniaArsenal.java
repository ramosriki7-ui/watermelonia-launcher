package com.watermelonia.arsenal;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

@Mod(WatermeloniaArsenal.MOD_ID)
public class WatermeloniaArsenal {
    public static final String MOD_ID = "watermelonia_arsenal";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaArsenal(IEventBus modEventBus) {
        ModBlocks.BLOCKS.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        LOGGER.info("Watermelonia Arsenal initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

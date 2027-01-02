package com.watermelonia.armory;

import com.mojang.logging.LogUtils;
import net.neoforged.bus.api.IEventBus;
import net.neoforged.fml.common.Mod;
import org.slf4j.Logger;

@Mod(WatermeloniaArmory.MOD_ID)
public class WatermeloniaArmory {
    public static final String MOD_ID = "watermelonia";
    public static final Logger LOGGER = LogUtils.getLogger();

    public WatermeloniaArmory(IEventBus modEventBus) {
        ModArmorMaterials.ARMOR_MATERIALS.register(modEventBus);
        ModBlocks.BLOCKS.register(modEventBus);
        ModItems.ITEMS.register(modEventBus);
        ModItems.CREATIVE_MODE_TABS.register(modEventBus);
        com.watermelonia.quests.WatermeloniaQuests.init(modEventBus);
        LOGGER.info("Watermelonia Armory initialized on NeoForge 1.21.1 (mod id: {}).", MOD_ID);
    }
}

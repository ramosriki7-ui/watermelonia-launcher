package com.watermelonia.warfront;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import net.minecraft.core.BlockPos;
import net.minecraft.server.level.ServerLevel;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.event.tick.ServerTickEvent;

import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

/** Periodically writes live Territory Core markers (land + flying ships) to warfront/territories.json for BlueMap. */
@EventBusSubscriber(modid = WatermeloniaWarfront.MOD_ID)
public final class WarfrontMapExporter {
    private static final Gson GSON = new GsonBuilder().setPrettyPrinting().create();
    private static final Path OUT_FILE = Path.of("warfront", "territories.json");
    private static int tickCounter = 0;

    private WarfrontMapExporter() {
    }

    @SubscribeEvent
    public static void onServerTick(ServerTickEvent.Post event) {
        if (++tickCounter < 600) {
            return;
        }
        tickCounter = 0;
        ServerLevel overworld = event.getServer().overworld();
        if (overworld == null) {
            return;
        }
        try {
            List<TerritorySnapshot> entries = new ArrayList<>();
            for (TerritoryCoreBlockEntity core : TerritoryManager.cores(overworld)) {
                if (!core.isActive()) {
                    continue;
                }
                BlockPos pos = core.getEffectiveWorldPos();
                entries.add(new TerritorySnapshot(
                        core.getOwnerName(),
                        core.getTier(),
                        core.isMobile(),
                        pos.getX(), pos.getY(), pos.getZ(),
                        core.getRadius(),
                        core.getHealth(), core.getMaxHealth(),
                        core.daysOfUpkeepLeft(),
                        core.isBreached(), core.isDecaying(),
                        core.getTrusted().size() + 1
                ));
            }
            Files.createDirectories(OUT_FILE.getParent());
            Files.writeString(OUT_FILE, GSON.toJson(entries), StandardCharsets.UTF_8);
        } catch (Exception e) {
            WatermeloniaWarfront.LOGGER.warn("Failed to export warfront/territories.json: {}", e.getMessage());
        }
    }

    private record TerritorySnapshot(
            String owner, int tier, boolean mobile,
            int x, int y, int z, int radius,
            int hp, int maxHp, int upkeepDays,
            boolean breached, boolean decaying, int members
    ) {
    }
}

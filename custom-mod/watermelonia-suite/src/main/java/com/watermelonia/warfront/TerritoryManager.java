package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.resources.ResourceKey;
import net.minecraft.world.level.ChunkPos;
import net.minecraft.world.level.Level;
import org.jetbrains.annotations.Nullable;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;

/**
 * Server-side O(1) spatial index of loaded Territory Cores (land bases + flying Aeronautics ships).
 * Mobile ship cores re-index only when crossing a chunk boundary.
 */
public final class TerritoryManager {
    private static final Map<ResourceKey<Level>, Set<TerritoryCoreBlockEntity>> CORES = new ConcurrentHashMap<>();
    private static final Map<ResourceKey<Level>, Map<Long, Set<TerritoryCoreBlockEntity>>> CHUNK_INDEX = new ConcurrentHashMap<>();

    private TerritoryManager() {
    }

    public static void register(Level level, TerritoryCoreBlockEntity core) {
        ResourceKey<Level> dim = level.dimension();
        CORES.computeIfAbsent(dim, k -> ConcurrentHashMap.newKeySet()).add(core);
        BlockPos center = core.getEffectiveWorldPos();
        core.markIndexedAt(center, core.getRadius());
        indexCore(dim, core, center, core.getRadius());
    }

    public static void unregister(Level level, TerritoryCoreBlockEntity core) {
        ResourceKey<Level> dim = level.dimension();
        Set<TerritoryCoreBlockEntity> set = CORES.get(dim);
        if (set != null) {
            set.remove(core);
        }
        unindexCore(dim, core, core.getLastIndexedCenter(), core.getLastIndexedRadius());
    }

    /** Re-indexes a mobile flying ship core when it crosses into a new chunk. */
    public static void reindex(Level level, TerritoryCoreBlockEntity core, BlockPos newCenter) {
        ResourceKey<Level> dim = level.dimension();
        unindexCore(dim, core, core.getLastIndexedCenter(), core.getLastIndexedRadius());
        int r = core.getRadius();
        core.markIndexedAt(newCenter, r);
        indexCore(dim, core, newCenter, r);
    }

    private static void indexCore(ResourceKey<Level> dim, TerritoryCoreBlockEntity core, BlockPos c, int r) {
        if (c == null) {
            return;
        }
        Map<Long, Set<TerritoryCoreBlockEntity>> grid = CHUNK_INDEX.computeIfAbsent(dim, k -> new ConcurrentHashMap<>());
        int minCx = (c.getX() - r) >> 4;
        int maxCx = (c.getX() + r) >> 4;
        int minCz = (c.getZ() - r) >> 4;
        int maxCz = (c.getZ() + r) >> 4;
        for (int cx = minCx; cx <= maxCx; cx++) {
            for (int cz = minCz; cz <= maxCz; cz++) {
                grid.computeIfAbsent(ChunkPos.asLong(cx, cz), k -> ConcurrentHashMap.newKeySet()).add(core);
            }
        }
    }

    private static void unindexCore(ResourceKey<Level> dim, TerritoryCoreBlockEntity core, BlockPos c, int r) {
        if (c == null) {
            return;
        }
        Map<Long, Set<TerritoryCoreBlockEntity>> grid = CHUNK_INDEX.get(dim);
        if (grid == null) {
            return;
        }
        int minCx = (c.getX() - r) >> 4;
        int maxCx = (c.getX() + r) >> 4;
        int minCz = (c.getZ() - r) >> 4;
        int maxCz = (c.getZ() + r) >> 4;
        for (int cx = minCx; cx <= maxCx; cx++) {
            for (int cz = minCz; cz <= maxCz; cz++) {
                long key = ChunkPos.asLong(cx, cz);
                Set<TerritoryCoreBlockEntity> bucket = grid.get(key);
                if (bucket != null) {
                    bucket.remove(core);
                    if (bucket.isEmpty()) {
                        grid.remove(key);
                    }
                }
            }
        }
    }

    public static List<TerritoryCoreBlockEntity> cores(Level level) {
        Set<TerritoryCoreBlockEntity> set = CORES.get(level.dimension());
        return set == null ? new ArrayList<>() : new ArrayList<>(set);
    }

    /**
     * The active claim covering this world position, or null.
     * Contested airspace rule: when two DIFFERENT active mobile ship cores overlap the same
     * point, returns null so both skyships can fight freely.
     */
    @Nullable
    public static TerritoryCoreBlockEntity claimAt(Level level, BlockPos pos) {
        Map<Long, Set<TerritoryCoreBlockEntity>> grid = CHUNK_INDEX.get(level.dimension());
        if (grid == null) {
            return null;
        }
        Set<TerritoryCoreBlockEntity> candidates = grid.getOrDefault(
                ChunkPos.asLong(pos.getX() >> 4, pos.getZ() >> 4), Collections.emptySet());
        if (candidates.isEmpty()) {
            return null;
        }
        TerritoryCoreBlockEntity best = null;
        int mobileOwners = 0;
        TerritoryCoreBlockEntity firstMobile = null;
        for (TerritoryCoreBlockEntity core : candidates) {
            if (!core.isActive() || !core.covers(pos)) {
                continue;
            }
            if (core.isMobile()) {
                if (firstMobile == null) {
                    firstMobile = core;
                    mobileOwners = 1;
                } else if (core.getOwner() != null && !core.getOwner().equals(firstMobile.getOwner())) {
                    mobileOwners++;
                }
            }
            if (best == null || core.getTier() > best.getTier()) {
                best = core;
            }
        }
        if (mobileOwners >= 2) {
            return null; // Contested airspace!
        }
        return best;
    }

    public static boolean inSpawn(Level level, BlockPos pos) {
        if (level.dimension() != Level.OVERWORLD) {
            return false;
        }
        int r = WarfrontConfig.SPAWN_PROTECT_RADIUS;
        return Math.abs(pos.getX()) <= r && Math.abs(pos.getZ()) <= r;
    }
}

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

/** Server-side spatial index of loaded Territory Cores, per dimension (O(1) chunk lookup). */
public final class TerritoryManager {
    private static final Map<ResourceKey<Level>, Set<TerritoryCoreBlockEntity>> CORES = new ConcurrentHashMap<>();
    private static final Map<ResourceKey<Level>, Map<Long, Set<TerritoryCoreBlockEntity>>> CHUNK_INDEX = new ConcurrentHashMap<>();

    private TerritoryManager() {
    }

    public static void register(Level level, TerritoryCoreBlockEntity core) {
        ResourceKey<Level> dim = level.dimension();
        CORES.computeIfAbsent(dim, k -> ConcurrentHashMap.newKeySet()).add(core);
        indexCore(dim, core);
    }

    public static void unregister(Level level, TerritoryCoreBlockEntity core) {
        ResourceKey<Level> dim = level.dimension();
        Set<TerritoryCoreBlockEntity> set = CORES.get(dim);
        if (set != null) {
            set.remove(core);
        }
        unindexCore(dim, core);
    }

    private static void indexCore(ResourceKey<Level> dim, TerritoryCoreBlockEntity core) {
        Map<Long, Set<TerritoryCoreBlockEntity>> grid = CHUNK_INDEX.computeIfAbsent(dim, k -> new ConcurrentHashMap<>());
        BlockPos c = core.getBlockPos();
        int r = core.getRadius();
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

    private static void unindexCore(ResourceKey<Level> dim, TerritoryCoreBlockEntity core) {
        Map<Long, Set<TerritoryCoreBlockEntity>> grid = CHUNK_INDEX.get(dim);
        if (grid == null) {
            return;
        }
        BlockPos c = core.getBlockPos();
        int r = core.getRadius();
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

    /** The active claim covering this position, or null (O(1) chunk bucket lookup). */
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
        for (TerritoryCoreBlockEntity core : candidates) {
            if (core.isActive() && core.covers(pos)) {
                if (best == null || core.getTier() > best.getTier()) {
                    best = core;
                }
            }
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

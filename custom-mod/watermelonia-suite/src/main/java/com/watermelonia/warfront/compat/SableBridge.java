package com.watermelonia.warfront.compat;

import net.minecraft.core.BlockPos;
import net.minecraft.world.level.ChunkPos;
import net.minecraft.world.level.Level;
import org.joml.Vector3d;
import org.joml.Vector3dc;

import java.lang.reflect.Method;
import java.util.Collections;
import java.util.Map;
import java.util.WeakHashMap;

/**
 * Zero-hard-dependency reflection bridge for Sable / Create Aeronautics sub-levels (ships).
 * Translates a block position on a moving ship/airship into its real overworld position so
 * territory claims and spawn safe zones protect/govern ships accurately.
 */
public final class SableBridge {
    private static final boolean SABLE_PRESENT;
    private static final Object MISSING_CONTAINER = new Object();
    private static final Map<Level, Object> CONTAINER_CACHE = Collections.synchronizedMap(new WeakHashMap<>());
    private static Method getContainerMethod;
    private static Method inBoundsMethod;
    private static Method getPlotMethod;
    private static Method getSubLevelMethod;
    private static Method logicalPoseMethod;

    static {
        boolean ok = false;
        try {
            Class<?> containerCls = Class.forName("dev.ryanhcode.sable.api.sublevel.SubLevelContainer");
            getContainerMethod = containerCls.getMethod("getContainer", Level.class);
            inBoundsMethod = containerCls.getMethod("inBounds", BlockPos.class);
            getPlotMethod = containerCls.getMethod("getPlot", ChunkPos.class);

            Class<?> plotCls = getPlotMethod.getReturnType();
            for (Method m : plotCls.getMethods()) {
                if (m.getParameterCount() == 0 && m.getName().toLowerCase().contains("sublevel")) {
                    getSubLevelMethod = m;
                    break;
                }
            }

            Class<?> subLevelCls = Class.forName("dev.ryanhcode.sable.sublevel.SubLevel");
            logicalPoseMethod = subLevelCls.getMethod("logicalPose");
            ok = true;
        } catch (Throwable ignored) {
            // Sable not installed or API differs — gracefully fall back to raw BlockPos.
        }
        SABLE_PRESENT = ok;
    }

    private SableBridge() {
    }

    /** Returns true if this position sits inside a moving Create Aeronautics / Sable ship sub-level. */
    public static boolean isOnShip(Level level, BlockPos pos) {
        if (!SABLE_PRESENT || level == null || pos == null) {
            return false;
        }
        try {
            Object container = CONTAINER_CACHE.get(level);
            if (container == null) {
                container = getContainerMethod.invoke(null, level);
                CONTAINER_CACHE.put(level, container == null ? MISSING_CONTAINER : container);
            }
            return container != MISSING_CONTAINER && Boolean.TRUE.equals(inBoundsMethod.invoke(container, pos));
        } catch (Throwable ignored) {
            return false;
        }
    }

    public static BlockPos toWorldPos(Level level, BlockPos pos) {
        if (!SABLE_PRESENT || level == null || pos == null) {
            return pos;
        }
        try {
            Object container = CONTAINER_CACHE.get(level);
            if (container == null) {
                container = getContainerMethod.invoke(null, level);
                CONTAINER_CACHE.put(level, container == null ? MISSING_CONTAINER : container);
            }
            if (container == MISSING_CONTAINER || !Boolean.TRUE.equals(inBoundsMethod.invoke(container, pos))) {
                return pos;
            }
            Object plot = getPlotMethod.invoke(container, new ChunkPos(pos));
            if (plot == null || getSubLevelMethod == null) {
                return pos;
            }
            Object subLevel = getSubLevelMethod.invoke(plot);
            if (subLevel == null) {
                return pos;
            }
            Object pose = logicalPoseMethod.invoke(subLevel);
            if (pose == null) {
                return pos;
            }
            // Try transformPosition(Vector3dc) first for exact ship-rotation world coords.
            try {
                Method transform = pose.getClass().getMethod("transformPosition", Vector3dc.class);
                Object res = transform.invoke(pose, new Vector3d(pos.getX() + 0.5, pos.getY() + 0.5, pos.getZ() + 0.5));
                if (res instanceof Vector3dc v) {
                    return BlockPos.containing(v.x(), v.y(), v.z());
                }
            } catch (NoSuchMethodException ignored) {
                Method position = pose.getClass().getMethod("position");
                Object res = position.invoke(pose);
                if (res instanceof Vector3dc v) {
                    return BlockPos.containing(v.x(), v.y(), v.z());
                }
            }
        } catch (Throwable ignored) {
            // Never crash gameplay from optional compat reflection.
        }
        return pos;
    }
}

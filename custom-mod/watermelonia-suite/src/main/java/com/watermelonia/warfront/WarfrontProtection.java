package com.watermelonia.warfront;

import com.watermelonia.warfront.compat.SableBridge;
import net.minecraft.core.BlockPos;
import net.minecraft.world.level.Level;

/** Shared claim & spawn protection checks, aware of Create Aeronautics / Sable ships. */
public final class WarfrontProtection {
    private WarfrontProtection() {
    }

    public static boolean canModifyBlockAt(Level level, BlockPos rawPos) {
        if (level == null || rawPos == null) {
            return true;
        }
        BlockPos pos = SableBridge.toWorldPos(level, rawPos);
        if (TerritoryManager.inSpawn(level, pos)) {
            return false;
        }
        TerritoryCoreBlockEntity claim = TerritoryManager.claimAt(level, pos);
        return claim == null || claim.isBreached();
    }

    public static boolean isProtectedFromExplosion(Level level, BlockPos rawPos) {
        return !canModifyBlockAt(level, rawPos);
    }
}

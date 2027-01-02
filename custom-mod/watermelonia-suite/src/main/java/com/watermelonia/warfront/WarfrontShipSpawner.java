package com.watermelonia.warfront;

import com.mojang.brigadier.context.CommandContext;
import net.minecraft.ChatFormatting;
import net.minecraft.commands.CommandSourceStack;
import net.minecraft.core.BlockPos;
import net.minecraft.core.registries.BuiltInRegistries;
import net.minecraft.network.chat.Component;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.Blocks;
import net.minecraft.world.level.block.state.BlockState;

/**
 * OP-only ship template builder: /warfront spawnship <skiff|frigate|dreadnought|citadel>
 * Spawns ready-to-inspect tiered ship hulls outfitted with Aeronautics/Defense blocks & matching Territory Core.
 */
public final class WarfrontShipSpawner {
    private WarfrontShipSpawner() {
    }

    public static int spawn(CommandContext<CommandSourceStack> ctx, String type) {
        CommandSourceStack src = ctx.getSource();
        ServerLevel level = src.getLevel();
        BlockPos base = BlockPos.containing(src.getPosition()).above(3);
        String key = type.toLowerCase();

        return switch (key) {
            case "skiff" -> buildShip(src, level, base, "T1 Rind Skiff", 1, 3, 5, Blocks.COPPER_BLOCK);
            case "frigate" -> buildShip(src, level, base, "T2 Melon Alloy Frigate", 2, 4, 7, Blocks.IRON_BLOCK);
            case "dreadnought" -> buildShip(src, level, base, "T3 Seed-Forged Dreadnought", 3, 5, 9, Blocks.EMERALD_BLOCK);
            case "citadel" -> buildShip(src, level, base, "T4 Sovereign Sky Citadel", 4, 6, 11, Blocks.RED_CONCRETE);
            default -> {
                src.sendFailure(Component.literal("Unknown ship type. Use: skiff | frigate | dreadnought | citadel"));
                yield 0;
            }
        };
    }

    private static BlockState blockOr(String id, Block fallback) {
        Block b = BuiltInRegistries.BLOCK.get(ResourceLocation.parse(id));
        return (b != null && b != Blocks.AIR ? b : fallback).defaultBlockState();
    }

    private static int buildShip(CommandSourceStack src, ServerLevel level, BlockPos center,
                                 String label, int tier, int halfW, int halfL, Block trimFallback) {
        BlockState hull = blockOr("watermelonia_aviation:rind_hull_plating", Blocks.POLISHED_DEEPSLATE);
        BlockState thruster = blockOr("watermelonia_aviation:altitude_thruster", Blocks.BLAST_FURNACE);
        BlockState cleat = blockOr("watermelonia_aviation:mooring_cleat", Blocks.ANVIL);
        BlockState dock = blockOr("watermelonia_aviation:sky_dock_beacon", Blocks.BEACON);
        BlockState sentry = blockOr("watermelonia_defense:sentry_frame", Blocks.DISPENSER);
        BlockState repair = blockOr("watermelonia_defense:repair_beacon_core", Blocks.SEA_LANTERN);
        BlockState core = WarfrontRegistry.CORES.get(Math.min(3, Math.max(0, tier - 1))).get().defaultBlockState();
        BlockState trim = trimFallback.defaultBlockState();

        // Clear envelope & build stepped deck + trim + railings
        for (int x = -halfW; x <= halfW; x++) {
            for (int z = -halfL; z <= halfL; z++) {
                boolean edge = Math.abs(x) == halfW || Math.abs(z) == halfL;
                boolean bow = z == -halfL && Math.abs(x) < halfW;
                boolean stern = z == halfL;
                BlockPos dp = center.offset(x, 0, z);
                level.setBlock(dp, edge ? trim : hull, 3);
                level.setBlock(dp.above(1), Blocks.AIR.defaultBlockState(), 3);
                level.setBlock(dp.above(2), Blocks.AIR.defaultBlockState(), 3);
                if (edge && !bow && !(stern && x == 0)) {
                    level.setBlock(dp.above(1), Blocks.POLISHED_DEEPSLATE_WALL.defaultBlockState(), 3);
                }
            }
        }

        // Bow nose, stern thrusters, cleats, turrets, repair beacon, dock, and matching Territory Core
        level.setBlock(center.offset(0, 0, -halfL - 1), trim, 3);
        level.setBlock(center.offset(-halfW + 1, 0, halfL + 1), thruster, 3);
        level.setBlock(center.offset(halfW - 1, 0, halfL + 1), thruster, 3);
        if (tier >= 3) {
            level.setBlock(center.offset(0, 0, halfL + 1), thruster, 3);
        }
        level.setBlock(center.offset(-halfW, 1, 0), cleat, 3);
        level.setBlock(center.offset(halfW, 1, 0), cleat, 3);
        level.setBlock(center.above(1), core, 3);
        level.setBlock(center.offset(0, 1, halfL - 1), repair, 3);
        level.setBlock(center.offset(0, 1, -halfL + 1), dock, 3);

        // Turret hardpoints scaled by tier
        level.setBlock(center.offset(-halfW + 1, 1, -halfL + 2), sentry, 3);
        level.setBlock(center.offset(halfW - 1, 1, -halfL + 2), sentry, 3);
        if (tier >= 2) {
            level.setBlock(center.offset(-halfW + 1, 1, halfL - 2), sentry, 3);
            level.setBlock(center.offset(halfW - 1, 1, halfL - 2), sentry, 3);
        }

        src.sendSuccess(() -> Component.literal("Spawned " + label + " at " + center.toShortString()
                + " (T" + tier + " Core, Thrusters, Cleats, Sentries, Repair Beacon & Sky-Dock).")
                .withStyle(ChatFormatting.AQUA), true);
        return 1;
    }
}

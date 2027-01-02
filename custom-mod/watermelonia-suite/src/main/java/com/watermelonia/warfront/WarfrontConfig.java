package com.watermelonia.warfront;

/**
 * Tunable constants for Watermelonia Warfront. Index 0..3 = tier 1..4
 * (Rind, Melon Alloy, Seed-Forged, Sovereign). Values are starting points to tune in playtests.
 */
public final class WarfrontConfig {
    private WarfrontConfig() {
    }

    /** One "day" of upkeep = 24 hours of server uptime (ticks only advance while the server runs). */
    public static final long DAY_TICKS = 20L * 60L * 60L * 24L;
    /** Grace period after upkeep runs out before the claim is released. */
    public static final long DECAY_GRACE_TICKS = DAY_TICKS * 2L;
    public static final int MAX_STORED_DAYS = 7;

    /** Half-width (blocks) of the square claimed area, full world height. */
    public static final int[] RADIUS = {16, 24, 32, 48};
    /** Compact radius when a Territory Core is mounted on a flying Create Aeronautics / Sable ship. */
    public static final int[] SHIP_RADIUS = {12, 18, 24, 32};
    public static final int[] MAX_HEALTH = {1500, 4000, 9000, 20000};
    /** Upkeep units consumed per day. */
    public static final int[] DAILY_COST = {2, 4, 8, 16};

    /** Below this fraction of core health the claim is "breached" and protection drops. */
    public static final double BREACH_FRACTION = 0.5;
    /** Damage multiplier while no member of the claim is online. */
    public static final double OFFLINE_DAMAGE_MULT = 0.5;
    /** Damage multiplier when a charge is a lower tier than the core. */
    public static final double LOW_TIER_DAMAGE_MULT = 0.25;

    public static final int CHARGE_BASE_DAMAGE = 250;
    public static final int CHARGE_FUSE_TICKS = 60;
    public static final int CHARGE_BLAST_RADIUS = 3;
    public static final double CHARGE_CORE_RANGE = 8.0;
    /** Max blast resistance a charge of each tier can destroy. */
    public static final float[] CHARGE_RESISTANCE_CAP = {9.0f, 100.0f, 1200.0f, Float.MAX_VALUE};

    public static final int REGEN_IDLE_TICKS = 600;

    /** PvP-free, explosion-free area around the world origin (spawn and the Tower). */
    public static final int SPAWN_PROTECT_RADIUS = 128;
    public static final int RESPAWN_GRACE_TICKS = 1200;

    /** Upkeep value of accepted payment items (registry id -> units). */
    public static int upkeepValue(String itemId) {
        return switch (itemId) {
            case "minecraft:diamond" -> 4;
            case "watermelonia_machines:melon_alloy_ingot" -> 2;
            case "watermelonia_machines:rind_plate" -> 1;
            default -> 0;
        };
    }
}

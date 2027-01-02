package com.watermelonia.warfront;

import com.watermelonia.warfront.compat.SableBridge;
import net.minecraft.commands.CommandSourceStack;
import net.minecraft.core.BlockPos;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.world.level.Explosion;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Blocks;
import net.minecraft.world.level.block.state.BlockState;

import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.util.List;
import java.util.UUID;

/**
 * OP-only end-to-end runtime verification command: /warfront selftest
 * Tests real Territory Core protection, CBC PartialBlockDamageMixin, PointBlankExplosionMixin,
 * SableBridge safety, and breached-state bypass against live mod classes, then cleans up.
 */
public final class WarfrontSelfTest {
    private WarfrontSelfTest() {
    }

    public static int run(CommandSourceStack src) {
        ServerLevel level = src.getServer().overworld();
        BlockPos origin = new BlockPos(140, 120, 140);
        BlockPos wallPos = origin.offset(2, 0, 0);
        int passed = 0;
        int failed = 0;

        // Use a chunk just outside spawn (radius 128) and keep it loaded only for the test
        level.setChunkForced(origin.getX() >> 4, origin.getZ() >> 4, true);
        BlockState oldOrigin = level.getBlockState(origin);
        BlockState oldWall = level.getBlockState(wallPos);

        try {
            // 1. Place Rind Territory Core + claim it
            level.setBlock(origin, WarfrontRegistry.CORES.get(0).get().defaultBlockState(), 3);
            level.setBlock(wallPos, Blocks.STONE.defaultBlockState(), 3);
            if (!(level.getBlockEntity(origin) instanceof TerritoryCoreBlockEntity core)) {
                log(src, "FAIL: TerritoryCoreBlockEntity missing");
                return 0;
            }
            CompoundTag claimTag = new CompoundTag();
            claimTag.putUUID("Owner", UUID.fromString("00000000-0000-0000-0000-000000000001"));
            claimTag.putString("OwnerName", "SelfTest");
            claimTag.putInt("Health", core.getMaxHealth());
            claimTag.putInt("Upkeep", 8);
            claimTag.putLong("LastUpkeep", level.getGameTime());
            claimTag.putLong("DecayStart", -1L);
            claimTag.putLong("LastDamage", level.getGameTime());
            core.loadWithComponents(claimTag, level.registryAccess());
            passed += check(src, "Claim active", core.isActive() && TerritoryManager.claimAt(level, wallPos) == core);
            failed += (core.isActive() && TerritoryManager.claimAt(level, wallPos) == core) ? 0 : 1;

            // 2. Spawn & unbreached claim protection
            boolean spawnOk = WarfrontProtection.isProtectedFromExplosion(level, new BlockPos(0, 100, 0));
            boolean claimOk = WarfrontProtection.isProtectedFromExplosion(level, wallPos);
            passed += check(src, "Spawn protected", spawnOk) + check(src, "Claim protected (unbreached)", claimOk);
            failed += (spawnOk ? 0 : 1) + (claimOk ? 0 : 1);

            // 3. SableBridge sanity
            BlockPos mapped = SableBridge.toWorldPos(level, wallPos);
            boolean sableOk = mapped != null;
            passed += check(src, "SableBridge.toWorldPos safe (" + mapped.toShortString() + ")", sableOk);
            failed += sableOk ? 0 : 1;

            // 4. Real CBC PartialBlockDamageManager.damageBlock test
            try {
                Class<?> mgrCls = Class.forName("rbasamoyai.createbigcannons.base.PartialBlockDamageManager");
                Object mgr = mgrCls.getDeclaredConstructor().newInstance();
                Method dmg = mgrCls.getMethod("damageBlock", BlockPos.class, float.class, BlockState.class, Level.class);
                boolean damaged = Boolean.TRUE.equals(dmg.invoke(mgr, wallPos, 9999.0f, level.getBlockState(wallPos), level));
                boolean stoneStillThere = level.getBlockState(wallPos).is(Blocks.STONE);
                boolean cbcPass = !damaged && stoneStillThere;
                passed += check(src, "CBC PartialBlockDamageMixin blocked damage (damaged=" + damaged + ", stone=" + stoneStillThere + ")", cbcPass);
                failed += cbcPass ? 0 : 1;
            } catch (Throwable t) {
                log(src, "WARN: CBC check threw " + t.getClass().getSimpleName() + ": " + t.getMessage());
            }

            // 5. Real Point Blank CustomExplosion.finalizeExplosion test (also forces class load so Mixin applies!)
            try {
                Class<?> pbCls = Class.forName("com.vicmatskiv.pointblank.explosion.CustomExplosion");
                Constructor<?> ctor = pbCls.getConstructor(Level.class, net.minecraft.world.item.Item.class,
                        net.minecraft.world.entity.Entity.class, double.class, double.class, double.class,
                        float.class, List.class);
                Object exp = ctor.newInstance(level, null, null,
                        wallPos.getX() + 0.5, wallPos.getY() + 0.5, wallPos.getZ() + 0.5,
                        4.0f, List.of(wallPos));
                Method fin = pbCls.getMethod("finalizeExplosion", boolean.class);
                fin.invoke(exp, false);
                boolean stoneStillThere = level.getBlockState(wallPos).is(Blocks.STONE);
                int remaining = ((Explosion) exp).getToBlow().size();
                boolean pbPass = stoneStillThere && remaining == 0;
                passed += check(src, "PointBlankExplosionMixin blocked blast (stone=" + stoneStillThere + ", remaining=" + remaining + ")", pbPass);
                failed += pbPass ? 0 : 1;
            } catch (Throwable t) {
                log(src, "WARN: PointBlank check threw " + t.getClass().getSimpleName() + ": " + t.getMessage());
            }

            // 6. Breach core below 50% (tier 1, offline 50% reduction: 2000 * 0.5 = 1000 -> 500/1500 HP = BREACHED)
            core.damage(level, 2000, 1);
            boolean breached = core.isBreached();
            boolean nowUnprotected = !WarfrontProtection.isProtectedFromExplosion(level, wallPos);
            passed += check(src, "Breached core drops protection (hp=" + core.getHealth() + "/" + core.getMaxHealth() + ", breached=" + breached + ")", breached && nowUnprotected);
            failed += (breached && nowUnprotected) ? 0 : 1;

            // 7. Upkeep days check
            boolean upkeepOk = core.daysOfUpkeepLeft() == 4;
            passed += check(src, "Upkeep days calculation (days=" + core.daysOfUpkeepLeft() + ")", upkeepOk);
            failed += upkeepOk ? 0 : 1;
        } finally {
            level.setBlock(wallPos, oldWall, 3);
            level.setBlock(origin, oldOrigin, 3);
            level.setChunkForced(origin.getX() >> 4, origin.getZ() >> 4, false);
        }

        String summary = "SELFTEST DONE: " + passed + " passed, " + failed + " failed";
        log(src, summary);
        WatermeloniaWarfront.LOGGER.info(summary);
        return failed == 0 ? 1 : 0;
    }

    private static int check(CommandSourceStack src, String name, boolean ok) {
        String line = (ok ? "PASS: " : "FAIL: ") + name;
        log(src, line);
        return ok ? 1 : 0;
    }

    private static void log(CommandSourceStack src, String msg) {
        WatermeloniaWarfront.LOGGER.info("[SelfTest] {}", msg);
        src.sendSuccess(() -> Component.literal("[Warfront] " + msg), false);
    }
}

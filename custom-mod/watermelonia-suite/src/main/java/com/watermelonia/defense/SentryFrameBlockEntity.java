package com.watermelonia.defense;

import net.minecraft.core.BlockPos;
import net.minecraft.core.HolderLookup;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.protocol.Packet;
import net.minecraft.network.protocol.game.ClientGamePacketListener;
import net.minecraft.network.protocol.game.ClientboundBlockEntityDataPacket;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.entity.EntityType;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.monster.Enemy;
import net.minecraft.world.entity.projectile.AbstractArrow;
import net.minecraft.world.entity.projectile.Arrow;
import net.minecraft.world.level.ClipContext;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.AABB;
import net.minecraft.world.phys.BlockHitResult;
import net.minecraft.world.phys.HitResult;
import net.minecraft.world.phys.Vec3;

import java.util.List;

/**
 * Block entity backing {@link SentryFrameBlock}. Every 20 ticks, scans for
 * hostile mobs within 16 blocks, syncs aim yaw/pitch + recoil trigger to
 * clients for the 3D kinetic turret renderer, and fires an arrow at the
 * closest target with unobstructed line of sight.
 */
public class SentryFrameBlockEntity extends BlockEntity {
    private static final int FIRE_INTERVAL_TICKS = 20;
    private static final double RANGE = 16.0;
    private static final double RANGE_SQ = RANGE * RANGE;
    private static final float ARROW_VELOCITY = 1.8f;
    private static final double ARROW_BASE_DAMAGE = 4.0;
    private static final double MUZZLE_OFFSET = 0.65;

    private int cooldown = 0;
    private int targetMode = 0; // 0 = Hostiles Only, 1 = Non-Members (PvP), 2 = Hostiles & Non-Members
    private float targetYaw = 0.0f;
    private float targetPitch = 0.0f;
    private boolean hasTarget = false;
    private int recoilTicks = 0;

    public SentryFrameBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.SENTRY_FRAME.get(), pos, state);
    }

    public float getTargetYaw() {
        return targetYaw;
    }

    public float getTargetPitch() {
        return targetPitch;
    }

    public boolean hasTarget() {
        return hasTarget;
    }

    public int getRecoilTicks() {
        return recoilTicks;
    }

    public int getTargetMode() {
        return targetMode;
    }

    public void setTargetMode(int mode) {
        this.targetMode = Math.floorMod(mode, 3);
        setChanged();
    }

    public static void clientTick(Level level, BlockPos pos, BlockState state, SentryFrameBlockEntity blockEntity) {
        if (blockEntity.recoilTicks > 0) {
            blockEntity.recoilTicks--;
        }
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, SentryFrameBlockEntity blockEntity) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }
        if (blockEntity.recoilTicks > 0) {
            blockEntity.recoilTicks--;
        }
        if (++blockEntity.cooldown < FIRE_INTERVAL_TICKS) {
            return;
        }
        blockEntity.cooldown = 0;

        Vec3 origin = Vec3.atCenterOf(pos);
        AABB searchBox = new AABB(pos).inflate(RANGE);

        final int mode = blockEntity.targetMode;
        final com.watermelonia.warfront.TerritoryCoreBlockEntity claim =
                com.watermelonia.warfront.TerritoryManager.claimAt(
                        serverLevel, com.watermelonia.warfront.compat.SableBridge.toWorldPos(serverLevel, pos));
        final boolean inSpawn = com.watermelonia.warfront.TerritoryManager.inSpawn(
                serverLevel, com.watermelonia.warfront.compat.SableBridge.toWorldPos(serverLevel, pos));

        List<LivingEntity> hostiles = serverLevel.getEntitiesOfClass(
                LivingEntity.class,
                searchBox,
                entity -> {
                    if (!entity.isAlive()) return false;
                    if (entity instanceof net.minecraft.world.entity.player.Player p) {
                        if (inSpawn || mode == 0 || p.isCreative() || p.isSpectator()) return false;
                        return claim == null || !claim.isMember(p.getUUID());
                    }
                    return mode != 1 && entity instanceof Enemy;
                }
        );
        if (hostiles.isEmpty()) {
            if (blockEntity.hasTarget) {
                blockEntity.hasTarget = false;
                blockEntity.syncToClients(serverLevel, pos, state);
            }
            return;
        }

        LivingEntity closest = null;
        double closestDistSq = RANGE_SQ + 0.001;

        for (LivingEntity candidate : hostiles) {
            double distSq = candidate.distanceToSqr(origin);
            if (distSq > RANGE_SQ || distSq >= closestDistSq) {
                continue;
            }
            if (hasLineOfSight(serverLevel, origin, candidate)) {
                closest = candidate;
                closestDistSq = distSq;
            }
        }

        if (closest == null) {
            if (blockEntity.hasTarget) {
                blockEntity.hasTarget = false;
                blockEntity.syncToClients(serverLevel, pos, state);
            }
            return;
        }

        Vec3 targetCenter = closest.getBoundingBox().getCenter();
        Vec3 toTarget = targetCenter.subtract(origin);
        double length = toTarget.length();
        if (length < 1e-4) {
            return;
        }

        Vec3 dir = toTarget.scale(1.0 / length);
        Vec3 muzzle = origin.add(dir.scale(MUZZLE_OFFSET));
        double horizDist = Math.sqrt(dir.x * dir.x + dir.z * dir.z);

        blockEntity.hasTarget = true;
        blockEntity.targetYaw = (float) Math.toDegrees(Math.atan2(dir.x, dir.z));
        blockEntity.targetPitch = (float) Math.toDegrees(Math.atan2(dir.y, horizDist));
        blockEntity.recoilTicks = 6;
        blockEntity.syncToClients(serverLevel, pos, state);

        Arrow arrow = new Arrow(EntityType.ARROW, serverLevel);
        arrow.setPos(muzzle.x, muzzle.y, muzzle.z);
        arrow.setBaseDamage(ARROW_BASE_DAMAGE);
        arrow.pickup = AbstractArrow.Pickup.DISALLOWED;
        arrow.shoot(dir.x, dir.y + horizDist * 0.08, dir.z, ARROW_VELOCITY, 1.0f);
        serverLevel.addFreshEntity(arrow);

        serverLevel.playSound(null, pos, SoundEvents.DISPENSER_LAUNCH, SoundSource.BLOCKS, 1.0f, 1.2f);
        serverLevel.sendParticles(ParticleTypes.CRIT, muzzle.x, muzzle.y, muzzle.z, 6, 0.1, 0.1, 0.1, 0.05);
    }

    private void syncToClients(ServerLevel level, BlockPos pos, BlockState state) {
        setChanged();
        level.sendBlockUpdated(pos, state, state, Block.UPDATE_CLIENTS);
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        tag.putFloat("TargetYaw", targetYaw);
        tag.putFloat("TargetPitch", targetPitch);
        tag.putBoolean("HasTarget", hasTarget);
        tag.putInt("RecoilTicks", recoilTicks);
        tag.putInt("TargetMode", targetMode);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        targetYaw = tag.getFloat("TargetYaw");
        targetPitch = tag.getFloat("TargetPitch");
        hasTarget = tag.getBoolean("HasTarget");
        recoilTicks = tag.getInt("RecoilTicks");
        targetMode = tag.getInt("TargetMode");
    }

    @Override
    public CompoundTag getUpdateTag(HolderLookup.Provider registries) {
        return saveWithoutMetadata(registries);
    }

    @Override
    public Packet<ClientGamePacketListener> getUpdatePacket() {
        return ClientboundBlockEntityDataPacket.create(this);
    }

    private static boolean hasLineOfSight(ServerLevel level, Vec3 origin, LivingEntity target) {
        Vec3 targetCenter = target.getBoundingBox().getCenter();
        Vec3 toTarget = targetCenter.subtract(origin);
        double length = toTarget.length();
        if (length < 1e-4) {
            return true;
        }

        // Start the ray just outside the sentry block so it never clips itself.
        Vec3 start = origin.add(toTarget.scale(Math.min(MUZZLE_OFFSET, length) / length));
        BlockHitResult hit = level.clip(new ClipContext(
                start,
                targetCenter,
                ClipContext.Block.COLLIDER,
                ClipContext.Fluid.NONE,
                target
        ));
        return hit.getType() == HitResult.Type.MISS;
    }
}

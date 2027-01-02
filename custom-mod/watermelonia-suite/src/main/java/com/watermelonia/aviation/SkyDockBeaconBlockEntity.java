package com.watermelonia.aviation;

import net.minecraft.core.BlockPos;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.world.effect.MobEffectInstance;
import net.minecraft.world.effect.MobEffects;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.AABB;

import java.util.List;

/**
 * Block entity backing {@link SkyDockBeaconBlock}.
 * Drives the spinning 3D diamond crystal & docking halo renderer on the client
 * and grants 4s of cushioned Slow Falling every 20 ticks to players within 10 blocks
 * horizontally and 0..18 blocks above on the server.
 */
public class SkyDockBeaconBlockEntity extends BlockEntity {
    public static final int PULSE_INTERVAL_TICKS = 20;
    public static final double HORIZONTAL_RANGE = 10.0;
    public static final double VERTICAL_RANGE_ABOVE = 18.0;
    public static final int SLOW_FALLING_DURATION_TICKS = 80;

    private int tickCounter = 0;

    public SkyDockBeaconBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.SKY_DOCK_BEACON.get(), pos, state);
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, SkyDockBeaconBlockEntity be) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }
        if (++be.tickCounter < PULSE_INTERVAL_TICKS) {
            return;
        }
        be.tickCounter = 0;

        AABB landingEnvelope = new AABB(
                pos.getX() - HORIZONTAL_RANGE,
                pos.getY(),
                pos.getZ() - HORIZONTAL_RANGE,
                pos.getX() + 1.0 + HORIZONTAL_RANGE,
                pos.getY() + 1.0 + VERTICAL_RANGE_ABOVE,
                pos.getZ() + 1.0 + HORIZONTAL_RANGE
        );

        List<Player> pilots = serverLevel.getEntitiesOfClass(
                Player.class,
                landingEnvelope,
                player -> player.isAlive() && !player.isSpectator()
        );
        for (Player pilot : pilots) {
            pilot.addEffect(new MobEffectInstance(
                    MobEffects.SLOW_FALLING,
                    SLOW_FALLING_DURATION_TICKS,
                    0,
                    true,
                    false,
                    true
            ));
        }
    }
}

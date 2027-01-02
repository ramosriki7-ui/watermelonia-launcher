package com.watermelonia.logistics;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.world.effect.MobEffectInstance;
import net.minecraft.world.effect.MobEffects;
import net.minecraft.world.entity.Entity;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.state.BlockState;

import java.util.List;

/**
 * High-speed Alpine City road surface block that grants Movement Speed
 * (Speed II on Compressed Rind Asphalt, Speed III on Inductive Lane Marker)
 * to players and player-ridden mounts walking across it.
 */
public class RindRoadBlock extends Block {
    private static final int SPEED_DURATION_TICKS = 60;
    private static final int REFRESH_THRESHOLD_TICKS = 45;

    private final int speedAmplifier;
    private final String tooltipKey;

    public RindRoadBlock(Properties properties, int speedAmplifier, String tooltipKey) {
        super(properties);
        this.speedAmplifier = speedAmplifier;
        this.tooltipKey = tooltipKey;
    }

    @Override
    public void stepOn(Level level, BlockPos pos, BlockState state, Entity entity) {
        super.stepOn(level, pos, state, entity);
        if (level.isClientSide()) {
            return;
        }
        if (entity instanceof Player player && !player.isSpectator()) {
            grantRoadSpeed(player);
        } else if (entity instanceof LivingEntity mount
                && mount.getControllingPassenger() instanceof Player rider
                && !rider.isSpectator()) {
            grantRoadSpeed(mount);
        }
    }

    private void grantRoadSpeed(LivingEntity target) {
        MobEffectInstance current = target.getEffect(MobEffects.MOVEMENT_SPEED);
        if (current == null
                || current.getAmplifier() < speedAmplifier
                || current.getDuration() <= REFRESH_THRESHOLD_TICKS) {
            target.addEffect(new MobEffectInstance(
                    MobEffects.MOVEMENT_SPEED,
                    SPEED_DURATION_TICKS,
                    speedAmplifier,
                    true,
                    false,
                    true
            ));
        }
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable(tooltipKey).withStyle(ChatFormatting.AQUA));
    }
}

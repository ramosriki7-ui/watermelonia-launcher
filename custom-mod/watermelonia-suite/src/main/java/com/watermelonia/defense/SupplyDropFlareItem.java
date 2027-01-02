package com.watermelonia.defense;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResultHolder;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;

import java.util.List;

/**
 * Tactical supply drop flare that emits a vertical flame/smoke signal beam
 * and broadcasts the player's coordinates to chat with minimal server overhead.
 */
public class SupplyDropFlareItem extends Item {
    private static final int BEAM_STEPS = 24;
    private static final int COOLDOWN_TICKS = 60;

    public SupplyDropFlareItem(Properties properties) {
        super(properties);
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        if (!level.isClientSide() && level instanceof ServerLevel serverLevel) {
            BlockPos pos = player.blockPosition();
            double x = player.getX();
            double y = player.getY() + 0.5;
            double z = player.getZ();

            for (int i = 0; i < BEAM_STEPS; i++) {
                double py = y + (i * 0.75);
                serverLevel.sendParticles(ParticleTypes.FLAME, x, py, z, 2, 0.06, 0.08, 0.06, 0.01);
                if (i % 2 == 0) {
                    serverLevel.sendParticles(ParticleTypes.CAMPFIRE_COSY_SMOKE, x, py + 0.25, z, 1, 0.08, 0.1, 0.08, 0.015);
                }
            }

            serverLevel.playSound(null, pos, SoundEvents.FIREWORK_ROCKET_LAUNCH, SoundSource.PLAYERS, 1.0f, 1.1f);

            if (serverLevel.getServer() != null) {
                serverLevel.getServer().getPlayerList().broadcastSystemMessage(
                        Component.translatable(
                                "message.watermelonia_defense.supply_drop_flare.beacon",
                                player.getDisplayName(),
                                pos.getX(),
                                pos.getY(),
                                pos.getZ()
                        ).withStyle(ChatFormatting.GOLD),
                        false
                );
            }

            player.getCooldowns().addCooldown(this, COOLDOWN_TICKS);
            if (!player.getAbilities().instabuild) {
                stack.shrink(1);
            }
        }
        return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("item.watermelonia_defense.supply_drop_flare.tooltip")
                .withStyle(ChatFormatting.GOLD));
    }
}

package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryManager;
import net.minecraft.ChatFormatting;
import net.minecraft.core.component.DataComponents;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResultHolder;
import net.minecraft.world.effect.MobEffectInstance;
import net.minecraft.world.effect.MobEffects;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.item.component.CustomData;
import net.minecraft.world.level.Level;
import net.minecraft.world.phys.Vec3;

import java.util.List;

/** One-shot consumable mini-spell scroll matching the Sovereign Juice Grimoire. */
public class RindRunestoneItem extends Item {
    private static final String MODE_KEY = "RuneMode";
    private static final String[] MODES = {"Mini Ward", "Mini Blink", "Mini Burst"};
    private static final ChatFormatting[] COLORS = {ChatFormatting.GREEN, ChatFormatting.AQUA, ChatFormatting.GOLD};

    public RindRunestoneItem(Properties properties) {
        super(properties);
    }

    private static int getMode(ItemStack stack) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        return Math.floorMod(tag.getInt(MODE_KEY), MODES.length);
    }

    private static void setMode(ItemStack stack, int mode) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        tag.putInt(MODE_KEY, Math.floorMod(mode, MODES.length));
        stack.set(DataComponents.CUSTOM_DATA, CustomData.of(tag));
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        if (player.isShiftKeyDown()) {
            int next = (getMode(stack) + 1) % MODES.length;
            setMode(stack, next);
            if (!level.isClientSide()) {
                player.displayClientMessage(Component.literal("Runestone: " + MODES[next]).withStyle(COLORS[next]), true);
                level.playSound(null, player.blockPosition(), SoundEvents.ENCHANTMENT_TABLE_USE, SoundSource.PLAYERS, 0.5f, 1.3f);
            }
            return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
        }

        if (level instanceof ServerLevel serverLevel) {
            int mode = getMode(stack);
            switch (mode) {
                case 0 -> {
                    player.addEffect(new MobEffectInstance(MobEffects.DAMAGE_RESISTANCE, 60, 0));
                    player.addEffect(new MobEffectInstance(MobEffects.ABSORPTION, 60, 0));
                }
                case 1 -> {
                    Vec3 dash = player.getLookAngle().scale(1.15).add(0, 0.2, 0);
                    player.setDeltaMovement(dash);
                    player.hurtMarked = true;
                }
                case 2 -> {
                    Vec3 pos = player.position();
                    boolean inSpawn = TerritoryManager.inSpawn(serverLevel, player.blockPosition());
                    for (LivingEntity target : serverLevel.getEntitiesOfClass(LivingEntity.class, player.getBoundingBox().inflate(3.5))) {
                        if (target == player || !target.isAlive()) {
                            continue;
                        }
                        if (target instanceof Player && (inSpawn || TerritoryManager.inSpawn(serverLevel, target.blockPosition()))) {
                            continue;
                        }
                        target.knockback(0.9f, pos.x - target.getX(), pos.z - target.getZ());
                        target.hurt(serverLevel.damageSources().magic(), 2.5f);
                    }
                }
            }
            serverLevel.playSound(null, player.blockPosition(), SoundEvents.AMETHYST_BLOCK_CHIME, SoundSource.PLAYERS, 0.8f, 1.2f);
            player.displayClientMessage(Component.literal("Used " + MODES[mode]).withStyle(COLORS[mode]), true);
            if (!player.getAbilities().instabuild) {
                stack.shrink(1);
            }
            player.getCooldowns().addCooldown(this, 80);
        }
        return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        int mode = getMode(stack);
        tooltip.add(Component.literal("Rune: " + MODES[mode]).withStyle(COLORS[mode]));
        tooltip.add(Component.literal("Consumable | Sneak + Right-Click: Cycle").withStyle(ChatFormatting.DARK_GRAY));
    }
}

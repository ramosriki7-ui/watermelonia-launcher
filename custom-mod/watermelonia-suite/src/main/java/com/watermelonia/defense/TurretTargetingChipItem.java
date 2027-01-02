package com.watermelonia.defense;

import net.minecraft.ChatFormatting;
import net.minecraft.core.component.DataComponents;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.InteractionResultHolder;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.item.component.CustomData;
import net.minecraft.world.item.context.UseOnContext;
import net.minecraft.world.level.Level;

import java.util.List;

/** Programs a SentryFrame's targeting mode: Hostiles Only, Non-Members (PvP), or Raiders & All. */
public class TurretTargetingChipItem extends Item {
    private static final String MODE_KEY = "TargetMode";
    private static final String[] MODES = {"Hostiles Only", "Non-Members (PvP)", "Raiders & All"};
    private static final ChatFormatting[] COLORS = {ChatFormatting.GREEN, ChatFormatting.AQUA, ChatFormatting.RED};

    public TurretTargetingChipItem(Properties properties) {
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
                player.displayClientMessage(Component.literal("Chip Mode: " + MODES[next]).withStyle(COLORS[next]), true);
                level.playSound(null, player.blockPosition(), SoundEvents.UI_BUTTON_CLICK.value(), SoundSource.PLAYERS, 0.7f, 1.2f);
            }
            return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
        }
        return InteractionResultHolder.pass(stack);
    }

    @Override
    public InteractionResult useOn(UseOnContext ctx) {
        Level level = ctx.getLevel();
        if (level.getBlockEntity(ctx.getClickedPos()) instanceof SentryFrameBlockEntity sentry) {
            if (!level.isClientSide()) {
                int mode = getMode(ctx.getItemInHand());
                sentry.setTargetMode(mode);
                level.playSound(null, ctx.getClickedPos(), SoundEvents.ANVIL_USE, SoundSource.BLOCKS, 0.6f, 1.4f);
                if (ctx.getPlayer() != null) {
                    ctx.getPlayer().displayClientMessage(Component.literal("Sentry Mode: " + MODES[mode]).withStyle(COLORS[mode]), true);
                }
            }
            return InteractionResult.sidedSuccess(level.isClientSide());
        }
        return InteractionResult.PASS;
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        int mode = getMode(stack);
        tooltip.add(Component.literal("Mode: " + MODES[mode]).withStyle(COLORS[mode]));
        tooltip.add(Component.literal("Use on Sentry Frame to program | Sneak+RClick: Cycle").withStyle(ChatFormatting.DARK_GRAY));
    }
}

package com.watermelonia.arsenal;

import net.minecraft.ChatFormatting;
import net.minecraft.core.component.DataComponents;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.item.component.CustomData;

import java.util.List;

/** Stamped PvP proof-of-kill token redeemable at any Bounty Board for Diamonds. */
public class SovereignDogTagItem extends Item {
    private static final String KEY_VICTIM = "VictimName";
    private static final String KEY_BOUNTY = "Bounty";

    public SovereignDogTagItem(Properties properties) {
        super(properties);
    }

    public static ItemStack createForKill(String victimName, int diamonds) {
        ItemStack stack = new ItemStack(ModItems.SOVEREIGN_DOG_TAG.get());
        CompoundTag tag = new CompoundTag();
        tag.putString(KEY_VICTIM, victimName == null || victimName.isEmpty() ? "Unknown" : victimName);
        tag.putInt(KEY_BOUNTY, Math.max(1, Math.min(16, diamonds)));
        stack.set(DataComponents.CUSTOM_DATA, CustomData.of(tag));
        return stack;
    }

    public static int getBounty(ItemStack stack) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        return tag.contains(KEY_BOUNTY) ? tag.getInt(KEY_BOUNTY) : 2;
    }

    public static String getVictim(ItemStack stack) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        return tag.contains(KEY_VICTIM) ? tag.getString(KEY_VICTIM) : "Unknown";
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        tooltip.add(Component.literal("Victim: " + getVictim(stack)).withStyle(ChatFormatting.RED));
        tooltip.add(Component.literal("Bounty: " + getBounty(stack) + " Diamond(s)").withStyle(ChatFormatting.AQUA));
        tooltip.add(Component.literal("Redeem at any Bounty Board").withStyle(ChatFormatting.DARK_GRAY));
    }
}

package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryManager;
import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.ItemInteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Items;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.BlockHitResult;

/** Turns PvP Sovereign Dog Tags into Diamonds and reports active territory count. */
public class BountyBoardBlock extends Block {
    public BountyBoardBlock(Properties properties) {
        super(properties);
    }

    @Override
    protected ItemInteractionResult useItemOn(ItemStack stack, BlockState state, Level level, BlockPos pos,
                                              Player player, InteractionHand hand, BlockHitResult hit) {
        if (!(stack.getItem() instanceof SovereignDogTagItem)) {
            return ItemInteractionResult.PASS_TO_DEFAULT_BLOCK_INTERACTION;
        }
        if (level.isClientSide()) {
            return ItemInteractionResult.SUCCESS;
        }
        int reward = SovereignDogTagItem.getBounty(stack) * stack.getCount();
        stack.shrink(stack.getCount());
        int remaining = reward;
        while (remaining > 0) {
            int give = Math.min(64, remaining);
            ItemStack payout = new ItemStack(Items.DIAMOND, give);
            if (!player.getInventory().add(payout)) {
                player.drop(payout, false);
            }
            remaining -= give;
        }
        level.playSound(null, pos, SoundEvents.EXPERIENCE_ORB_PICKUP, SoundSource.PLAYERS, 0.9f, 1.1f);
        player.displayClientMessage(Component.literal("Redeemed " + reward + " Diamond(s)!").withStyle(ChatFormatting.AQUA), true);
        return ItemInteractionResult.CONSUME;
    }

    @Override
    protected InteractionResult useWithoutItem(BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hit) {
        if (!level.isClientSide()) {
            int count = TerritoryManager.cores(level).size();
            player.displayClientMessage(Component.literal("Bounty Board — Right-click with a Sovereign Dog Tag for Diamonds. Active territories: " + count).withStyle(ChatFormatting.GOLD), false);
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }
}

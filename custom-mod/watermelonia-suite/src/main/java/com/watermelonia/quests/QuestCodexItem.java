package com.watermelonia.quests;

import net.minecraft.ChatFormatting;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerPlayer;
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
 * Handheld Watermelonia Quest Codex item (watermelonia:quest_codex).
 * Right-clicking opens the full-screen graphical QuestCodexScreen on the client.
 */
public class QuestCodexItem extends Item {
    public QuestCodexItem(Properties properties) {
        super(properties);
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        level.playSound(
                player,
                player.getX(),
                player.getY(),
                player.getZ(),
                SoundEvents.BOOK_PAGE_TURN,
                SoundSource.PLAYERS,
                0.85F,
                1.05F
        );

        if (level.isClientSide()) {
            ClientQuestState.requestOpenScreen();
        } else if (player instanceof ServerPlayer serverPlayer) {
            QuestNetwork.syncToPlayer(serverPlayer);
        }

        return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext context, List<Component> tooltip, TooltipFlag flag) {
        tooltip.add(Component.literal("Watermelonia v4.0 Campaign Tome (Chapters I-VIII)")
                .withStyle(ChatFormatting.GOLD));
        tooltip.add(Component.literal("Right-click or press [H] to open the Quest Codex")
                .withStyle(ChatFormatting.GRAY));
    }
}

package com.watermelonia.warfront;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.BlockHitResult;
import org.jetbrains.annotations.Nullable;

/**
 * Indestructible showcase Territory Core placed at Spawn (0, 121, 0).
 * Acts as a live tutorial monument teaching new players how claims, upkeep, raids & ships work.
 */
public class SpawnCitadelCoreBlock extends Block implements EntityBlock {
    public SpawnCitadelCoreBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new SpawnCitadelCoreBlockEntity(pos, state);
    }

    @Override
    protected InteractionResult useWithoutItem(BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hit) {
        if (!level.isClientSide()) {
            player.displayClientMessage(Component.literal("Watermelonia Citadel Core ").withStyle(ChatFormatting.GREEN, ChatFormatting.BOLD)
                    .append(Component.literal("(Spawn Safe Zone — Indestructible)").withStyle(ChatFormatting.GRAY)), false);
            player.displayClientMessage(Component.literal("• 128m around Spawn is PvP-free & explosion-free. Beyond that: raids any time!").withStyle(ChatFormatting.YELLOW), false);
            player.displayClientMessage(Component.literal("• Craft a Territory Core (T1–T4) to claim land or mount on a flying Aeronautics ship.").withStyle(ChatFormatting.AQUA), false);
            player.displayClientMessage(Component.literal("• Pay upkeep with Rind Plates, Melon Alloy, or Diamonds (hoppers/belts work!). Cmd: /warfront info").withStyle(ChatFormatting.WHITE), false);
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }
}

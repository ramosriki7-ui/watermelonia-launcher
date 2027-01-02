package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.ItemInteractionResult;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.entity.BlockEntityTicker;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.BlockHitResult;
import org.jetbrains.annotations.Nullable;

/** Claims the area around it. Tiers 1-4 = Rind, Melon Alloy, Seed-Forged, Sovereign. */
public class TerritoryCoreBlock extends Block implements EntityBlock {
    private final int tier;

    public TerritoryCoreBlock(Properties properties, int tier) {
        super(properties);
        this.tier = tier;
    }

    public int getTier() {
        return tier;
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new TerritoryCoreBlockEntity(pos, state);
    }

    @Nullable
    @Override
    @SuppressWarnings("unchecked")
    public <T extends BlockEntity> BlockEntityTicker<T> getTicker(Level level, BlockState state, BlockEntityType<T> type) {
        if (level.isClientSide() || type != WarfrontRegistry.TERRITORY_CORE_BE.get()) {
            return null;
        }
        return (BlockEntityTicker<T>) (BlockEntityTicker<TerritoryCoreBlockEntity>) TerritoryCoreBlockEntity::serverTick;
    }

    @Override
    public void setPlacedBy(Level level, BlockPos pos, BlockState state, @Nullable LivingEntity placer, ItemStack stack) {
        super.setPlacedBy(level, pos, state, placer, stack);
        if (!level.isClientSide() && placer instanceof Player player
                && level.getBlockEntity(pos) instanceof TerritoryCoreBlockEntity core) {
            core.claimBy(player);
            player.displayClientMessage(Component.literal("Territory claimed. Feed it Rind Plates, Melon Alloy or Diamonds "
                    + "to pay upkeep (right-click). Radius " + core.getRadius() + " blocks."), false);
        }
    }

    @Override
    protected ItemInteractionResult useItemOn(ItemStack stack, BlockState state, Level level, BlockPos pos,
                                              Player player, InteractionHand hand, BlockHitResult hit) {
        if (level.isClientSide()) {
            return ItemInteractionResult.SUCCESS;
        }
        if (level.getBlockEntity(pos) instanceof TerritoryCoreBlockEntity core && core.isActive()
                && WarfrontConfig.upkeepValue(net.minecraft.core.registries.BuiltInRegistries.ITEM.getKey(stack.getItem()).toString()) > 0) {
            if (!core.isMember(player.getUUID())) {
                player.displayClientMessage(Component.literal("Only members can pay upkeep."), true);
                return ItemInteractionResult.CONSUME;
            }
            int used = core.addUpkeep(stack);
            player.displayClientMessage(Component.literal(used > 0
                    ? "Added upkeep. Protected for about " + core.daysOfUpkeepLeft() + " day(s)."
                    : "Upkeep storage is full (max " + WarfrontConfig.MAX_STORED_DAYS + " days)."), true);
            return ItemInteractionResult.CONSUME;
        }
        return ItemInteractionResult.PASS_TO_DEFAULT_BLOCK_INTERACTION;
    }

    @Override
    protected InteractionResult useWithoutItem(BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hit) {
        if (level.isClientSide()) {
            return InteractionResult.SUCCESS;
        }
        if (level.getBlockEntity(pos) instanceof TerritoryCoreBlockEntity core) {
            if (!core.isActive()) {
                player.displayClientMessage(Component.literal("Unclaimed territory core (claim lapsed). Break and re-place it."), false);
                return InteractionResult.CONSUME;
            }
            String status = core.isBreached() ? "BREACHED" : (core.isDecaying() ? "DECAYING (no upkeep!)" : "Secure");
            player.displayClientMessage(Component.literal("Territory of " + core.getOwnerName()
                    + " | Tier " + core.getTier() + " | Radius " + core.getRadius()
                    + " | HP " + core.getHealth() + "/" + core.getMaxHealth()
                    + " | " + status + " | Upkeep: " + core.daysOfUpkeepLeft() + " day(s)"), false);
            if (core.isMember(player.getUUID())) {
                player.displayClientMessage(Component.literal("Daily cost: " + core.getDailyCost()
                        + " units (Diamond=4, Melon Alloy=2, Rind Plate=1). Use /warfront trust <player> to add members."), false);
            }
        }
        return InteractionResult.CONSUME;
    }
}

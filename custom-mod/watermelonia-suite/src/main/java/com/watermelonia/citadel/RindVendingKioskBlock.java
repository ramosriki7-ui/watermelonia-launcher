package com.watermelonia.citadel;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.ItemInteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Items;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.BlockHitResult;
import net.neoforged.neoforge.items.ItemHandlerHelper;
import org.jetbrains.annotations.Nullable;

import java.util.List;

/**
 * Vending kiosk block with an associated {@link RindVendingKioskBlockEntity}.
 * Right-clicking with an Emerald exchanges 1 Emerald for 2x Juice Cell (default)
 * or 4x Golden Carrot rations (toggled via empty-hand click) with an XP chime.
 */
public class RindVendingKioskBlock extends Block implements EntityBlock {
    public RindVendingKioskBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new RindVendingKioskBlockEntity(pos, state);
    }

    @Override
    protected ItemInteractionResult useItemOn(
            ItemStack stack, BlockState state, Level level, BlockPos pos,
            Player player, InteractionHand hand, BlockHitResult hitResult) {
        if (!stack.is(Items.EMERALD)) {
            return ItemInteractionResult.PASS_TO_DEFAULT_BLOCK_INTERACTION;
        }

        if (level.isClientSide()) {
            return ItemInteractionResult.SUCCESS;
        }

        if (level instanceof ServerLevel serverLevel
                && level.getBlockEntity(pos) instanceof RindVendingKioskBlockEntity kiosk) {
            if (!player.getAbilities().instabuild) {
                stack.shrink(1);
            }

            boolean rations = kiosk.isVendRations();
            ItemStack payout = rations
                    ? new ItemStack(Items.GOLDEN_CARROT, 4)
                    : new ItemStack(com.watermelonia.machines.ModItems.JUICE_CELL.get(), 2);

            ItemHandlerHelper.giveItemToPlayer(player, payout);
            serverLevel.playSound(
                    null, pos, SoundEvents.EXPERIENCE_ORB_PICKUP, SoundSource.BLOCKS, 0.9f, 1.25f);
            serverLevel.sendParticles(
                    ParticleTypes.HAPPY_VILLAGER,
                    pos.getX() + 0.5, pos.getY() + 0.85, pos.getZ() + 0.5,
                    8, 0.25, 0.2, 0.25, 0.02
            );

            String label = rations ? "4× Golden Carrot Rations" : "2× Juice Cell";
            player.displayClientMessage(
                    Component.literal("Rind Vending Kiosk: Dispensed " + label + " (1 Emerald)")
                            .withStyle(ChatFormatting.GREEN),
                    true
            );
        }
        return ItemInteractionResult.CONSUME;
    }

    @Override
    protected InteractionResult useWithoutItem(
            BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hitResult) {
        if (!player.getMainHandItem().isEmpty() || !player.getOffhandItem().isEmpty()) {
            return InteractionResult.PASS;
        }
        if (!level.isClientSide()
                && level instanceof ServerLevel serverLevel
                && level.getBlockEntity(pos) instanceof RindVendingKioskBlockEntity kiosk) {
            boolean rations = kiosk.toggleMode();
            serverLevel.playSound(null, pos, SoundEvents.LEVER_CLICK, SoundSource.BLOCKS, 0.6f, rations ? 1.1f : 1.3f);
            String modeDesc = rations
                    ? "[Field Rations] 1 Emerald → 4× Golden Carrot"
                    : "[Power Supply] 1 Emerald → 2× Juice Cell";
            player.displayClientMessage(
                    Component.literal("Rind Vending Kiosk mode: " + modeDesc + " (empty-hand click to toggle)")
                            .withStyle(ChatFormatting.AQUA),
                    true
            );
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("tooltip.watermelonia_citadel.rind_vending_kiosk")
                .withStyle(ChatFormatting.GREEN));
    }
}

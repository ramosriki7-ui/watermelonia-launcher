package com.watermelonia.machines;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.core.Direction;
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
import org.jetbrains.annotations.Nullable;

import java.util.List;

/**
 * Melon Juicer block backed by {@link MelonJuicerBlockEntity}.
 * Right-clicking with 2x Melon Slices presses 1x Melon Essence; right-clicking
 * with 1x whole Melon block presses 5x Melon Essence with splash particles & sound.
 */
public class MelonJuicerBlock extends Block implements EntityBlock {
    public MelonJuicerBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new MelonJuicerBlockEntity(pos, state);
    }

    @Override
    protected ItemInteractionResult useItemOn(
            ItemStack stack, BlockState state, Level level, BlockPos pos,
            Player player, InteractionHand hand, BlockHitResult hitResult) {
        boolean isWholeMelon = stack.is(Items.MELON);
        boolean isSlice = stack.is(Items.MELON_SLICE);
        if (!isWholeMelon && !isSlice) {
            return ItemInteractionResult.PASS_TO_DEFAULT_BLOCK_INTERACTION;
        }

        if (level.isClientSide()) {
            return ItemInteractionResult.SUCCESS;
        }

        if (level instanceof ServerLevel serverLevel
                && level.getBlockEntity(pos) instanceof MelonJuicerBlockEntity juicer) {
            Item essenceItem = com.watermelonia.agriculture.ModItems.MELON_ESSENCE.get();

            if (isWholeMelon) {
                if (!player.getAbilities().instabuild) {
                    stack.shrink(1);
                }
                popEssenceWithEffects(serverLevel, pos, new ItemStack(essenceItem, 5));
                player.displayClientMessage(
                        Component.literal("Melon Juicer: Pressed 1× Melon → 5× Melon Essence!")
                                .withStyle(ChatFormatting.GREEN),
                        true
                );
                return ItemInteractionResult.CONSUME;
            }

            // Melon Slice handling (2 slices -> 1 essence, supports single-slice loading too)
            if (juicer.getStoredSlices() >= 1) {
                if (!player.getAbilities().instabuild) {
                    stack.shrink(1);
                }
                juicer.setStoredSlices(0);
                popEssenceWithEffects(serverLevel, pos, new ItemStack(essenceItem, 1));
                player.displayClientMessage(
                        Component.literal("Melon Juicer: Pressed 2× Melon Slices → 1× Melon Essence!")
                                .withStyle(ChatFormatting.GREEN),
                        true
                );
            } else if (stack.getCount() >= 2 || player.getAbilities().instabuild) {
                if (!player.getAbilities().instabuild) {
                    stack.shrink(2);
                }
                popEssenceWithEffects(serverLevel, pos, new ItemStack(essenceItem, 1));
                player.displayClientMessage(
                        Component.literal("Melon Juicer: Pressed 2× Melon Slices → 1× Melon Essence!")
                                .withStyle(ChatFormatting.GREEN),
                        true
                );
            } else {
                stack.shrink(1);
                juicer.setStoredSlices(1);
                serverLevel.playSound(null, pos, SoundEvents.SLIME_SQUISH_SMALL, SoundSource.BLOCKS, 0.7f, 1.2f);
                serverLevel.sendParticles(
                        ParticleTypes.SPLASH,
                        pos.getX() + 0.5, pos.getY() + 1.02, pos.getZ() + 0.5,
                        6, 0.15, 0.08, 0.15, 0.02
                );
                player.displayClientMessage(
                        Component.literal("Melon Juicer: 1/2 Melon Slices loaded — add 1 more to press!")
                                .withStyle(ChatFormatting.YELLOW),
                        true
                );
            }
        }
        return ItemInteractionResult.CONSUME;
    }

    @Override
    protected InteractionResult useWithoutItem(
            BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hitResult) {
        if (!player.getMainHandItem().isEmpty() || !player.getOffhandItem().isEmpty()) {
            return InteractionResult.PASS;
        }
        if (!level.isClientSide() && level.getBlockEntity(pos) instanceof MelonJuicerBlockEntity juicer) {
            String bufferMsg = juicer.getStoredSlices() > 0 ? " (1/2 Slice buffered)" : "";
            player.displayClientMessage(
                    Component.literal("Melon Juicer" + bufferMsg
                            + ": Right-click with 2× Melon Slices (→ 1 Essence) or 1× Melon (→ 5 Essence)")
                            .withStyle(ChatFormatting.AQUA),
                    true
            );
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }

    @Override
    protected void onRemove(BlockState state, Level level, BlockPos pos, BlockState newState, boolean movedByPiston) {
        if (!state.is(newState.getBlock())) {
            if (!level.isClientSide() && level.getBlockEntity(pos) instanceof MelonJuicerBlockEntity juicer
                    && juicer.getStoredSlices() > 0) {
                Block.popResource(level, pos, new ItemStack(Items.MELON_SLICE, juicer.getStoredSlices()));
            }
        }
        super.onRemove(state, level, pos, newState, movedByPiston);
    }

    private static void popEssenceWithEffects(ServerLevel serverLevel, BlockPos pos, ItemStack output) {
        Block.popResourceFromFace(serverLevel, pos, Direction.UP, output);
        serverLevel.playSound(null, pos, SoundEvents.GENERIC_SPLASH, SoundSource.BLOCKS, 0.55f, 1.35f);
        serverLevel.playSound(null, pos, SoundEvents.SLIME_SQUISH, SoundSource.BLOCKS, 0.75f, 1.15f);
        serverLevel.sendParticles(
                ParticleTypes.SPLASH,
                pos.getX() + 0.5, pos.getY() + 1.05, pos.getZ() + 0.5,
                14, 0.22, 0.12, 0.22, 0.05
        );
        serverLevel.sendParticles(
                ParticleTypes.HAPPY_VILLAGER,
                pos.getX() + 0.5, pos.getY() + 1.1, pos.getZ() + 0.5,
                5, 0.2, 0.15, 0.2, 0.02
        );
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("tooltip.watermelonia_machines.melon_juicer")
                .withStyle(ChatFormatting.GREEN));
    }
}

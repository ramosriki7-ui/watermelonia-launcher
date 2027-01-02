package com.watermelonia.machines;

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
import net.minecraft.world.level.block.entity.BlockEntityTicker;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.phys.BlockHitResult;
import org.jetbrains.annotations.Nullable;

import java.util.List;

/**
 * Bio-Melon Generator block backed by {@link BioMelonGeneratorBlockEntity} for
 * animated Create-style flywheel rotor, real FE generation, and adjacent cable pushing.
 */
public class BioMelonGeneratorBlock extends Block implements EntityBlock {
    public static final int MELON_SLICE_BURN_TICKS = 400;
    public static final int MELON_ESSENCE_BURN_TICKS = 1_200;

    public BioMelonGeneratorBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new BioMelonGeneratorBlockEntity(pos, state);
    }

    @Nullable
    @Override
    public <T extends BlockEntity> BlockEntityTicker<T> getTicker(
            Level level, BlockState state, BlockEntityType<T> type) {
        if (level.isClientSide()) {
            return null;
        }
        return type == ModBlockEntities.BIO_MELON_GENERATOR.get()
                ? (lvl, pos, st, be) -> BioMelonGeneratorBlockEntity.serverTick(
                        lvl, pos, st, (BioMelonGeneratorBlockEntity) be)
                : null;
    }

    @Override
    protected ItemInteractionResult useItemOn(
            ItemStack stack, BlockState state, Level level, BlockPos pos,
            Player player, InteractionHand hand, BlockHitResult hitResult) {
        int fuelTicks = 0;
        if (stack.is(Items.MELON_SLICE)) {
            fuelTicks = MELON_SLICE_BURN_TICKS;
        } else if (stack.is(com.watermelonia.agriculture.ModItems.MELON_ESSENCE.get())) {
            fuelTicks = MELON_ESSENCE_BURN_TICKS;
        }

        if (fuelTicks <= 0) {
            return ItemInteractionResult.PASS_TO_DEFAULT_BLOCK_INTERACTION;
        }

        if (level.isClientSide()) {
            return ItemInteractionResult.SUCCESS;
        }

        if (level instanceof ServerLevel serverLevel
                && level.getBlockEntity(pos) instanceof BioMelonGeneratorBlockEntity generator) {
            if (!generator.addFuel(fuelTicks)) {
                player.displayClientMessage(
                        Component.literal("Bio-Melon Generator fuel tank full (320 FE/t | "
                                + (generator.getBurnTicks() / 20) + "s remaining)")
                                .withStyle(ChatFormatting.GOLD),
                        true
                );
                return ItemInteractionResult.CONSUME;
            }

            if (!player.getAbilities().instabuild) {
                stack.shrink(1);
            }

            serverLevel.playSound(
                    null, pos, SoundEvents.COMPOSTER_FILL_SUCCESS, SoundSource.BLOCKS, 0.85f, 1.15f);
            serverLevel.sendParticles(
                    ParticleTypes.HAPPY_VILLAGER,
                    pos.getX() + 0.5, pos.getY() + 1.1, pos.getZ() + 0.5,
                    6, 0.25, 0.15, 0.25, 0.02
            );
            showStatus(player, generator);
        }
        return ItemInteractionResult.CONSUME;
    }

    @Override
    protected InteractionResult useWithoutItem(
            BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hitResult) {
        if (!player.getMainHandItem().isEmpty() || !player.getOffhandItem().isEmpty()) {
            return InteractionResult.PASS;
        }
        if (!level.isClientSide() && level.getBlockEntity(pos) instanceof BioMelonGeneratorBlockEntity generator) {
            showStatus(player, generator);
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }

    private static void showStatus(Player player, BioMelonGeneratorBlockEntity generator) {
        int rate = generator.getCurrentGenerationRate();
        int secs = generator.getBurnTicks() / 20;
        String mode = secs > 0 ? "Active (" + secs + "s fuel)" : "Ambient Bio-Trickle";
        player.displayClientMessage(
                Component.literal(String.format(
                        "Bio-Melon Generator: %,d FE/t [%s] | Buffer: %,d / %,d FE",
                        rate, mode, generator.getEnergy(), BioMelonGeneratorBlockEntity.CAPACITY))
                        .withStyle(secs > 0 ? ChatFormatting.GREEN : ChatFormatting.YELLOW),
                true
        );
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("tooltip.watermelonia_machines.bio_melon_generator")
                .withStyle(ChatFormatting.GREEN));
    }
}

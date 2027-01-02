package com.watermelonia.industry;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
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
 * Sovereign Juice Reactor block backed by {@link SovereignJuiceReactorBlockEntity}
 * for Create-style animated 3D plasma core rendering and 12k/24k FE/t generation.
 */
public class SovereignJuiceReactorBlock extends Block implements EntityBlock {
    public SovereignJuiceReactorBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new SovereignJuiceReactorBlockEntity(pos, state);
    }

    @Nullable
    @Override
    public <T extends BlockEntity> BlockEntityTicker<T> getTicker(
            Level level, BlockState state, BlockEntityType<T> type) {
        if (level.isClientSide()) {
            return null;
        }
        return type == ModBlockEntities.SOVEREIGN_JUICE_REACTOR.get()
                ? (lvl, pos, st, be) -> SovereignJuiceReactorBlockEntity.serverTick(
                        lvl, pos, st, (SovereignJuiceReactorBlockEntity) be)
                : null;
    }

    @Override
    protected InteractionResult useWithoutItem(
            BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hitResult) {
        if (!player.getMainHandItem().isEmpty() || !player.getOffhandItem().isEmpty()) {
            return InteractionResult.PASS;
        }
        if (!level.isClientSide()
                && level.getBlockEntity(pos) instanceof SovereignJuiceReactorBlockEntity reactor) {
            boolean boosted = reactor.isCryoBoosted();
            String status = boosted
                    ? "CRYO-BOOSTED (Cryo-Juice Radiator linked)"
                    : "Standard (place Cryo-Juice Radiator adjacent for 24,000 FE/t!)";
            player.displayClientMessage(
                    Component.literal(String.format(
                            "Sovereign Juice Reactor: %,d FE/t [%s] | Buffer: %,d / %,d FE",
                            reactor.getCurrentGenerationRate(),
                            status,
                            reactor.getEnergy(),
                            SovereignJuiceReactorBlockEntity.CAPACITY))
                            .withStyle(boosted ? ChatFormatting.AQUA : ChatFormatting.GOLD),
                    true
            );
        }
        return InteractionResult.sidedSuccess(level.isClientSide());
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("tooltip.watermelonia_industry.sovereign_juice_reactor")
                .withStyle(ChatFormatting.AQUA));
    }
}

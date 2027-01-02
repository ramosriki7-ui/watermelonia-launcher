package com.watermelonia.industry;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

import java.util.List;

/**
 * Cryo Juice Radiator block backed by {@link CryoJuiceRadiatorBlockEntity}
 * for Create-style oscillating cryo ring rendering and multiblock reactor cooling synergy.
 */
public class CryoJuiceRadiatorBlock extends Block implements EntityBlock {
    public CryoJuiceRadiatorBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new CryoJuiceRadiatorBlockEntity(pos, state);
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable("tooltip.watermelonia_industry.cryo_juice_radiator")
                .withStyle(ChatFormatting.AQUA));
    }
}

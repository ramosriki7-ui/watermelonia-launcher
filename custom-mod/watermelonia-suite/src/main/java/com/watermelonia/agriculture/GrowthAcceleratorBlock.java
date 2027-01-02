package com.watermelonia.agriculture;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.tags.BlockTags;
import net.minecraft.util.RandomSource;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.CropBlock;
import net.minecraft.world.level.block.EntityBlock;
import net.minecraft.world.level.block.StemBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

import java.util.List;

/**
 * Accelerates crop growth in a column up to 8 blocks directly above this block.
 * Backed by {@link GrowthAcceleratorBlockEntity} for animated 3D kinetic rendering.
 */
public class GrowthAcceleratorBlock extends Block implements EntityBlock {
    private static final int TICK_INTERVAL = 20;
    private static final int RANGE_UP = 8;

    public GrowthAcceleratorBlock(Properties properties) {
        super(properties);
    }

    @Nullable
    @Override
    public BlockEntity newBlockEntity(BlockPos pos, BlockState state) {
        return new GrowthAcceleratorBlockEntity(pos, state);
    }

    @Override
    protected void onPlace(BlockState state, Level level, BlockPos pos, BlockState oldState, boolean movedByPiston) {
        super.onPlace(state, level, pos, oldState, movedByPiston);
        if (!level.isClientSide && !oldState.is(this)) {
            level.scheduleTick(pos, this, TICK_INTERVAL);
        }
    }

    @Override
    protected void tick(BlockState state, ServerLevel level, BlockPos pos, RandomSource random) {
        accelerateAbove(level, pos, random);
        level.scheduleTick(pos, this, TICK_INTERVAL);
    }

    @Override
    protected void randomTick(BlockState state, ServerLevel level, BlockPos pos, RandomSource random) {
        if (!level.getBlockTicks().hasScheduledTick(pos, this)) {
            level.scheduleTick(pos, this, TICK_INTERVAL);
        }
    }

    private void accelerateAbove(ServerLevel level, BlockPos pos, RandomSource random) {
        for (int dy = 1; dy <= RANGE_UP; dy++) {
            BlockPos targetPos = pos.above(dy);
            BlockState targetState = level.getBlockState(targetPos);
            if (isAcceleratableCrop(targetState) && targetState.isRandomlyTicking()) {
                targetState.randomTick(level, targetPos, random);
            }
        }
    }

    private static boolean isAcceleratableCrop(BlockState state) {
        Block block = state.getBlock();
        return block instanceof CropBlock || block instanceof StemBlock || state.is(BlockTags.CROPS);
    }

    @Override
    public void appendHoverText(ItemStack stack, Item.TooltipContext context, List<Component> tooltip, TooltipFlag flag) {
        tooltip.add(Component.translatable("tooltip.watermelonia_agriculture.growth_accelerator_block")
                .withStyle(ChatFormatting.GREEN));
    }
}

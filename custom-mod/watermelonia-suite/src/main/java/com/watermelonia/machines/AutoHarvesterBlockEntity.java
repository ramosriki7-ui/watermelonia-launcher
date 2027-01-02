package com.watermelonia.machines;

import net.minecraft.core.BlockPos;
import net.minecraft.core.Direction;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.Container;
import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.CropBlock;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.entity.HopperBlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.neoforged.neoforge.capabilities.Capabilities;
import net.neoforged.neoforge.items.IItemHandler;
import net.neoforged.neoforge.items.ItemHandlerHelper;

import java.util.List;

/**
 * Block entity backing {@link AutoHarvesterBlock}.
 * Every 40 ticks, scans a 5x5 horizontal area (dx=-2..2, dz=-2..2, dy=0..1)
 * for mature {@link CropBlock}s, harvests their loot-table drops (deducting 1
 * matching seed for in-place replanting at age 0), and inserts drops into any
 * adjacent inventory ({@link IItemHandler} / {@link Container}) or pops them on top.
 */
public class AutoHarvesterBlockEntity extends BlockEntity {
    public static final int HARVEST_INTERVAL_TICKS = 40;
    public static final int HORIZONTAL_RADIUS = 2;

    private int tickCounter = 0;

    public AutoHarvesterBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.AUTO_HARVESTER.get(), pos, state);
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, AutoHarvesterBlockEntity be) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }
        if (++be.tickCounter < HARVEST_INTERVAL_TICKS) {
            return;
        }
        be.tickCounter = 0;

        boolean harvestedAny = false;
        for (int dy = 0; dy <= 1; dy++) {
            for (int dx = -HORIZONTAL_RADIUS; dx <= HORIZONTAL_RADIUS; dx++) {
                for (int dz = -HORIZONTAL_RADIUS; dz <= HORIZONTAL_RADIUS; dz++) {
                    if (dx == 0 && dy == 0 && dz == 0) {
                        continue;
                    }
                    BlockPos targetPos = pos.offset(dx, dy, dz);
                    BlockState targetState = serverLevel.getBlockState(targetPos);
                    if (targetState.getBlock() instanceof CropBlock crop && crop.isMaxAge(targetState)) {
                        List<ItemStack> drops = Block.getDrops(
                                targetState, serverLevel, targetPos, serverLevel.getBlockEntity(targetPos));
                        deductReplantSeed(drops, crop);

                        serverLevel.setBlock(targetPos, crop.getStateForAge(0), Block.UPDATE_ALL);
                        serverLevel.sendParticles(
                                ParticleTypes.COMPOSTER,
                                targetPos.getX() + 0.5, targetPos.getY() + 0.4, targetPos.getZ() + 0.5,
                                4, 0.2, 0.15, 0.2, 0.01
                        );

                        for (ItemStack drop : drops) {
                            if (!drop.isEmpty()) {
                                storeOrPopDrop(serverLevel, pos, drop.copy());
                            }
                        }
                        harvestedAny = true;
                    }
                }
            }
        }

        if (harvestedAny) {
            serverLevel.playSound(null, pos, SoundEvents.CROP_BREAK, SoundSource.BLOCKS, 0.75f, 1.05f);
        }
    }

    private static void deductReplantSeed(List<ItemStack> drops, CropBlock crop) {
        for (ItemStack stack : drops) {
            if (!stack.isEmpty()
                    && stack.getItem() instanceof BlockItem blockItem
                    && blockItem.getBlock() == crop) {
                stack.shrink(1);
                return;
            }
        }
    }

    private static void storeOrPopDrop(ServerLevel level, BlockPos harvesterPos, ItemStack stack) {
        ItemStack remainder = stack;
        for (Direction dir : Direction.values()) {
            if (remainder.isEmpty()) {
                return;
            }
            BlockPos adjPos = harvesterPos.relative(dir);
            Direction accessSide = dir.getOpposite();

            IItemHandler handler = level.getCapability(Capabilities.ItemHandler.BLOCK, adjPos, accessSide);
            if (handler != null) {
                remainder = ItemHandlerHelper.insertItemStacked(handler, remainder, false);
                continue;
            }

            BlockEntity adjBe = level.getBlockEntity(adjPos);
            if (adjBe instanceof Container container) {
                remainder = HopperBlockEntity.addItem(null, container, remainder, accessSide);
            }
        }

        if (!remainder.isEmpty()) {
            Block.popResourceFromFace(level, harvesterPos, Direction.UP, remainder);
        }
    }
}

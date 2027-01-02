package com.watermelonia.arsenal;

import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.state.BlockState;
import net.minecraft.world.level.block.state.StateDefinition;
import net.minecraft.world.level.block.state.properties.BooleanProperty;
import net.minecraft.world.phys.AABB;
import net.minecraft.world.phys.BlockHitResult;

import java.util.List;

/** Toggleable PvP duel/arena totem: opens a duel ring and heals/resets fighters when turned off. */
public class ArenaRindTotemBlock extends Block {
    public static final BooleanProperty ACTIVE = BooleanProperty.create("active");

    public ArenaRindTotemBlock(Properties properties) {
        super(properties);
        this.registerDefaultState(this.stateDefinition.any().setValue(ACTIVE, false));
    }

    @Override
    protected void createBlockStateDefinition(StateDefinition.Builder<Block, BlockState> builder) {
        builder.add(ACTIVE);
    }

    @Override
    protected InteractionResult useWithoutItem(BlockState state, Level level, BlockPos pos, Player player, BlockHitResult hit) {
        if (level.isClientSide() || !(level instanceof ServerLevel serverLevel)) {
            return InteractionResult.SUCCESS;
        }
        boolean nowActive = !state.getValue(ACTIVE);
        serverLevel.setBlock(pos, state.setValue(ACTIVE, nowActive), 3);
        List<Player> fighters = serverLevel.getEntitiesOfClass(Player.class, new AABB(pos).inflate(24.0), Player::isAlive);

        if (nowActive) {
            serverLevel.playSound(null, pos, SoundEvents.BEACON_ACTIVATE, SoundSource.BLOCKS, 1.0f, 1.1f);
            serverLevel.sendParticles(ParticleTypes.TOTEM_OF_UNDYING, pos.getX() + 0.5, pos.getY() + 1.2, pos.getZ() + 0.5, 24, 1.2, 0.8, 1.2, 0.08);
            Component msg = Component.literal("Arena ACTIVE — Duel Zone Open (20m)").withStyle(ChatFormatting.GOLD);
            for (Player p : fighters) {
                p.displayClientMessage(msg, true);
            }
        } else {
            serverLevel.playSound(null, pos, SoundEvents.BEACON_DEACTIVATE, SoundSource.BLOCKS, 1.0f, 0.9f);
            serverLevel.sendParticles(ParticleTypes.HAPPY_VILLAGER, pos.getX() + 0.5, pos.getY() + 1.1, pos.getZ() + 0.5, 18, 1.0, 0.6, 1.0, 0.04);
            Component msg = Component.literal("Arena Reset — Fighters Healed").withStyle(ChatFormatting.GREEN);
            for (Player p : fighters) {
                p.setHealth(p.getMaxHealth());
                p.removeAllEffects();
                p.displayClientMessage(msg, true);
            }
        }
        return InteractionResult.CONSUME;
    }
}

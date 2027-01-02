package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryCoreBlockEntity;
import com.watermelonia.warfront.TerritoryManager;
import net.minecraft.ChatFormatting;
import net.minecraft.core.BlockPos;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResultHolder;
import net.minecraft.world.effect.MobEffectInstance;
import net.minecraft.world.effect.MobEffects;
import net.minecraft.world.entity.LivingEntity;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;
import net.minecraft.world.level.Level;

import java.util.List;

/** 48m tactical thermal recon scope: highlights nearby entities and pings the nearest enemy Territory Core. */
public class JuiceThermalScopeItem extends Item {
    public JuiceThermalScopeItem(Properties properties) {
        super(properties);
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        if (level instanceof ServerLevel serverLevel) {
            List<LivingEntity> targets = serverLevel.getEntitiesOfClass(
                    LivingEntity.class,
                    player.getBoundingBox().inflate(48.0),
                    e -> e != player && e.isAlive());
            for (LivingEntity target : targets) {
                target.addEffect(new MobEffectInstance(MobEffects.GLOWING, 120, 0, false, false));
            }

            BlockPos playerPos = player.blockPosition();
            TerritoryCoreBlockEntity nearest = null;
            double bestDistSq = Double.MAX_VALUE;
            for (TerritoryCoreBlockEntity core : TerritoryManager.cores(serverLevel)) {
                if (!core.isActive() || core.isMember(player.getUUID())) {
                    continue;
                }
                double d = playerPos.distSqr(core.getEffectiveWorldPos());
                if (d < bestDistSq) {
                    bestDistSq = d;
                    nearest = core;
                }
            }

            String coreMsg;
            if (nearest != null) {
                BlockPos cp = nearest.getEffectiveWorldPos();
                int dist = (int) Math.sqrt(bestDistSq);
                String dir = cardinal(playerPos, cp);
                String kind = nearest.isMobile() ? " Ship" : "";
                coreMsg = " | Nearest Core: " + dist + "m " + dir + " (T" + nearest.getTier() + kind + ")";
            } else {
                coreMsg = " | No enemy cores loaded";
            }

            player.displayClientMessage(Component.literal("Thermal Ping: " + targets.size() + " target(s)" + coreMsg).withStyle(ChatFormatting.AQUA), true);
            serverLevel.playSound(null, playerPos, SoundEvents.SPYGLASS_USE, SoundSource.PLAYERS, 0.7f, 1.1f);
            player.getCooldowns().addCooldown(this, 160);
        }
        return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
    }

    private static String cardinal(BlockPos from, BlockPos to) {
        int dx = to.getX() - from.getX();
        int dz = to.getZ() - from.getZ();
        return Math.abs(dx) > Math.abs(dz) ? (dx > 0 ? "E" : "W") : (dz > 0 ? "S" : "N");
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        tooltip.add(Component.literal("48m Thermal Scan: Reveals targets & nearest enemy core").withStyle(ChatFormatting.AQUA));
        tooltip.add(Component.literal("Detects land & flying Aeronautics ship cores").withStyle(ChatFormatting.DARK_GRAY));
    }
}

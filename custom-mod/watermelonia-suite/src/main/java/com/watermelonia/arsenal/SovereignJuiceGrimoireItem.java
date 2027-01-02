package com.watermelonia.arsenal;

import com.watermelonia.warfront.TerritoryCoreBlockEntity;
import com.watermelonia.warfront.TerritoryManager;
import net.minecraft.ChatFormatting;
import net.minecraft.core.component.DataComponents;
import net.minecraft.core.particles.DustParticleOptions;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.server.level.ServerPlayer;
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
import net.minecraft.world.item.UseAnim;
import net.minecraft.world.item.component.CustomData;
import net.minecraft.world.level.Level;
import net.minecraft.world.phys.Vec3;
import org.joml.Vector3f;

import java.util.List;

/**
 * Strangeways-inspired PvP rune-cast grimoire.
 * Sneak + Right-Click cycles runes; Hold Right-Click (>= 0.5s) telegraphs and casts.
 */
public class SovereignJuiceGrimoireItem extends Item {
    private static final String RUNE_KEY = "ActiveRune";
    private static final int CHARGE_TICKS = 10;

    private static final String[] RUNE_NAMES = {"◈ Rind Ward", "⚡ Juice Blink", "✦ Seed Burst", "⬡ Breach Pulse"};
    private static final ChatFormatting[] RUNE_COLORS = {
            ChatFormatting.GREEN, ChatFormatting.AQUA, ChatFormatting.GOLD, ChatFormatting.RED
    };
    private static final Vector3f[] RUNE_RGB = {
            new Vector3f(0.2f, 0.95f, 0.45f),
            new Vector3f(0.2f, 0.85f, 1.0f),
            new Vector3f(1.0f, 0.82f, 0.2f),
            new Vector3f(1.0f, 0.2f, 0.25f)
    };
    private static final int[] RUNE_COOLDOWN = {240, 120, 160, 200};

    public SovereignJuiceGrimoireItem(Properties properties) {
        super(properties);
    }

    private static int getActiveRune(ItemStack stack) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        return Math.floorMod(tag.getInt(RUNE_KEY), RUNE_NAMES.length);
    }

    private static void setActiveRune(ItemStack stack, int rune) {
        CompoundTag tag = stack.getOrDefault(DataComponents.CUSTOM_DATA, CustomData.EMPTY).copyTag();
        tag.putInt(RUNE_KEY, Math.floorMod(rune, RUNE_NAMES.length));
        stack.set(DataComponents.CUSTOM_DATA, CustomData.of(tag));
    }

    @Override
    public InteractionResultHolder<ItemStack> use(Level level, Player player, InteractionHand hand) {
        ItemStack stack = player.getItemInHand(hand);
        if (player.isShiftKeyDown()) {
            int next = (getActiveRune(stack) + 1) % RUNE_NAMES.length;
            setActiveRune(stack, next);
            if (!level.isClientSide()) {
                player.displayClientMessage(Component.literal(RUNE_NAMES[next]).withStyle(RUNE_COLORS[next]), true);
                level.playSound(null, player.blockPosition(), SoundEvents.ENCHANTMENT_TABLE_USE, SoundSource.PLAYERS, 0.6f, 1.1f + next * 0.08f);
            }
            return InteractionResultHolder.sidedSuccess(stack, level.isClientSide());
        }
        player.startUsingItem(hand);
        return InteractionResultHolder.consume(stack);
    }

    @Override
    public int getUseDuration(ItemStack stack, LivingEntity entity) {
        return 72000;
    }

    @Override
    public UseAnim getUseAnimation(ItemStack stack) {
        return UseAnim.BOW;
    }

    @Override
    public void onUseTick(Level level, LivingEntity entity, ItemStack stack, int remainingUseTicks) {
        if (!(level instanceof ServerLevel serverLevel) || remainingUseTicks % 4 != 0) {
            return;
        }
        int rune = getActiveRune(stack);
        DustParticleOptions dust = new DustParticleOptions(RUNE_RGB[rune], 1.1f);
        Vec3 pos = entity.position();
        double radius = 0.85;
        for (int i = 0; i < 8; i++) {
            double angle = (Math.PI * 2.0 * i) / 8.0 + (remainingUseTicks * 0.15);
            serverLevel.sendParticles(dust, pos.x + Math.cos(angle) * radius, pos.y + 0.9, pos.z + Math.sin(angle) * radius, 1, 0, 0, 0, 0);
        }
    }

    @Override
    public void releaseUsing(ItemStack stack, Level level, LivingEntity entity, int timeCharged) {
        if (!(entity instanceof ServerPlayer player) || !(level instanceof ServerLevel serverLevel)) {
            return;
        }
        int charge = getUseDuration(stack, entity) - timeCharged;
        if (charge < CHARGE_TICKS) {
            return;
        }

        int rune = getActiveRune(stack);
        switch (rune) {
            case 0 -> { // Rind Ward
                player.addEffect(new MobEffectInstance(MobEffects.DAMAGE_RESISTANCE, 100, 1));
                player.addEffect(new MobEffectInstance(MobEffects.ABSORPTION, 100, 1));
                serverLevel.playSound(null, player.blockPosition(), SoundEvents.SHIELD_BLOCK, SoundSource.PLAYERS, 0.9f, 1.2f);
            }
            case 1 -> { // Juice Blink
                Vec3 dash = player.getLookAngle().scale(1.65).add(0, 0.25, 0);
                player.setDeltaMovement(dash);
                player.hurtMarked = true;
                serverLevel.sendParticles(ParticleTypes.END_ROD, player.getX(), player.getY() + 1.0, player.getZ(), 14, 0.25, 0.4, 0.25, 0.06);
                serverLevel.playSound(null, player.blockPosition(), SoundEvents.ENDERMAN_TELEPORT, SoundSource.PLAYERS, 0.75f, 1.35f);
            }
            case 2 -> { // Seed Burst
                Vec3 origin = player.position();
                boolean inSpawn = TerritoryManager.inSpawn(serverLevel, player.blockPosition());
                for (LivingEntity target : serverLevel.getEntitiesOfClass(LivingEntity.class, player.getBoundingBox().inflate(5.0))) {
                    if (target == player || !target.isAlive()) {
                        continue;
                    }
                    if (target instanceof Player && (inSpawn || TerritoryManager.inSpawn(serverLevel, target.blockPosition()))) {
                        continue;
                    }
                    double dx = origin.x - target.getX();
                    double dz = origin.z - target.getZ();
                    target.knockback(1.1f, dx, dz);
                    target.hurt(serverLevel.damageSources().magic(), 4.0f);
                }
                serverLevel.sendParticles(new DustParticleOptions(RUNE_RGB[2], 1.4f), origin.x, origin.y + 0.8, origin.z, 24, 1.8, 0.4, 1.8, 0.02);
                serverLevel.playSound(null, player.blockPosition(), SoundEvents.GENERIC_EXPLODE.value(), SoundSource.PLAYERS, 0.55f, 1.6f);
            }
            case 3 -> { // Breach Pulse
                if (TerritoryManager.inSpawn(serverLevel, player.blockPosition())) {
                    player.displayClientMessage(Component.literal("Breach Pulse blocked in spawn zone.").withStyle(ChatFormatting.YELLOW), true);
                    return;
                }
                int hit = 0;
                for (TerritoryCoreBlockEntity core : TerritoryManager.cores(serverLevel)) {
                    if (!core.isActive() || TerritoryManager.inSpawn(serverLevel, core.getBlockPos())) {
                        continue;
                    }
                    if (core.getBlockPos().distSqr(player.blockPosition()) <= 64.0) {
                        core.damage(serverLevel, 300, 3);
                        hit++;
                    }
                }
                serverLevel.sendParticles(new DustParticleOptions(RUNE_RGB[3], 1.5f), player.getX(), player.getY() + 1.0, player.getZ(), 22, 1.5, 0.5, 1.5, 0.03);
                serverLevel.playSound(null, player.blockPosition(), SoundEvents.AMETHYST_BLOCK_BREAK, SoundSource.PLAYERS, 1.0f, 0.6f);
                player.displayClientMessage(Component.literal(hit > 0 ? "Breach Pulse struck " + hit + " core(s)!" : "No enemy core within 8 blocks.").withStyle(RUNE_COLORS[3]), true);
            }
        }

        player.getCooldowns().addCooldown(this, RUNE_COOLDOWN[rune]);
        if (rune != 3) {
            player.displayClientMessage(Component.literal("Cast " + RUNE_NAMES[rune]).withStyle(RUNE_COLORS[rune]), true);
        }
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext ctx, List<Component> tooltip, TooltipFlag flag) {
        int rune = getActiveRune(stack);
        tooltip.add(Component.literal("Active Rune: ").withStyle(ChatFormatting.GRAY)
                .append(Component.literal(RUNE_NAMES[rune]).withStyle(RUNE_COLORS[rune])));
        tooltip.add(Component.literal("Hold Right-Click: Cast | Sneak + Right-Click: Cycle Rune").withStyle(ChatFormatting.DARK_GRAY));
    }
}

package com.watermelonia.warfront.compat;

import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.chat.Component;
import net.minecraft.ChatFormatting;
import net.minecraft.resources.ResourceLocation;
import snownee.jade.api.*;
import snownee.jade.api.config.IPluginConfig;
import com.watermelonia.warfront.TerritoryCoreBlock;
import com.watermelonia.warfront.TerritoryCoreBlockEntity;

@WailaPlugin
public class WarfrontJadePlugin implements IWailaPlugin {
    @Override
    public void register(IWailaCommonRegistration registration) {
        registration.registerBlockDataProvider(TerritoryCoreProvider.INSTANCE, TerritoryCoreBlockEntity.class);
    }

    @Override
    public void registerClient(IWailaClientRegistration registration) {
        registration.registerBlockComponent(TerritoryCoreProvider.INSTANCE, TerritoryCoreBlock.class);
        registration.registerBlockComponent(SpawnCitadelProvider.INSTANCE, com.watermelonia.warfront.SpawnCitadelCoreBlock.class);
    }

    public enum SpawnCitadelProvider implements IBlockComponentProvider {
        INSTANCE;

        @Override
        public ResourceLocation getUid() {
            return ResourceLocation.fromNamespaceAndPath("watermelonia_warfront", "citadel_spawn_core");
        }

        @Override
        public void appendTooltip(ITooltip tooltip, BlockAccessor accessor, IPluginConfig config) {
            tooltip.add(Component.literal("Mode: Spawn Citadel (Indestructible)").withStyle(ChatFormatting.GREEN));
            tooltip.add(Component.literal("128m Safe Zone · PvP & Explosions OFF").withStyle(ChatFormatting.AQUA));
            tooltip.add(Component.literal("Right-click for Territory & Ship guide").withStyle(ChatFormatting.GRAY));
        }
    }

    public enum TerritoryCoreProvider implements IBlockComponentProvider, IServerDataProvider<BlockAccessor> {
        INSTANCE;

        @Override
        public ResourceLocation getUid() {
            return ResourceLocation.fromNamespaceAndPath("watermelonia_warfront", "territory_core");
        }

        @Override
        public void appendServerData(CompoundTag data, BlockAccessor accessor) {
            if (accessor.getBlockEntity() instanceof TerritoryCoreBlockEntity core) {
                data.putBoolean("Active", core.isActive());
                data.putString("Owner", core.getOwnerName());
                data.putInt("Tier", core.getTier());
                data.putInt("Hp", core.getHealth());
                data.putInt("MaxHp", core.getMaxHealth());
                data.putInt("Radius", core.getRadius());
                data.putInt("Days", core.daysOfUpkeepLeft());
                data.putBoolean("Breached", core.isBreached());
                data.putBoolean("Decaying", core.isDecaying());
                data.putBoolean("Mobile", core.isMobile());
                data.putInt("Members", core.getTrusted().size() + 1);
            }
        }

        @Override
        public void appendTooltip(ITooltip tooltip, BlockAccessor accessor, IPluginConfig config) {
            CompoundTag d = accessor.getServerData();
            if (!d.contains("Active")) return;
            if (!d.getBoolean("Active")) {
                tooltip.add(Component.literal("Unclaimed Core").withStyle(ChatFormatting.GRAY));
                return;
            }

            String owner = d.getString("Owner");
            int tier = d.getInt("Tier");
            int hp = d.getInt("Hp");
            int maxHp = d.getInt("MaxHp");
            int radius = d.getInt("Radius");
            int days = d.getInt("Days");
            boolean breached = d.getBoolean("Breached");
            boolean decaying = d.getBoolean("Decaying");
            int members = d.getInt("Members");

            tooltip.add(Component.literal("Owner: " + owner).withStyle(ChatFormatting.WHITE));
            tooltip.add(Component.literal("Tier: " + tier).withStyle(ChatFormatting.WHITE));
            if (d.getBoolean("Mobile")) {
                tooltip.add(Component.literal("Mode: Flying Ship Core").withStyle(ChatFormatting.AQUA));
            }

            String hpText = hp + "/" + maxHp;
            ChatFormatting hpColor = ChatFormatting.GREEN;
            if (breached) {
                hpColor = ChatFormatting.RED;
            } else if (decaying) {
                hpColor = ChatFormatting.GOLD;
            }
            tooltip.add(Component.literal("HP: " + hpText).withStyle(hpColor));

            String status = "Secure";
            if (breached) {
                status = "BREACHED";
            } else if (decaying) {
                status = "DECAYING";
            }
            tooltip.add(Component.literal(status).withStyle(breached ? ChatFormatting.RED : decaying ? ChatFormatting.GOLD : ChatFormatting.GREEN));

            tooltip.add(Component.literal("Radius: " + radius).withStyle(ChatFormatting.WHITE));
            tooltip.add(Component.literal("Members: " + members).withStyle(ChatFormatting.WHITE));

            if (days <= 0) {
                tooltip.add(Component.literal("Upkeep days: " + days).withStyle(ChatFormatting.YELLOW));
            } else {
                tooltip.add(Component.literal("Upkeep days: " + days).withStyle(ChatFormatting.WHITE));
            }
        }
    }
}

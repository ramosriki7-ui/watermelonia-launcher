package com.watermelonia.quests;

import net.minecraft.ChatFormatting;
import net.minecraft.core.registries.BuiltInRegistries;
import net.minecraft.network.chat.Component;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.server.level.ServerPlayer;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.sounds.SoundSource;
import net.minecraft.world.InteractionHand;
import net.minecraft.world.InteractionResult;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.state.BlockState;
import net.neoforged.neoforge.event.entity.player.PlayerEvent;
import net.neoforged.neoforge.event.entity.player.PlayerInteractEvent;
import net.neoforged.neoforge.items.ItemHandlerHelper;
import net.neoforged.neoforge.network.PacketDistributor;
import net.neoforged.neoforge.network.event.RegisterPayloadHandlersEvent;
import net.neoforged.neoforge.network.handling.IPayloadContext;
import net.neoforged.neoforge.network.registration.PayloadRegistrar;

import java.util.Optional;
import java.util.stream.Collectors;

/**
 * NeoForge 1.21.1 CustomPacketPayload registration, honest server-side claim validation,
 * login sync / starter auto-gift, and Bounty Board right-click hook.
 * Zero net.minecraft.client.* imports so dedicated servers load cleanly.
 */
public final class QuestNetwork {
    private static final ResourceLocation BOUNTY_BOARD_ID =
            ResourceLocation.fromNamespaceAndPath("watermelonia_arsenal", "bounty_board");

    private QuestNetwork() {
    }

    public static void registerPayloads(RegisterPayloadHandlersEvent event) {
        PayloadRegistrar registrar = event.registrar("1");
        registrar.playToServer(ClaimQuestPayload.TYPE, ClaimQuestPayload.STREAM_CODEC, QuestNetwork::handleClaimOnServer);
        registrar.playToClient(SyncQuestStatePayload.TYPE, SyncQuestStatePayload.STREAM_CODEC, QuestNetwork::handleSyncOnClient);
        registrar.playToClient(OpenQuestCodexPayload.TYPE, OpenQuestCodexPayload.STREAM_CODEC, QuestNetwork::handleOpenOnClient);
    }

    private static void handleClaimOnServer(ClaimQuestPayload payload, IPayloadContext context) {
        context.enqueueWork(() -> {
            if (!(context.player() instanceof ServerPlayer serverPlayer)) {
                return;
            }
            int chapterId = payload.chapterId();
            if (chapterId == 0) {
                syncToPlayer(serverPlayer);
                return;
            }

            Optional<QuestChapters.ChapterDef> chOpt = QuestChapters.byId(chapterId);
            if (chOpt.isEmpty()) {
                return;
            }
            QuestChapters.ChapterDef chapter = chOpt.get();

            if (QuestChapters.isClaimed(serverPlayer, chapter.id())) {
                syncToPlayer(serverPlayer);
                return;
            }

            int rangeScore = QuestChapters.readServerRangeScore(serverPlayer);
            int airships = QuestChapters.readAirshipsCommissioned(serverPlayer);

            if (!QuestChapters.areAllRequirementsMet(serverPlayer, chapter, rangeScore, airships)) {
                serverPlayer.displayClientMessage(
                        Component.literal("[Quest Codex] Requirements not yet met for " + chapter.fullTitle() + ".")
                                .withStyle(ChatFormatting.RED),
                        true
                );
                syncToPlayer(serverPlayer);
                return;
            }

            QuestChapters.markClaimed(serverPlayer, chapter.id());
            QuestChapters.grantRewards(serverPlayer, chapter);

            serverPlayer.playNotifySound(
                    SoundEvents.UI_TOAST_CHALLENGE_COMPLETE,
                    SoundSource.PLAYERS,
                    0.95F,
                    1.0F
            );

            String rewardSummary = chapter.rewards().stream()
                    .map(QuestChapters.RewardEntry::label)
                    .collect(Collectors.joining(", "));

            serverPlayer.sendSystemMessage(
                    Component.literal("[Watermelonia Codex] ")
                            .withStyle(ChatFormatting.GOLD)
                            .append(Component.literal("COMPLETED " + chapter.fullTitle() + "! ")
                                    .withStyle(ChatFormatting.GREEN))
                            .append(Component.literal("Rewards: " + rewardSummary)
                                    .withStyle(ChatFormatting.AQUA))
            );

            syncToPlayer(serverPlayer);
        });
    }

    private static void handleSyncOnClient(SyncQuestStatePayload payload, IPayloadContext context) {
        context.enqueueWork(() -> ClientQuestState.updateState(
                payload.bitmask(),
                payload.rangeScore(),
                payload.airshipsCommissioned()
        ));
    }

    private static void handleOpenOnClient(OpenQuestCodexPayload payload, IPayloadContext context) {
        context.enqueueWork(() -> {
            ClientQuestState.updateState(
                    payload.bitmask(),
                    payload.rangeScore(),
                    payload.airshipsCommissioned()
            );
            ClientQuestState.requestOpenScreen();
        });
    }

    public static void syncToPlayer(ServerPlayer player) {
        int mask = QuestChapters.computeClaimedBitmask(player);
        int rangeScore = QuestChapters.readServerRangeScore(player);
        int airships = QuestChapters.readAirshipsCommissioned(player);
        PacketDistributor.sendToPlayer(player, new SyncQuestStatePayload(mask, rangeScore, airships));
    }

    public static void onPlayerLoggedIn(PlayerEvent.PlayerLoggedInEvent event) {
        if (!(event.getEntity() instanceof ServerPlayer serverPlayer)) {
            return;
        }
        if (!QuestChapters.isCodexGifted(serverPlayer)) {
            QuestChapters.markCodexGifted(serverPlayer);
            if (QuestChapters.countInInventory(serverPlayer, WatermeloniaQuests.QUEST_CODEX.get()) == 0) {
                ItemHandlerHelper.giveItemToPlayer(serverPlayer, new ItemStack(WatermeloniaQuests.QUEST_CODEX.get()));
            }
        } else {
            // Ensure both NeoForgeData and KubeJSPersistentData stay mirrored
            QuestChapters.markCodexGifted(serverPlayer);
        }
        syncToPlayer(serverPlayer);
    }

    public static void onRightClickBlock(PlayerInteractEvent.RightClickBlock event) {
        if (event.getHand() != InteractionHand.MAIN_HAND) {
            return;
        }
        Player player = event.getEntity();
        if (player.isShiftKeyDown()) {
            return;
        }
        Level level = event.getLevel();
        BlockState state = level.getBlockState(event.getPos());
        ResourceLocation blockId = BuiltInRegistries.BLOCK.getKey(state.getBlock());
        if (!BOUNTY_BOARD_ID.equals(blockId)) {
            return;
        }

        event.setCanceled(true);
        event.setCancellationResult(InteractionResult.sidedSuccess(level.isClientSide()));

        if (!level.isClientSide() && player instanceof ServerPlayer serverPlayer) {
            int mask = QuestChapters.computeClaimedBitmask(serverPlayer);
            int rangeScore = QuestChapters.readServerRangeScore(serverPlayer);
            int airships = QuestChapters.readAirshipsCommissioned(serverPlayer);
            PacketDistributor.sendToPlayer(serverPlayer, new OpenQuestCodexPayload(mask, rangeScore, airships));
        }
    }
}

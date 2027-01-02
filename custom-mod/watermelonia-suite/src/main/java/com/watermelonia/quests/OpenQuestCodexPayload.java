package com.watermelonia.quests;

import io.netty.buffer.ByteBuf;
import net.minecraft.network.codec.ByteBufCodecs;
import net.minecraft.network.codec.StreamCodec;
import net.minecraft.network.protocol.common.custom.CustomPacketPayload;
import net.minecraft.resources.ResourceLocation;

/**
 * Server -> Client payload instructing the client to open QuestCodexScreen (e.g. from Bounty Board).
 */
public record OpenQuestCodexPayload(int bitmask, int rangeScore, int airshipsCommissioned)
        implements CustomPacketPayload {
    public static final Type<OpenQuestCodexPayload> TYPE =
            new Type<>(ResourceLocation.fromNamespaceAndPath(WatermeloniaQuests.MOD_ID, "open_quest_codex"));

    public static final StreamCodec<ByteBuf, OpenQuestCodexPayload> STREAM_CODEC = StreamCodec.composite(
            ByteBufCodecs.VAR_INT,
            OpenQuestCodexPayload::bitmask,
            ByteBufCodecs.VAR_INT,
            OpenQuestCodexPayload::rangeScore,
            ByteBufCodecs.VAR_INT,
            OpenQuestCodexPayload::airshipsCommissioned,
            OpenQuestCodexPayload::new
    );

    @Override
    public Type<? extends CustomPacketPayload> type() {
        return TYPE;
    }
}

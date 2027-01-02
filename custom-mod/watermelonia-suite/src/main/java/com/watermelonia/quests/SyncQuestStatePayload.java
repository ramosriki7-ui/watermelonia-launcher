package com.watermelonia.quests;

import io.netty.buffer.ByteBuf;
import net.minecraft.network.codec.ByteBufCodecs;
import net.minecraft.network.codec.StreamCodec;
import net.minecraft.network.protocol.common.custom.CustomPacketPayload;
import net.minecraft.resources.ResourceLocation;

/**
 * Server -> Client payload syncing completed chapter bitmask and server-side quest metrics.
 */
public record SyncQuestStatePayload(int bitmask, int rangeScore, int airshipsCommissioned)
        implements CustomPacketPayload {
    public static final Type<SyncQuestStatePayload> TYPE =
            new Type<>(ResourceLocation.fromNamespaceAndPath(WatermeloniaQuests.MOD_ID, "sync_quest_state"));

    public static final StreamCodec<ByteBuf, SyncQuestStatePayload> STREAM_CODEC = StreamCodec.composite(
            ByteBufCodecs.VAR_INT,
            SyncQuestStatePayload::bitmask,
            ByteBufCodecs.VAR_INT,
            SyncQuestStatePayload::rangeScore,
            ByteBufCodecs.VAR_INT,
            SyncQuestStatePayload::airshipsCommissioned,
            SyncQuestStatePayload::new
    );

    @Override
    public Type<? extends CustomPacketPayload> type() {
        return TYPE;
    }
}

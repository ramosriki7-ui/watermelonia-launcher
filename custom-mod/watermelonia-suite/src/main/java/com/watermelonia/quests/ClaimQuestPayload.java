package com.watermelonia.quests;

import io.netty.buffer.ByteBuf;
import net.minecraft.network.codec.ByteBufCodecs;
import net.minecraft.network.codec.StreamCodec;
import net.minecraft.network.protocol.common.custom.CustomPacketPayload;
import net.minecraft.resources.ResourceLocation;

/**
 * Client -> Server payload to claim a completed chapter's rewards (chapterId 1..8),
 * or request an immediate quest state sync when chapterId == 0.
 */
public record ClaimQuestPayload(int chapterId) implements CustomPacketPayload {
    public static final Type<ClaimQuestPayload> TYPE =
            new Type<>(ResourceLocation.fromNamespaceAndPath(WatermeloniaQuests.MOD_ID, "claim_quest"));

    public static final StreamCodec<ByteBuf, ClaimQuestPayload> STREAM_CODEC = StreamCodec.composite(
            ByteBufCodecs.VAR_INT,
            ClaimQuestPayload::chapterId,
            ClaimQuestPayload::new
    );

    @Override
    public Type<? extends CustomPacketPayload> type() {
        return TYPE;
    }
}

package com.watermelonia.industry.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.industry.SovereignJuiceReactorBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style animated 3D renderer for {@link SovereignJuiceReactorBlockEntity}.
 * Renders a spinning emissive diamond/emerald plasma core surrounded by
 * two counter-rotating gold containment rings above the reactor casing.
 */
public class SovereignJuiceReactorRenderer implements BlockEntityRenderer<SovereignJuiceReactorBlockEntity> {
    private static final ResourceLocation DIAMOND_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation GOLD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");

    public SovereignJuiceReactorRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(SovereignJuiceReactorBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.5f + be.getBlockPos().getZ() * 0.9f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;
        float bob = (float) Math.sin(time * 0.1f) * 0.045f;
        float pulse = 1.0f + (float) Math.sin(time * 0.18f) * 0.08f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.42 + bob, 0.5);

        // Inner spinning emissive diamond plasma core
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 4.5f));
        poseStack.mulPose(Axis.XP.rotationDegrees(time * 2.8f));
        poseStack.scale(pulse, pulse, pulse);
        VertexConsumer diamond = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(DIAMOND_TEX));
        IndustryRenderUtils.drawBox(poseStack, diamond, -0.10f, -0.10f, -0.10f, 0.10f, 0.10f, 0.10f,
                0.35f, 1.0f, 0.92f, 0.95f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Outer counter-tilted emerald plasma shell
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 3.0f + 45.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        VertexConsumer emerald = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        IndustryRenderUtils.drawBox(poseStack, emerald, -0.135f, -0.135f, -0.135f, 0.135f, 0.135f, 0.135f,
                0.20f, 1.0f, 0.55f, 0.55f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        VertexConsumer gold = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(GOLD_TEX));

        // First gold containment ring
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 2.6f));
        poseStack.mulPose(Axis.XP.rotationDegrees(32.0f + (float) Math.sin(time * 0.05f) * 14.0f));
        IndustryRenderUtils.drawRing(poseStack, gold, 0.30f, 0.045f, 0.025f,
                1.0f, 0.84f, 0.25f, 0.96f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Second counter-rotating gold containment ring
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 3.4f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(58.0f));
        poseStack.mulPose(Axis.XP.rotationDegrees(-24.0f));
        IndustryRenderUtils.drawRing(poseStack, gold, 0.38f, 0.04f, 0.022f,
                1.0f, 0.72f, 0.16f, 0.92f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();
    }
}

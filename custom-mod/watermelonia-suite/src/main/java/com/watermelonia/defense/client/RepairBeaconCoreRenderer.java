package com.watermelonia.defense.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.defense.RepairBeaconCoreBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style animated 3D core renderer for {@link RepairBeaconCoreBlockEntity}.
 * Renders a bobbing, spinning diamond repair crystal surrounded by two
 * counter-rotating gold gimbal rings above the block's recessed pedestal.
 */
public class RepairBeaconCoreRenderer implements BlockEntityRenderer<RepairBeaconCoreBlockEntity> {
    private static final ResourceLocation CORE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");
    private static final ResourceLocation RING_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");

    public RepairBeaconCoreRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public int getViewDistance() {
        return 48;
    }

    @Override
    public void render(RepairBeaconCoreBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        float bob = (float) Math.sin(time * 0.09f) * 0.08f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.18 + bob, 0.5);

        // Inner spinning diamond core
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 2.8f));
        poseStack.mulPose(Axis.XP.rotationDegrees(45.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        VertexConsumer core = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(CORE_TEX));
        SentryFrameRenderer.drawBox(poseStack, core, -0.14f, -0.14f, -0.14f, 0.14f, 0.14f, 0.14f,
                0.35f, 1.0f, 0.85f, 0.92f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        VertexConsumer ring = bufferSource.getBuffer(RenderType.entityCutoutNoCull(RING_TEX));
        // Outer counter-rotating brass/gold halo ring
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 1.9f));
        poseStack.mulPose(Axis.XP.rotationDegrees(22.5f));
        drawRing(poseStack, ring, 0.34f, 0.032f, packedLight);
        poseStack.popPose();

        // Inner tilted gyroscope ring
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 3.4f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(-35.0f));
        drawRing(poseStack, ring, 0.25f, 0.025f, packedLight);
        poseStack.popPose();

        poseStack.popPose();
    }

    private static void drawRing(PoseStack ps, VertexConsumer vc, float radius, float thickness, int light) {
        SentryFrameRenderer.drawBox(ps, vc, -radius, -thickness, -radius, radius, thickness, -radius + thickness * 2, 1f, 0.9f, 0.5f, 1f, light);
        SentryFrameRenderer.drawBox(ps, vc, -radius, -thickness, radius - thickness * 2, radius, thickness, radius, 1f, 0.9f, 0.5f, 1f, light);
        SentryFrameRenderer.drawBox(ps, vc, -radius, -thickness, -radius, -radius + thickness * 2, thickness, radius, 1f, 0.9f, 0.5f, 1f, light);
        SentryFrameRenderer.drawBox(ps, vc, radius - thickness * 2, -thickness, -radius, radius, thickness, radius, 1f, 0.9f, 0.5f, 1f, light);
    }
}

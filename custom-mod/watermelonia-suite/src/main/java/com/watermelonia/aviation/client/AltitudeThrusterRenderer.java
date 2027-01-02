package com.watermelonia.aviation.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.aviation.AltitudeThrusterBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style animated 3D renderer for {@link AltitudeThrusterBlockEntity}.
 * Renders spinning metallic fan blades and a pulsing cyan exhaust ring
 * mounted directly underneath the thruster block.
 */
public class AltitudeThrusterRenderer implements BlockEntityRenderer<AltitudeThrusterBlockEntity> {
    private static final ResourceLocation BLADE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");
    private static final ResourceLocation EXHAUST_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");

    public AltitudeThrusterRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(AltitudeThrusterBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        float pulse = 0.55f + 0.45f * (float) Math.sin(time * 0.25f);
        float drop = (float) Math.sin(time * 0.18f) * 0.025f;

        poseStack.pushPose();
        // Mount hub and fan blades just beneath the thruster bottom face
        poseStack.translate(0.5, -0.06, 0.5);

        VertexConsumer blade = bufferSource.getBuffer(RenderType.entityCutoutNoCull(BLADE_TEX));
        // Central rotor hub
        SkyDockBeaconRenderer.drawBox(poseStack, blade, -0.10f, -0.05f, -0.10f, 0.10f, 0.05f, 0.10f,
                0.78f, 0.82f, 0.86f, 1.0f, packedLight);

        // Four spinning fan blades
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 14.0f));
        for (int i = 0; i < 4; i++) {
            poseStack.pushPose();
            poseStack.mulPose(Axis.YP.rotationDegrees(i * 90.0f));
            poseStack.mulPose(Axis.XP.rotationDegrees(16.0f));
            SkyDockBeaconRenderer.drawBox(poseStack, blade, -0.055f, -0.015f, 0.09f, 0.055f, 0.015f, 0.40f,
                    0.85f, 0.90f, 0.95f, 1.0f, packedLight);
            poseStack.popPose();
        }
        poseStack.popPose();

        // Pulsing cyan exhaust ring underneath the blades
        VertexConsumer exhaust = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EXHAUST_TEX));
        poseStack.pushPose();
        poseStack.translate(0.0, -0.11 + drop, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 6.0f));
        float ringRadius = 0.28f + pulse * 0.05f;
        SkyDockBeaconRenderer.drawRing(poseStack, exhaust, ringRadius, 0.024f,
                0.22f, 0.88f, 1.0f, 0.48f + pulse * 0.42f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();
    }
}

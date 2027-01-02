package com.watermelonia.industry.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.industry.CryoJuiceRadiatorBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style animated 3D renderer for {@link CryoJuiceRadiatorBlockEntity}.
 * Renders spinning cooling fan blades around a central frost hub and an
 * oscillating, pulsing cyan cryo ring floating above the radiator block.
 */
public class CryoJuiceRadiatorRenderer implements BlockEntityRenderer<CryoJuiceRadiatorBlockEntity> {
    private static final ResourceLocation IRON_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");
    private static final ResourceLocation PACKED_ICE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/packed_ice.png");

    public CryoJuiceRadiatorRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(CryoJuiceRadiatorBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.8f + be.getBlockPos().getZ() * 0.6f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;

        // Spinning 4-blade cooling fan seated just above the top casing
        poseStack.pushPose();
        poseStack.translate(0.5, 1.07, 0.5);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 9.0f));

        VertexConsumer iron = bufferSource.getBuffer(RenderType.entitySolid(IRON_TEX));
        // Central shaft hub
        IndustryRenderUtils.drawBox(poseStack, iron, -0.07f, -0.05f, -0.07f, 0.07f, 0.07f, 0.07f,
                0.72f, 0.82f, 0.90f, 1.0f, packedLight);

        // Four angled cooling fan blades
        for (int i = 0; i < 4; i++) {
            poseStack.pushPose();
            poseStack.mulPose(Axis.YP.rotationDegrees(i * 90.0f));
            poseStack.translate(0.22, 0.0, 0.0);
            poseStack.mulPose(Axis.XP.rotationDegrees(22.0f));
            IndustryRenderUtils.drawBox(poseStack, iron, -0.15f, -0.015f, -0.065f, 0.15f, 0.015f, 0.065f,
                    0.55f, 0.85f, 0.98f, 1.0f, packedLight);
            poseStack.popPose();
        }
        poseStack.popPose();

        // Oscillating, pulsing cyan cryo ring floating above the fan
        float oscY = (float) Math.sin(time * 0.12f) * 0.11f;
        float pulseScale = 0.92f + (float) Math.sin(time * 0.16f) * 0.12f;
        poseStack.pushPose();
        poseStack.translate(0.5, 1.34 + oscY, 0.5);
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 2.2f));
        poseStack.scale(pulseScale, 1.0f, pulseScale);

        VertexConsumer cryo = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(PACKED_ICE_TEX));
        IndustryRenderUtils.drawRing(poseStack, cryo, 0.36f, 0.05f, 0.028f,
                0.22f, 0.90f, 1.0f, 0.88f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();
    }
}

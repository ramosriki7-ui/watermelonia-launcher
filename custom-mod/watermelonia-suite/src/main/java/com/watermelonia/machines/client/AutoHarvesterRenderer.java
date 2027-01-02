package com.watermelonia.machines.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.machines.AutoHarvesterBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style kinetic 3D renderer for {@link AutoHarvesterBlockEntity}.
 * Renders a hovering, high-speed spinning 4-blade circular harvester head
 * cleanly above the harvester housing.
 */
public class AutoHarvesterRenderer implements BlockEntityRenderer<AutoHarvesterBlockEntity> {
    private static final ResourceLocation BLADE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");
    private static final ResourceLocation HUB_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/copper_block.png");
    private static final ResourceLocation STATUS_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");

    public AutoHarvesterRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(AutoHarvesterBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.75f + be.getBlockPos().getZ() * 0.55f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;
        float hover = (float) Math.sin(time * 0.10f) * 0.035f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.16 + hover, 0.5);

        // Spinning 4-blade circular harvester head
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 8.5f));

        VertexConsumer hub = bufferSource.getBuffer(RenderType.entityCutoutNoCull(HUB_TEX));
        MachineRenderUtil.drawBox(poseStack, hub, -0.14f, -0.055f, -0.14f, 0.14f, 0.055f, 0.14f,
                0.95f, 0.68f, 0.48f, 1.0f, packedLight);

        // Four angled scythe-like harvester blades
        VertexConsumer blade = bufferSource.getBuffer(RenderType.entityCutoutNoCull(BLADE_TEX));
        for (int i = 0; i < 4; i++) {
            poseStack.pushPose();
            poseStack.mulPose(Axis.YP.rotationDegrees(i * 90.0f));
            // Inner blade arm
            MachineRenderUtil.drawBox(poseStack, blade, -0.03f, -0.02f, 0.12f, 0.09f, 0.02f, 0.42f,
                    0.92f, 0.95f, 0.98f, 1.0f, packedLight);
            // Swept cutting tip
            poseStack.pushPose();
            poseStack.translate(0.06f, 0.0f, 0.39f);
            poseStack.mulPose(Axis.YP.rotationDegrees(-28.0f));
            MachineRenderUtil.drawBox(poseStack, blade, -0.03f, -0.018f, -0.02f, 0.16f, 0.018f, 0.045f,
                    0.82f, 0.88f, 0.92f, 1.0f, packedLight);
            poseStack.popPose();
            poseStack.popPose();
        }
        poseStack.popPose();

        // Glowing emerald status beacon on top of the spinner hub
        VertexConsumer status = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(STATUS_TEX));
        float pulse = 0.7f + 0.3f * (float) Math.sin(time * 0.22f);
        MachineRenderUtil.drawBox(poseStack, status, -0.065f, 0.055f, -0.065f, 0.065f, 0.11f, 0.065f,
                0.28f, 1.0f, 0.56f, 0.92f * pulse, LightTexture.FULL_BRIGHT);

        poseStack.popPose();
    }
}

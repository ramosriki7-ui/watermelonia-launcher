package com.watermelonia.machines.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.machines.MelonJuicerBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style kinetic 3D renderer for {@link MelonJuicerBlockEntity}.
 * Renders a spinning brass press drum mounted atop the juicer casing and a
 * reciprocating iron-and-brass plunger piston driving downward through the drum.
 */
public class MelonJuicerRenderer implements BlockEntityRenderer<MelonJuicerBlockEntity> {
    private static final ResourceLocation BRASS_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");
    private static final ResourceLocation SHAFT_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");
    private static final ResourceLocation JUICE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/red_stained_glass.png");

    public MelonJuicerRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(MelonJuicerBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.6f + be.getBlockPos().getZ() * 0.9f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;

        // Smooth reciprocating press cycle
        float plungerOffset = (float) Math.sin(time * 0.14f) * 0.13f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.0, 0.5);

        // Spinning brass press drum assembly
        poseStack.pushPose();
        poseStack.translate(0.0, 0.22, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 4.2f));
        VertexConsumer brass = bufferSource.getBuffer(RenderType.entityCutoutNoCull(BRASS_TEX));
        // Outer octo-ring built from two crossed brass collars
        MachineRenderUtil.drawBox(poseStack, brass, -0.26f, -0.07f, -0.26f, 0.26f, 0.07f, 0.26f,
                0.96f, 0.84f, 0.45f, 1.0f, packedLight);
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(45.0f));
        MachineRenderUtil.drawBox(poseStack, brass, -0.25f, -0.06f, -0.25f, 0.25f, 0.06f, 0.25f,
                0.90f, 0.76f, 0.36f, 1.0f, packedLight);
        poseStack.popPose();
        // Side drive lugs
        MachineRenderUtil.drawBox(poseStack, brass, -0.32f, -0.03f, -0.05f, 0.32f, 0.03f, 0.05f,
                0.85f, 0.70f, 0.30f, 1.0f, packedLight);
        MachineRenderUtil.drawBox(poseStack, brass, -0.05f, -0.03f, -0.32f, 0.05f, 0.03f, 0.32f,
                0.85f, 0.70f, 0.30f, 1.0f, packedLight);
        poseStack.popPose();

        // Static glowing melon-juice sight band peeking under the drum
        VertexConsumer juice = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(JUICE_TEX));
        float glow = 0.72f + 0.28f * (float) Math.sin(time * 0.14f + Math.PI * 0.5);
        MachineRenderUtil.drawBox(poseStack, juice, -0.18f, 0.02f, -0.18f, 0.18f, 0.15f, 0.18f,
                1.0f, 0.32f, 0.42f, 0.78f * glow, LightTexture.FULL_BRIGHT);

        // Reciprocating iron shaft + brass press head
        poseStack.pushPose();
        poseStack.translate(0.0, 0.36 + plungerOffset, 0.0);
        VertexConsumer shaft = bufferSource.getBuffer(RenderType.entityCutoutNoCull(SHAFT_TEX));
        MachineRenderUtil.drawBox(poseStack, shaft, -0.06f, -0.18f, -0.06f, 0.06f, 0.24f, 0.06f,
                0.90f, 0.92f, 0.94f, 1.0f, packedLight);
        // Brass cap plate atop the plunger shaft
        MachineRenderUtil.drawBox(poseStack, brass, -0.16f, 0.20f, -0.16f, 0.16f, 0.27f, 0.16f,
                0.98f, 0.86f, 0.46f, 1.0f, packedLight);
        // Lower stamping foot
        MachineRenderUtil.drawBox(poseStack, shaft, -0.14f, -0.22f, -0.14f, 0.14f, -0.15f, 0.14f,
                0.78f, 0.80f, 0.84f, 1.0f, packedLight);
        poseStack.popPose();

        poseStack.popPose();
    }
}

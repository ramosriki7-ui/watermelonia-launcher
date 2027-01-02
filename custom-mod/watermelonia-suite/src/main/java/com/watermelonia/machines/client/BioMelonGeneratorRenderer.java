package com.watermelonia.machines.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.machines.BioMelonGeneratorBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style kinetic 3D renderer for {@link BioMelonGeneratorBlockEntity}.
 * Renders a spinning emerald-gold flywheel rotor above the generator housing
 * with a pulsing emissive bio-energy core suspended at its center.
 */
public class BioMelonGeneratorRenderer implements BlockEntityRenderer<BioMelonGeneratorBlockEntity> {
    private static final ResourceLocation GOLD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation IRON_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");

    public BioMelonGeneratorRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(BioMelonGeneratorBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.5f + be.getBlockPos().getZ() * 0.8f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;
        float pulse = 0.82f + 0.18f * (float) Math.sin(time * 0.16f);

        poseStack.pushPose();
        poseStack.translate(0.5, 1.0, 0.5);

        // Central mounting axle stub
        VertexConsumer iron = bufferSource.getBuffer(RenderType.entityCutoutNoCull(IRON_TEX));
        MachineRenderUtil.drawBox(poseStack, iron, -0.07f, 0.0f, -0.07f, 0.07f, 0.14f, 0.07f,
                0.85f, 0.88f, 0.90f, 1.0f, packedLight);

        // Spinning emerald-gold flywheel rotor
        poseStack.pushPose();
        poseStack.translate(0.0, 0.34, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 5.0f));
        poseStack.mulPose(Axis.XP.rotationDegrees(12.0f * (float) Math.sin(time * 0.03f)));

        VertexConsumer gold = bufferSource.getBuffer(RenderType.entityCutoutNoCull(GOLD_TEX));
        // Four spoke arms + weighted rim blocks
        for (int i = 0; i < 4; i++) {
            poseStack.pushPose();
            poseStack.mulPose(Axis.YP.rotationDegrees(i * 90.0f));
            // Gold spoke arm
            MachineRenderUtil.drawBox(poseStack, gold, -0.035f, -0.03f, 0.08f, 0.035f, 0.03f, 0.34f,
                    1.0f, 0.86f, 0.38f, 1.0f, packedLight);
            // Rim counterweight segment
            MachineRenderUtil.drawBox(poseStack, gold, -0.10f, -0.06f, 0.28f, 0.10f, 0.06f, 0.38f,
                    0.96f, 0.78f, 0.28f, 1.0f, packedLight);
            // Emerald coil fin on each rim segment
            VertexConsumer emeraldSolid = bufferSource.getBuffer(RenderType.entityCutoutNoCull(EMERALD_TEX));
            MachineRenderUtil.drawBox(poseStack, emeraldSolid, -0.06f, -0.08f, 0.30f, 0.06f, 0.08f, 0.36f,
                    0.35f, 1.0f, 0.58f, 1.0f, packedLight);
            poseStack.popPose();
        }
        poseStack.popPose();

        // Pulsing emissive bio-energy core suspended in the rotor hub
        poseStack.pushPose();
        poseStack.translate(0.0, 0.34, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 3.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        poseStack.scale(pulse, pulse, pulse);
        VertexConsumer core = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        MachineRenderUtil.drawBox(poseStack, core, -0.11f, -0.11f, -0.11f, 0.11f, 0.11f, 0.11f,
                0.35f, 1.0f, 0.62f, 0.94f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();
    }
}

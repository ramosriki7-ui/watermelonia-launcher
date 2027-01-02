package com.watermelonia.industry.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.industry.SovereignNanitePrinterBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;

/**
 * Create-style animated 3D renderer for {@link SovereignNanitePrinterBlockEntity}.
 * Renders a sweeping dual-axis print gantry head and a rotating emissive golden
 * nanite hologram lattice rising above the printer bed.
 */
public class SovereignNanitePrinterRenderer implements BlockEntityRenderer<SovereignNanitePrinterBlockEntity> {
    private static final ResourceLocation GOLD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation IRON_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");

    public SovereignNanitePrinterRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(SovereignNanitePrinterBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.6f + be.getBlockPos().getZ() * 1.3f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;

        // Holographic nanite lattice rotating and pulsing on the print bed
        float holoPulse = 0.85f + (float) Math.sin(time * 0.14f) * 0.15f;
        poseStack.pushPose();
        poseStack.translate(0.5, 1.24, 0.5);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 2.5f));
        poseStack.scale(holoPulse, holoPulse, holoPulse);
        VertexConsumer goldHolo = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(GOLD_TEX));
        IndustryRenderUtils.drawBox(poseStack, goldHolo, -0.12f, -0.12f, -0.12f, 0.12f, 0.12f, 0.12f,
                1.0f, 0.85f, 0.22f, 0.72f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Sweeping X gantry bar with Z-axis print head and emissive laser tip
        float gx = (float) Math.sin(time * 0.08f) * 0.26f;
        float gz = (float) Math.cos(time * 0.13f) * 0.24f;

        VertexConsumer iron = bufferSource.getBuffer(RenderType.entitySolid(IRON_TEX));
        poseStack.pushPose();
        poseStack.translate(0.5 + gx, 1.56, 0.5);
        // Crossbar
        IndustryRenderUtils.drawBox(poseStack, iron, -0.03f, -0.03f, -0.36f, 0.03f, 0.03f, 0.36f,
                0.78f, 0.80f, 0.84f, 1.0f, packedLight);
        // Moving print head carriage
        poseStack.translate(0.0, -0.06, gz);
        IndustryRenderUtils.drawBox(poseStack, iron, -0.055f, -0.055f, -0.055f, 0.055f, 0.055f, 0.055f,
                0.35f, 0.38f, 0.42f, 1.0f, packedLight);
        // Emissive emerald laser nozzle beam down toward the lattice
        VertexConsumer laser = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        IndustryRenderUtils.drawBox(poseStack, laser, -0.014f, -0.24f, -0.014f, 0.014f, -0.04f, 0.014f,
                0.28f, 1.0f, 0.58f, 0.85f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();
    }
}

package com.watermelonia.frontier.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.frontier.SovereignMelonGeodeBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.client.renderer.texture.OverlayTexture;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;
import org.joml.Matrix4f;

/**
 * Create-style animated 3D crystal renderer for {@link SovereignMelonGeodeBlockEntity}.
 * Renders a bobbing, slowly rotating emerald-pink emissive melon crystal spire
 * flanked by 2 orbiting crystal shards above the cracked deepslate geode shell.
 */
public class FrontierGeodeRenderer implements BlockEntityRenderer<SovereignMelonGeodeBlockEntity> {
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation AMETHYST_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/amethyst_block.png");

    public FrontierGeodeRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(SovereignMelonGeodeBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = (be.getBlockPos().getX() * 0.7f + be.getBlockPos().getZ() * 1.1f);
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;
        float bob = (float) Math.sin(time * 0.08f) * 0.07f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.24 + bob, 0.5);

        // Central bobbing, slowly rotating emerald-pink emissive melon crystal spire
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 1.6f));

        VertexConsumer emerald = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        // Elongated central spire
        drawBox(poseStack, emerald, -0.09f, -0.22f, -0.09f, 0.09f, 0.24f, 0.09f,
                0.30f, 1.0f, 0.62f, 0.94f, LightTexture.FULL_BRIGHT);
        // Inner pink-magenta melon facet tilted 45 degrees
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(45.0f));
        VertexConsumer pink = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(AMETHYST_TEX));
        drawBox(poseStack, pink, -0.11f, -0.11f, -0.11f, 0.11f, 0.11f, 0.11f,
                1.0f, 0.42f, 0.68f, 0.90f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Pointed apex crown
        poseStack.pushPose();
        poseStack.translate(0.0, 0.25, 0.0);
        poseStack.mulPose(Axis.XP.rotationDegrees(45.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        drawBox(poseStack, emerald, -0.065f, -0.065f, -0.065f, 0.065f, 0.065f, 0.065f,
                0.45f, 1.0f, 0.72f, 0.95f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();

        // Two orbiting crystal shards
        VertexConsumer shard = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(AMETHYST_TEX));
        for (int i = 0; i < 2; i++) {
            float angle = time * 0.055f + (i * (float) Math.PI);
            float radius = 0.34f;
            float sx = (float) Math.cos(angle) * radius;
            float sz = (float) Math.sin(angle) * radius;
            float sy = (float) Math.sin(time * 0.12f + i * 2.1f) * 0.08f;

            poseStack.pushPose();
            poseStack.translate(sx, sy, sz);
            poseStack.mulPose(Axis.YP.rotationDegrees(-time * 3.2f + i * 180.0f));
            poseStack.mulPose(Axis.ZP.rotationDegrees(i == 0 ? 22.5f : -22.5f));
            if (i == 0) {
                drawBox(poseStack, shard, -0.045f, -0.09f, -0.045f, 0.045f, 0.09f, 0.045f,
                        1.0f, 0.45f, 0.72f, 0.92f, LightTexture.FULL_BRIGHT);
            } else {
                drawBox(poseStack, emerald, -0.045f, -0.09f, -0.045f, 0.045f, 0.09f, 0.045f,
                        0.32f, 1.0f, 0.65f, 0.92f, LightTexture.FULL_BRIGHT);
            }
            poseStack.popPose();
        }

        poseStack.popPose();
    }

    static void drawBox(PoseStack poseStack, VertexConsumer vc,
                        float x0, float y0, float z0, float x1, float y1, float z1,
                        float r, float g, float b, float a, int light) {
        Matrix4f m = poseStack.last().pose();
        int ov = OverlayTexture.NO_OVERLAY;
        // +Y
        quad(vc, m, x0, y1, z1, x1, y1, z1, x1, y1, z0, x0, y1, z0, 0, 1, 0, r, g, b, a, light, ov);
        // -Y
        quad(vc, m, x0, y0, z0, x1, y0, z0, x1, y0, z1, x0, y0, z1, 0, -1, 0, r * 0.75f, g * 0.75f, b * 0.75f, a, light, ov);
        // +Z
        quad(vc, m, x0, y0, z1, x1, y0, z1, x1, y1, z1, x0, y1, z1, 0, 0, 1, r * 0.9f, g * 0.9f, b * 0.9f, a, light, ov);
        // -Z
        quad(vc, m, x1, y0, z0, x0, y0, z0, x0, y1, z0, x1, y1, z0, 0, 0, -1, r * 0.85f, g * 0.85f, b * 0.85f, a, light, ov);
        // +X
        quad(vc, m, x1, y0, z1, x1, y0, z0, x1, y1, z0, x1, y1, z1, 1, 0, 0, r * 0.88f, g * 0.88f, b * 0.88f, a, light, ov);
        // -X
        quad(vc, m, x0, y0, z0, x0, y0, z1, x0, y1, z1, x0, y1, z0, -1, 0, 0, r * 0.82f, g * 0.82f, b * 0.82f, a, light, ov);
    }

    private static void quad(VertexConsumer vc, Matrix4f m,
                             float x0, float y0, float z0, float x1, float y1, float z1,
                             float x2, float y2, float z2, float x3, float y3, float z3,
                             float nx, float ny, float nz,
                             float r, float g, float b, float a, int light, int ov) {
        vc.addVertex(m, x0, y0, z0).setColor(r, g, b, a).setUv(0f, 1f).setOverlay(ov).setLight(light).setNormal(nx, ny, nz);
        vc.addVertex(m, x1, y1, z1).setColor(r, g, b, a).setUv(1f, 1f).setOverlay(ov).setLight(light).setNormal(nx, ny, nz);
        vc.addVertex(m, x2, y2, z2).setColor(r, g, b, a).setUv(1f, 0f).setOverlay(ov).setLight(light).setNormal(nx, ny, nz);
        vc.addVertex(m, x3, y3, z3).setColor(r, g, b, a).setUv(0f, 0f).setOverlay(ov).setLight(light).setNormal(nx, ny, nz);
    }
}

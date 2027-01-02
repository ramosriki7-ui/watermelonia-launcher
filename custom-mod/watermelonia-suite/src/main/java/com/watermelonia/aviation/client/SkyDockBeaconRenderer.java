package com.watermelonia.aviation.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.aviation.SkyDockBeaconBlockEntity;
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
 * Create-style animated 3D renderer for {@link SkyDockBeaconBlockEntity}.
 * Renders a spinning, bobbing diamond beacon crystal surrounded by a
 * counter-rotating brass/iron docking halo ring.
 */
public class SkyDockBeaconRenderer implements BlockEntityRenderer<SkyDockBeaconBlockEntity> {
    private static final ResourceLocation CORE_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");
    private static final ResourceLocation BRASS_RING_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");
    private static final ResourceLocation IRON_RING_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");

    public SkyDockBeaconRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(SkyDockBeaconBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        float bob = (float) Math.sin(time * 0.085f) * 0.075f;

        poseStack.pushPose();
        poseStack.translate(0.5, 1.24 + bob, 0.5);

        // Spinning, bobbing diamond beacon crystal (full bright)
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 3.0f));
        poseStack.mulPose(Axis.XP.rotationDegrees(45.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        VertexConsumer core = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(CORE_TEX));
        drawBox(poseStack, core, -0.135f, -0.135f, -0.135f, 0.135f, 0.135f, 0.135f,
                0.55f, 0.95f, 1.0f, 0.95f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Outer counter-rotating brass docking halo ring
        VertexConsumer brassRing = bufferSource.getBuffer(RenderType.entityCutoutNoCull(BRASS_RING_TEX));
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 2.0f));
        poseStack.mulPose(Axis.XP.rotationDegrees(18.0f));
        drawRing(poseStack, brassRing, 0.36f, 0.03f, 0.95f, 0.82f, 0.42f, 1.0f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Inner counter-rotating iron stabilizer ring
        VertexConsumer ironRing = bufferSource.getBuffer(RenderType.entityCutoutNoCull(IRON_RING_TEX));
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 2.6f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(-24.0f));
        drawRing(poseStack, ironRing, 0.27f, 0.022f, 0.85f, 0.90f, 0.95f, 1.0f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();
    }

    static void drawRing(PoseStack ps, VertexConsumer vc, float radius, float thickness,
                         float r, float g, float b, float a, int light) {
        drawBox(ps, vc, -radius, -thickness, -radius, radius, thickness, -radius + thickness * 2, r, g, b, a, light);
        drawBox(ps, vc, -radius, -thickness, radius - thickness * 2, radius, thickness, radius, r, g, b, a, light);
        drawBox(ps, vc, -radius, -thickness, -radius, -radius + thickness * 2, thickness, radius, r, g, b, a, light);
        drawBox(ps, vc, radius - thickness * 2, -thickness, -radius, radius, thickness, radius, r, g, b, a, light);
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

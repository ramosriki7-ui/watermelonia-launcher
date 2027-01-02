package com.watermelonia.logistics.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.logistics.PostalLandingPadBlockEntity;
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
 * Create-style animated 3D renderer for {@link PostalLandingPadBlockEntity}.
 * Renders 4 rotating corner signal beacon pulses atop the bumper bollards and
 * a hovering, slowly pulsing emerald/cyan holographic landing chevron above
 * the recessed H-pad.
 */
public class PostalLandingPadRenderer implements BlockEntityRenderer<PostalLandingPadBlockEntity> {
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation CYAN_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");

    // Corner bollard top centers from postal_landing_pad.json (divided by 16)
    private static final float[][] CORNERS = {
            {0.075f, 0.54f, 0.075f}, // NW
            {0.925f, 0.54f, 0.075f}, // NE
            {0.075f, 0.54f, 0.925f}, // SW
            {0.925f, 0.54f, 0.925f}  // SE
    };

    public PostalLandingPadRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(PostalLandingPadBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;

        // 4 rotating corner signal beacon pulses
        VertexConsumer beaconVc = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(CYAN_TEX));
        for (int i = 0; i < CORNERS.length; i++) {
            float phase = i * 1.5707963f; // quarter-turn phase stagger
            float pulse = 0.55f + 0.45f * (float) Math.sin(time * 0.22f + phase);
            float lift = 0.025f * (float) Math.sin(time * 0.14f + phase);

            poseStack.pushPose();
            poseStack.translate(CORNERS[i][0], CORNERS[i][1] + lift, CORNERS[i][2]);
            poseStack.mulPose(Axis.YP.rotationDegrees(time * 4.5f + i * 90.0f));

            // Glowing signal diamond core
            drawBox(poseStack, beaconVc, -0.045f, -0.045f, -0.045f, 0.045f, 0.045f, 0.045f,
                    0.22f, 1.0f * pulse, 0.85f, 0.88f, LightTexture.FULL_BRIGHT);
            // Rotating horizontal signal sweep bar
            drawBox(poseStack, beaconVc, -0.085f, -0.012f, -0.016f, 0.085f, 0.012f, 0.016f,
                    0.25f, 0.98f, 0.92f, 0.55f + 0.35f * pulse, LightTexture.FULL_BRIGHT);
            poseStack.popPose();
        }

        // Hovering, slowly pulsing emerald/cyan holographic landing chevron above the recessed H-pad
        float bob = (float) Math.sin(time * 0.075f) * 0.055f;
        float holoPulse = 0.60f + 0.40f * (float) Math.sin(time * 0.12f);

        poseStack.pushPose();
        poseStack.translate(0.5, 0.68 + bob, 0.5);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 1.1f));

        VertexConsumer emeraldVc = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        drawChevron(poseStack, emeraldVc, 0.0f, 0.2f, 1.0f, 0.78f, 0.52f + 0.32f * holoPulse, LightTexture.FULL_BRIGHT);

        // Secondary lower echo chevron tinted cyan
        poseStack.pushPose();
        poseStack.translate(0.0, -0.18, 0.0);
        poseStack.scale(0.76f, 0.76f, 0.76f);
        drawChevron(poseStack, beaconVc, 0.0f, 0.22f, 0.95f, 1.0f, 0.35f + 0.30f * (1.0f - holoPulse), LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Thin hovering holographic ring around the H-pad target zone
        float r = 0.32f;
        float t = 0.014f;
        poseStack.translate(0.0, -0.28 - bob * 0.5f, 0.0);
        drawBox(poseStack, emeraldVc, -r, -t, -r, r, t, -r + t * 2,
                0.2f, 1.0f, 0.78f, 0.35f + 0.25f * holoPulse, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, emeraldVc, -r, -t, r - t * 2, r, t, r,
                0.2f, 1.0f, 0.78f, 0.35f + 0.25f * holoPulse, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, emeraldVc, -r, -t, -r, -r + t * 2, t, r,
                0.2f, 1.0f, 0.78f, 0.35f + 0.25f * holoPulse, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, emeraldVc, r - t * 2, -t, -r, r, t, r,
                0.2f, 1.0f, 0.78f, 0.35f + 0.25f * holoPulse, LightTexture.FULL_BRIGHT);

        poseStack.popPose();
    }

    private static void drawChevron(PoseStack ps, VertexConsumer vc, float yOffset,
                                    float r, float g, float b, float a, int light) {
        // Left wing angled downward to meet at center tip
        ps.pushPose();
        ps.translate(-0.085f, yOffset + 0.04f, 0.0f);
        ps.mulPose(Axis.ZP.rotationDegrees(-38.0f));
        drawBox(ps, vc, -0.14f, -0.024f, -0.024f, 0.12f, 0.024f, 0.024f, r, g, b, a, light);
        ps.popPose();

        // Right wing angled downward to meet at center tip
        ps.pushPose();
        ps.translate(0.085f, yOffset + 0.04f, 0.0f);
        ps.mulPose(Axis.ZP.rotationDegrees(38.0f));
        drawBox(ps, vc, -0.12f, -0.024f, -0.024f, 0.14f, 0.024f, 0.024f, r, g, b, a, light);
        ps.popPose();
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

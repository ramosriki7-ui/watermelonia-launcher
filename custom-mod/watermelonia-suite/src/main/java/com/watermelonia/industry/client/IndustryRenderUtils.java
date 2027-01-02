package com.watermelonia.industry.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import net.minecraft.client.renderer.texture.OverlayTexture;
import org.joml.Matrix4f;

/**
 * Shared box/ring geometry helpers for Watermelonia Industry BlockEntityRenderers.
 */
final class IndustryRenderUtils {
    private IndustryRenderUtils() {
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

    /**
     * Draws a hollow square containment ring lying in the XZ plane centered at the origin.
     */
    static void drawRing(PoseStack poseStack, VertexConsumer vc,
                         float outerRadius, float thickness, float halfHeight,
                         float r, float g, float b, float a, int light) {
        float inner = outerRadius - thickness;
        // +Z bar
        drawBox(poseStack, vc, -outerRadius, -halfHeight, inner, outerRadius, halfHeight, outerRadius, r, g, b, a, light);
        // -Z bar
        drawBox(poseStack, vc, -outerRadius, -halfHeight, -outerRadius, outerRadius, halfHeight, -inner, r, g, b, a, light);
        // +X bar
        drawBox(poseStack, vc, inner, -halfHeight, -inner, outerRadius, halfHeight, inner, r, g, b, a, light);
        // -X bar
        drawBox(poseStack, vc, -outerRadius, -halfHeight, -inner, -inner, halfHeight, inner, r, g, b, a, light);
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

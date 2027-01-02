package com.watermelonia.warfront.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.warfront.TerritoryCoreBlockEntity;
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
 * Animated territory core: a bobbing, spinning crystal with one counter-rotating ring per tier.
 * Turns red and spins faster while decaying or breached; dim when the claim has lapsed.
 */
public class TerritoryCoreRenderer implements BlockEntityRenderer<TerritoryCoreBlockEntity> {
    private static final ResourceLocation TEX =
            ResourceLocation.withDefaultNamespace("textures/block/white_concrete.png");
    private static final float[][] TIER_COLORS = {
            {1.0f, 0.62f, 0.38f},
            {0.78f, 0.85f, 0.95f},
            {0.30f, 0.95f, 0.55f},
            {1.0f, 0.22f, 0.32f}
    };

    public TerritoryCoreRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public int getViewDistance() {
        return 48;
    }

    @Override
    public void render(TerritoryCoreBlockEntity be, float partialTick, PoseStack ps,
                       MultiBufferSource buffers, int light, int overlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        int tier = Math.max(1, Math.min(4, be.getTier()));
        float[] c = TIER_COLORS[tier - 1];
        float r = c[0], g = c[1], b = c[2];
        float speed = 1.0f;
        float alpha = 1.0f;

        if (!be.isActive()) {
            r = g = b = 0.35f;
            speed = 0.25f;
        } else if (be.isBreached() || be.isDecaying()) {
            float pulse = 0.5f + 0.5f * (float) Math.sin(time * 0.45f);
            r = 1.0f;
            g = 0.15f + 0.2f * pulse;
            b = 0.12f;
            speed = 2.2f;
        }

        float bob = (float) Math.sin(time * 0.08f) * 0.07f;
        ps.pushPose();
        ps.translate(0.5, 1.45 + bob, 0.5);

        VertexConsumer vc = buffers.getBuffer(RenderType.entityTranslucentEmissive(TEX));
        int full = LightTexture.FULL_BRIGHT;

        // Crystal: two interlocked rotated cubes.
        float size = 0.11f + 0.02f * tier;
        ps.pushPose();
        ps.mulPose(Axis.YP.rotationDegrees(time * 3.0f * speed));
        ps.mulPose(Axis.XP.rotationDegrees(35.0f));
        box(ps, vc, -size, -size, -size, size, size, size, r, g, b, 0.85f * alpha, full);
        ps.mulPose(Axis.ZP.rotationDegrees(45.0f));
        box(ps, vc, -size, -size, -size, size, size, size, r, g, b, 0.85f * alpha, full);
        ps.popPose();

        // One ring per tier, each tilted and spinning in alternating directions.
        for (int i = 0; i < tier; i++) {
            float dir = (i % 2 == 0) ? 1.0f : -1.0f;
            float radius = 0.28f + 0.07f * i;
            ps.pushPose();
            ps.mulPose(Axis.YP.rotationDegrees(dir * time * (2.2f + 0.7f * i) * speed + i * 40.0f));
            ps.mulPose(Axis.XP.rotationDegrees(20.0f + 35.0f * i));
            ring(ps, vc, radius, 0.018f, r, g, b, 0.9f, full);
            ps.popPose();
        }

        // Diegetic floating HP bar (Strangeways-style world indicator, visible from all sides)
        if (be.isActive() && be.getMaxHealth() > 0) {
            float frac = Math.max(0.0f, Math.min(1.0f, (float) be.getHealth() / (float) be.getMaxHealth()));
            float hr = frac > 0.5f ? (1.0f - frac) * 2.0f : 1.0f;
            float hg = frac > 0.5f ? 0.95f : frac * 1.9f;
            float barW = 0.42f;
            ps.pushPose();
            ps.translate(0.0, 0.52, 0.0);
            ps.mulPose(Axis.YP.rotationDegrees(-time * 0.45f));
            // dark backing track
            box(ps, vc, -barW, -0.025f, -0.015f, barW, 0.025f, 0.015f, 0.08f, 0.1f, 0.12f, 0.65f, full);
            // glowing filled bar
            float fillEnd = -barW + (barW * 2.0f * frac);
            box(ps, vc, -barW + 0.01f, -0.018f, -0.02f, Math.max(-barW + 0.02f, fillEnd), 0.018f, 0.02f, hr, hg, 0.18f, 0.95f, full);
            ps.popPose();
        }
        ps.popPose();
    }

    private static void ring(PoseStack ps, VertexConsumer vc, float radius, float t,
                             float r, float g, float b, float a, int light) {
        box(ps, vc, -radius, -t, -radius, radius, t, -radius + t * 2, r, g, b, a, light);
        box(ps, vc, -radius, -t, radius - t * 2, radius, t, radius, r, g, b, a, light);
        box(ps, vc, -radius, -t, -radius, -radius + t * 2, t, radius, r, g, b, a, light);
        box(ps, vc, radius - t * 2, -t, -radius, radius, t, radius, r, g, b, a, light);
    }

    private static void box(PoseStack ps, VertexConsumer vc,
                            float x0, float y0, float z0, float x1, float y1, float z1,
                            float r, float g, float b, float a, int light) {
        Matrix4f m = ps.last().pose();
        int ov = OverlayTexture.NO_OVERLAY;
        quad(vc, m, x0, y1, z1, x1, y1, z1, x1, y1, z0, x0, y1, z0, 0, 1, 0, r, g, b, a, light, ov);
        quad(vc, m, x0, y0, z0, x1, y0, z0, x1, y0, z1, x0, y0, z1, 0, -1, 0, r * 0.75f, g * 0.75f, b * 0.75f, a, light, ov);
        quad(vc, m, x0, y0, z1, x1, y0, z1, x1, y1, z1, x0, y1, z1, 0, 0, 1, r * 0.9f, g * 0.9f, b * 0.9f, a, light, ov);
        quad(vc, m, x1, y0, z0, x0, y0, z0, x0, y1, z0, x1, y1, z0, 0, 0, -1, r * 0.85f, g * 0.85f, b * 0.85f, a, light, ov);
        quad(vc, m, x1, y0, z1, x1, y0, z0, x1, y1, z0, x1, y1, z1, 1, 0, 0, r * 0.88f, g * 0.88f, b * 0.88f, a, light, ov);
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

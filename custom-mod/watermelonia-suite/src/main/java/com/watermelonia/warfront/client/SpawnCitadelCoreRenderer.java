package com.watermelonia.warfront.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.warfront.SpawnCitadelCoreBlockEntity;
import net.minecraft.client.renderer.LightTexture;
import net.minecraft.client.renderer.MultiBufferSource;
import net.minecraft.client.renderer.RenderType;
import net.minecraft.client.renderer.blockentity.BlockEntityRenderer;
import net.minecraft.client.renderer.blockentity.BlockEntityRendererProvider;
import net.minecraft.client.renderer.texture.OverlayTexture;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.world.level.Level;
import org.joml.Matrix4f;

/** Grand emerald + gold Sovereign monument renderer for the Spawn Citadel Core (48m culled). */
public class SpawnCitadelCoreRenderer implements BlockEntityRenderer<SpawnCitadelCoreBlockEntity> {
    private static final ResourceLocation TEX =
            ResourceLocation.withDefaultNamespace("textures/block/white_concrete.png");

    public SpawnCitadelCoreRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public int getViewDistance() {
        return 48;
    }

    @Override
    public void render(SpawnCitadelCoreBlockEntity be, float partialTick, PoseStack ps,
                       MultiBufferSource buffers, int light, int overlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        float bob = (float) Math.sin(time * 0.06f) * 0.09f;

        ps.pushPose();
        ps.translate(0.5, 1.55 + bob, 0.5);

        VertexConsumer vc = buffers.getBuffer(RenderType.entityTranslucentEmissive(TEX));
        int full = LightTexture.FULL_BRIGHT;

        // Inner emerald-mint Sovereign star crystal
        ps.pushPose();
        ps.mulPose(Axis.YP.rotationDegrees(time * 2.4f));
        ps.mulPose(Axis.XP.rotationDegrees(35.0f));
        box(ps, vc, -0.18f, -0.18f, -0.18f, 0.18f, 0.18f, 0.18f, 0.18f, 0.96f, 0.62f, 0.92f, full);
        ps.mulPose(Axis.ZP.rotationDegrees(45.0f));
        box(ps, vc, -0.17f, -0.17f, -0.17f, 0.17f, 0.17f, 0.17f, 0.98f, 0.85f, 0.25f, 0.82f, full);
        ps.popPose();

        // 3 alternating gold/emerald/watermelon-crimson halo rings
        float[][] cols = {{0.2f, 0.95f, 0.55f}, {1.0f, 0.84f, 0.25f}, {1.0f, 0.28f, 0.42f}};
        for (int i = 0; i < 3; i++) {
            float dir = (i % 2 == 0) ? 1.0f : -1.0f;
            float r = 0.36f + 0.09f * i;
            ps.pushPose();
            ps.mulPose(Axis.YP.rotationDegrees(dir * time * (1.8f + 0.6f * i) + i * 50.0f));
            ps.mulPose(Axis.XP.rotationDegrees(18.0f + 32.0f * i));
            ring(ps, vc, r, 0.022f, cols[i][0], cols[i][1], cols[i][2], 0.92f, full);
            ps.popPose();
        }
        ps.popPose();
    }

    private static void ring(PoseStack ps, VertexConsumer vc, float r, float t, float cr, float cg, float cb, float ca, int light) {
        box(ps, vc, -r, -t, -r, r, t, -r + t * 2, cr, cg, cb, ca, light);
        box(ps, vc, -r, -t, r - t * 2, r, t, r, cr, cg, cb, ca, light);
        box(ps, vc, -r, -t, -r, -r + t * 2, t, r, cr, cg, cb, ca, light);
        box(ps, vc, r - t * 2, -t, -r, r, t, r, cr, cg, cb, ca, light);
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

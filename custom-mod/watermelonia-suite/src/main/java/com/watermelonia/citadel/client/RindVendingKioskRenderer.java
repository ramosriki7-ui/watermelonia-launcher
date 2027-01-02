package com.watermelonia.citadel.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.citadel.RindVendingKioskBlockEntity;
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
 * Create-style animated 3D renderer for {@link RindVendingKioskBlockEntity}.
 * Renders a rotating glowing cyan/gold rooftop kiosk emblem/sign floating
 * smoothly above the snowy cap plus a subtle pulsing front screen glow.
 */
public class RindVendingKioskRenderer implements BlockEntityRenderer<RindVendingKioskBlockEntity> {
    private static final ResourceLocation CYAN_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/diamond_block.png");
    private static final ResourceLocation GOLD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");

    public RindVendingKioskRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(RindVendingKioskBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;
        float bob = (float) Math.sin(time * 0.08f) * 0.055f;
        float pulse = 0.72f + 0.28f * (float) Math.sin(time * 0.14f);

        // Subtle pulsing front display screen glow (in front of recessed_display_screen at z = 3.8/16 = 0.2375)
        VertexConsumer screenGlow = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(CYAN_TEX));
        float screenAlpha = 0.22f + 0.18f * (float) Math.sin(time * 0.16f);
        drawBox(poseStack, screenGlow,
                0.205f, 0.392f, 0.230f, 0.682f, 0.820f, 0.236f,
                0.25f, 0.95f, 1.0f, screenAlpha, LightTexture.FULL_BRIGHT);

        // Rotating glowing cyan/gold rooftop kiosk emblem/sign floating above the snow roof cap (y = 1.0)
        poseStack.pushPose();
        poseStack.translate(0.5, 1.32 + bob, 0.58);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 2.2f));

        // Central glowing cyan diamond emblem core
        poseStack.pushPose();
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        VertexConsumer emblem = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(CYAN_TEX));
        drawBox(poseStack, emblem,
                -0.13f, -0.13f, -0.025f, 0.13f, 0.13f, 0.025f,
                0.20f, 0.98f * pulse, 1.0f, 0.92f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Outer rotating gold trim frame bars around the sign
        VertexConsumer gold = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(GOLD_TEX));
        float frame = 0.21f;
        float bar = 0.022f;
        drawBox(poseStack, gold, -frame, frame - bar, -0.02f, frame, frame, 0.02f,
                1.0f, 0.86f, 0.28f, 0.95f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, -frame, -frame, -0.02f, frame, -frame + bar, 0.02f,
                1.0f, 0.86f, 0.28f, 0.95f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, -frame, -frame, -0.02f, -frame + bar, frame, 0.02f,
                1.0f, 0.86f, 0.28f, 0.95f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, frame - bar, -frame, -0.02f, frame, frame, 0.02f,
                1.0f, 0.86f, 0.28f, 0.95f, LightTexture.FULL_BRIGHT);

        // Counter-rotating gold pedestal halo beneath the sign
        poseStack.pushPose();
        poseStack.translate(0.0, -0.22, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 4.4f));
        float ringR = 0.16f;
        float ringT = 0.016f;
        drawBox(poseStack, gold, -ringR, -ringT, -ringR, ringR, ringT, -ringR + ringT * 2,
                1.0f, 0.88f, 0.35f, 0.85f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, -ringR, -ringT, ringR - ringT * 2, ringR, ringT, ringR,
                1.0f, 0.88f, 0.35f, 0.85f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, -ringR, -ringT, -ringR, -ringR + ringT * 2, ringT, ringR,
                1.0f, 0.88f, 0.35f, 0.85f, LightTexture.FULL_BRIGHT);
        drawBox(poseStack, gold, ringR - ringT * 2, -ringT, -ringR, ringR, ringT, ringR,
                1.0f, 0.88f, 0.35f, 0.85f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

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

package com.watermelonia.defense.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.defense.SentryFrameBlockEntity;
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
 * Create-style kinetic 3D turret renderer for {@link SentryFrameBlockEntity}.
 * Sweeps on patrol when idle, tracks locked hostile targets in yaw/pitch, and
 * kicks its twin-rail barrel backward on recoil when firing.
 */
public class SentryFrameRenderer implements BlockEntityRenderer<SentryFrameBlockEntity> {
    private static final ResourceLocation TURRET_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/polished_deepslate.png");
    private static final ResourceLocation BARREL_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/iron_block.png");
    private static final ResourceLocation OPTIC_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/redstone_block.png");

    public SentryFrameRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public int getViewDistance() {
        return 48;
    }

    @Override
    public void render(SentryFrameBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float time = (level != null ? level.getGameTime() : 0L) + partialTick;

        float yaw = be.hasTarget()
                ? be.getTargetYaw()
                : (float) (Math.sin(time * 0.045f + be.getBlockPos().getX() * 0.7f) * 55.0f + (be.getBlockPos().getZ() * 37.0f) % 360.0f);
        float pitch = be.hasTarget()
                ? Math.max(-25.0f, Math.min(35.0f, be.getTargetPitch()))
                : (float) (Math.sin(time * 0.025f) * 4.0f + 2.0f);
        float recoil = be.getRecoilTicks() > 0 ? Math.max(0.0f, (be.getRecoilTicks() - partialTick) / 6.0f) * 0.14f : 0.0f;

        poseStack.pushPose();
        // Mount gimbal turret cleanly atop the chamfered sentry_frame pedestal
        poseStack.translate(0.5, 0.92, 0.5);
        poseStack.mulPose(Axis.YP.rotationDegrees(yaw));

        VertexConsumer hull = bufferSource.getBuffer(RenderType.entityCutoutNoCull(TURRET_TEX));
        // Swivel ring & yoke arms
        drawBox(poseStack, hull, -0.22f, -0.06f, -0.22f, 0.22f, 0.06f, 0.22f, 1.0f, 1.0f, 1.0f, 1.0f, packedLight);
        drawBox(poseStack, hull, -0.24f, 0.04f, -0.10f, -0.14f, 0.30f, 0.10f, 1.0f, 1.0f, 1.0f, 1.0f, packedLight);
        drawBox(poseStack, hull, 0.14f, 0.04f, -0.10f, 0.24f, 0.30f, 0.10f, 1.0f, 1.0f, 1.0f, 1.0f, packedLight);

        // Elevating gun cradle + recoil
        poseStack.translate(0.0, 0.24, 0.0);
        poseStack.mulPose(Axis.XP.rotationDegrees(-pitch));

        drawBox(poseStack, hull, -0.14f, -0.10f, -0.24f, 0.14f, 0.12f, 0.20f, 0.95f, 0.98f, 0.95f, 1.0f, packedLight);

        VertexConsumer barrel = bufferSource.getBuffer(RenderType.entityCutoutNoCull(BARREL_TEX));
        // Twin recoil barrels sliding along Z
        drawBox(poseStack, barrel, -0.09f, -0.03f, 0.14f - recoil, -0.03f, 0.03f, 0.62f - recoil, 1.0f, 1.0f, 1.0f, 1.0f, packedLight);
        drawBox(poseStack, barrel, 0.03f, -0.03f, 0.14f - recoil, 0.09f, 0.03f, 0.62f - recoil, 1.0f, 1.0f, 1.0f, 1.0f, packedLight);
        // Muzzle brake collar
        drawBox(poseStack, barrel, -0.11f, -0.045f, 0.50f - recoil, 0.11f, 0.045f, 0.57f - recoil, 0.7f, 0.78f, 0.7f, 1.0f, packedLight);

        // Glowing red targeting optic eye (bright emissive)
        VertexConsumer optic = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(OPTIC_TEX));
        float pulse = be.hasTarget() ? 1.0f : 0.65f + 0.35f * (float) Math.sin(time * 0.18f);
        drawBox(poseStack, optic, -0.055f, 0.08f, 0.10f, 0.055f, 0.145f, 0.22f, 1.0f, pulse * 0.3f, pulse * 0.3f, 1.0f, LightTexture.FULL_BRIGHT);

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

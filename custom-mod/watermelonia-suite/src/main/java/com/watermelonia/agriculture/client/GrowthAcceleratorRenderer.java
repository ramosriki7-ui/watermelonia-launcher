package com.watermelonia.agriculture.client;

import com.mojang.blaze3d.vertex.PoseStack;
import com.mojang.blaze3d.vertex.VertexConsumer;
import com.mojang.math.Axis;
import com.watermelonia.agriculture.GrowthAcceleratorBlockEntity;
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
 * Create-style kinetic 3D renderer for {@link GrowthAcceleratorBlockEntity}.
 * Renders:
 * <ul>
 *   <li>A central rotating brass spindle hub with 4 sweeping rotary spray arms and glowing emerald nozzle tips</li>
 *   <li>A bobbing, slowly rotating glowing emerald/gold seed core floating above the hub</li>
 *   <li>Two counter-orbiting emerald growth pulse motes spiraling above the core</li>
 * </ul>
 */
public class GrowthAcceleratorRenderer implements BlockEntityRenderer<GrowthAcceleratorBlockEntity> {
    private static final ResourceLocation EMERALD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/emerald_block.png");
    private static final ResourceLocation GOLD_TEX =
            ResourceLocation.withDefaultNamespace("textures/block/gold_block.png");

    public GrowthAcceleratorRenderer(BlockEntityRendererProvider.Context context) {
    }

    @Override
    public void render(GrowthAcceleratorBlockEntity be, float partialTick, PoseStack poseStack,
                       MultiBufferSource bufferSource, int packedLight, int packedOverlay) {
        Level level = be.getLevel();
        float seed = be.getBlockPos().getX() * 0.73f + be.getBlockPos().getZ() * 1.19f;
        float time = (level != null ? level.getGameTime() : 0L) + partialTick + seed;
        float bob = (float) Math.sin(time * 0.09f) * 0.06f;

        VertexConsumer brass = bufferSource.getBuffer(RenderType.entitySolid(GOLD_TEX));
        VertexConsumer emeraldGlow = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(EMERALD_TEX));
        VertexConsumer goldGlow = bufferSource.getBuffer(RenderType.entityTranslucentEmissive(GOLD_TEX));

        poseStack.pushPose();
        poseStack.translate(0.5, 1.0, 0.5);

        // 1. Rotating brass spindle hub & 4 sweeping spray arms
        poseStack.pushPose();
        poseStack.translate(0.0, 0.06, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(time * 4.0f));

        // Central brass drive shaft & hub collar
        drawBox(poseStack, brass, -0.07f, -0.06f, -0.07f, 0.07f, 0.14f, 0.07f,
                0.88f, 0.72f, 0.30f, 1.0f, packedLight);
        drawBox(poseStack, brass, -0.11f, 0.01f, -0.11f, 0.11f, 0.07f, 0.11f,
                0.92f, 0.78f, 0.36f, 1.0f, packedLight);

        // 4 orthogonal brass spray arms with glowing emerald nozzles
        for (int i = 0; i < 4; i++) {
            poseStack.pushPose();
            poseStack.mulPose(Axis.YP.rotationDegrees(i * 90.0f));
            // Arm bar
            drawBox(poseStack, brass, 0.08f, 0.025f, -0.025f, 0.38f, 0.06f, 0.025f,
                    0.86f, 0.68f, 0.28f, 1.0f, packedLight);
            // Angled tip cap
            drawBox(poseStack, brass, 0.35f, 0.015f, -0.04f, 0.42f, 0.08f, 0.04f,
                    0.78f, 0.58f, 0.22f, 1.0f, packedLight);
            // Glowing emerald spray nozzle emitter on top of arm tip
            drawBox(poseStack, emeraldGlow, 0.365f, 0.08f, -0.025f, 0.405f, 0.125f, 0.025f,
                    0.28f, 1.0f, 0.58f, 0.94f, LightTexture.FULL_BRIGHT);
            poseStack.popPose();
        }
        poseStack.popPose();

        // 2. Bobbing, rotating glowing emerald & gold seed core
        poseStack.pushPose();
        poseStack.translate(0.0, 0.36 + bob, 0.0);
        poseStack.mulPose(Axis.YP.rotationDegrees(-time * 2.2f));

        // Emerald seed body
        drawBox(poseStack, emeraldGlow, -0.08f, -0.14f, -0.08f, 0.08f, 0.14f, 0.08f,
                0.24f, 1.0f, 0.56f, 0.95f, LightTexture.FULL_BRIGHT);

        // Inner golden diamond girdle tilted 45 deg
        poseStack.pushPose();
        poseStack.mulPose(Axis.YP.rotationDegrees(45.0f));
        drawBox(poseStack, goldGlow, -0.095f, -0.055f, -0.095f, 0.095f, 0.055f, 0.095f,
                1.0f, 0.84f, 0.28f, 0.92f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        // Pointed apex gem
        poseStack.pushPose();
        poseStack.translate(0.0, 0.16, 0.0);
        poseStack.mulPose(Axis.XP.rotationDegrees(45.0f));
        poseStack.mulPose(Axis.ZP.rotationDegrees(45.0f));
        drawBox(poseStack, emeraldGlow, -0.055f, -0.055f, -0.055f, 0.055f, 0.055f, 0.055f,
                0.42f, 1.0f, 0.68f, 0.95f, LightTexture.FULL_BRIGHT);
        poseStack.popPose();

        poseStack.popPose();

        // 3. Two counter-orbiting emerald/gold growth pulse motes
        for (int i = 0; i < 2; i++) {
            float angle = -time * 0.07f + i * (float) Math.PI;
            float radius = 0.28f;
            float mx = (float) Math.cos(angle) * radius;
            float mz = (float) Math.sin(angle) * radius;
            float my = 0.34f + (float) Math.sin(time * 0.13f + i * 2.4f) * 0.11f;

            poseStack.pushPose();
            poseStack.translate(mx, my, mz);
            poseStack.mulPose(Axis.YP.rotationDegrees(time * 5.0f + i * 180.0f));
            poseStack.mulPose(Axis.ZP.rotationDegrees(22.5f));
            if (i == 0) {
                drawBox(poseStack, emeraldGlow, -0.035f, -0.06f, -0.035f, 0.035f, 0.06f, 0.035f,
                        0.30f, 1.0f, 0.62f, 0.92f, LightTexture.FULL_BRIGHT);
            } else {
                drawBox(poseStack, goldGlow, -0.035f, -0.06f, -0.035f, 0.035f, 0.06f, 0.035f,
                        1.0f, 0.86f, 0.32f, 0.92f, LightTexture.FULL_BRIGHT);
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

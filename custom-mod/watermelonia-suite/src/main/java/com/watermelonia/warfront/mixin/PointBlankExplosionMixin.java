package com.watermelonia.warfront.mixin;

import com.watermelonia.warfront.WarfrontProtection;
import net.minecraft.core.BlockPos;
import net.minecraft.world.entity.Entity;
import net.minecraft.world.level.Explosion;
import net.minecraft.world.level.Level;
import org.spongepowered.asm.mixin.Mixin;
import org.spongepowered.asm.mixin.Pseudo;
import org.spongepowered.asm.mixin.Shadow;
import org.spongepowered.asm.mixin.injection.At;
import org.spongepowered.asm.mixin.injection.Inject;
import org.spongepowered.asm.mixin.injection.callback.CallbackInfo;

import java.util.List;

/** Prevents Point Blank custom explosions from breaking blocks in spawn or unbreached claims (including Aeronautics ships). */
@Pseudo
@Mixin(targets = "com.vicmatskiv.pointblank.explosion.CustomExplosion", remap = false)
public abstract class PointBlankExplosionMixin extends Explosion {
    @Shadow
    private Level level;

    protected PointBlankExplosionMixin(Level level, Entity source, double x, double y, double z,
                                       float radius, boolean fire, BlockInteraction blockInteraction) {
        super(level, source, x, y, z, radius, fire, blockInteraction);
    }

    @Inject(method = "finalizeExplosion(Z)V", at = @At("HEAD"))
    private void onFinalizeExplosion(boolean spawnParticles, CallbackInfo ci) {
        if (level != null && !level.isClientSide()) {
            List<BlockPos> toBlow = this.getToBlow();
            toBlow.removeIf(pos -> WarfrontProtection.isProtectedFromExplosion(level, pos));
        }
    }
}

package com.watermelonia.warfront.mixin;

import com.watermelonia.warfront.WarfrontProtection;
import net.minecraft.core.BlockPos;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.state.BlockState;
import org.spongepowered.asm.mixin.Mixin;
import org.spongepowered.asm.mixin.Pseudo;
import org.spongepowered.asm.mixin.injection.At;
import org.spongepowered.asm.mixin.injection.Inject;
import org.spongepowered.asm.mixin.injection.callback.CallbackInfoReturnable;

import java.util.function.BiConsumer;

/** Prevents Create Big Cannons partial block damage inside spawn & unbreached claims (including Aeronautics ships). */
@Pseudo
@Mixin(targets = "rbasamoyai.createbigcannons.base.PartialBlockDamageManager", remap = false)
public abstract class CbcPartialBlockDamageMixin {
    @Inject(
            method = "damageBlock(Lnet/minecraft/core/BlockPos;FLnet/minecraft/world/level/block/state/BlockState;Lnet/minecraft/world/level/Level;Ljava/util/function/BiConsumer;)Z",
            at = @At("HEAD"),
            cancellable = true
    )
    private void onDamageBlock(BlockPos pos, float damage, BlockState state, Level level,
                               BiConsumer<Level, BlockPos> breakCallback, CallbackInfoReturnable<Boolean> cir) {
        if (level != null && !level.isClientSide() && WarfrontProtection.isProtectedFromExplosion(level, pos)) {
            cir.setReturnValue(false);
        }
    }
}

package com.watermelonia.citadel;

import net.minecraft.core.BlockPos;
import net.minecraft.core.HolderLookup;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Block entity backing {@link RindVendingKioskBlock} to drive its animated
 * rooftop emblem sign and track its active Emerald vending selection
 * (default Power Supply: 2x Juice Cell, or Field Rations: 4x Golden Carrot).
 */
public class RindVendingKioskBlockEntity extends BlockEntity {
    private boolean vendRations = false;

    public RindVendingKioskBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.RIND_VENDING_KIOSK.get(), pos, state);
    }

    public boolean isVendRations() {
        return vendRations;
    }

    public boolean toggleMode() {
        vendRations = !vendRations;
        setChanged();
        return vendRations;
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        tag.putBoolean("VendRations", vendRations);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        vendRations = tag.getBoolean("VendRations");
    }
}

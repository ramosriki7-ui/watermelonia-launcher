package com.watermelonia.machines;

import net.minecraft.core.BlockPos;
import net.minecraft.core.HolderLookup;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;

/**
 * Block entity backing {@link MelonJuicerBlock} for 3D spinning brass press drum
 * rendering and single-slice press buffering (2 Melon Slices -> 1 Melon Essence).
 */
public class MelonJuicerBlockEntity extends BlockEntity {
    private int storedSlices = 0;

    public MelonJuicerBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.MELON_JUICER.get(), pos, state);
    }

    public int getStoredSlices() {
        return storedSlices;
    }

    public void setStoredSlices(int storedSlices) {
        this.storedSlices = Math.max(0, Math.min(1, storedSlices));
        setChanged();
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        tag.putInt("StoredSlices", storedSlices);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        storedSlices = Math.max(0, Math.min(1, tag.getInt("StoredSlices")));
    }
}

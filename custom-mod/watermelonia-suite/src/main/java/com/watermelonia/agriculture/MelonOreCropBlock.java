package com.watermelonia.agriculture;

import net.minecraft.world.level.ItemLike;
import net.minecraft.world.level.block.CropBlock;

import java.util.function.Supplier;

/**
 * Parameterized crop block for Melon Ore Seeds.
 */
public class MelonOreCropBlock extends CropBlock {
    private final Supplier<ItemLike> seedSupplier;

    public MelonOreCropBlock(Properties properties, Supplier<ItemLike> seedSupplier) {
        super(properties);
        this.seedSupplier = seedSupplier;
    }

    @Override
    protected ItemLike getBaseSeedId() {
        return seedSupplier.get();
    }
}

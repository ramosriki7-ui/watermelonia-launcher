package com.watermelonia.citadel;

import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * Block registrations for Watermelonia Citadel.
 * BlockItems are registered strictly in {@link ModItems} to avoid any class-init cycle.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS =
            DeferredRegister.createBlocks(WatermeloniaCitadel.MOD_ID);

    public static final DeferredBlock<Block> SOVEREIGN_TOWN_BANNER = registerCitadelBlock(
            "sovereign_town_banner", 2.5f, 20.0f, 0, SoundType.WOOD, false);

    public static final DeferredBlock<Block> RIND_VENDING_KIOSK = BLOCKS.register(
            "rind_vending_kiosk", () -> new RindVendingKioskBlock(BlockBehaviour.Properties.of()
                    .strength(4.0f, 30.0f)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> 0)
                    .sound(SoundType.METAL)
                    .noOcclusion()));

    public static final DeferredBlock<Block> RIND_CASK_DISTILLER = registerCitadelBlock(
            "rind_cask_distiller", 3.5f, 25.0f, 0, SoundType.WOOD, false);

    public static final DeferredBlock<Block> TAILOR_RIND_LOOM = registerCitadelBlock(
            "tailor_rind_loom", 3.0f, 18.0f, 0, SoundType.WOOD, false);

    public static final DeferredBlock<Block> HALL_TROPHY_PLAQUE = registerCitadelBlock(
            "hall_trophy_plaque", 3.5f, 25.0f, 0, SoundType.METAL, false);

    public static final DeferredBlock<Block> GRAND_PRIX_GATE = registerCitadelBlock(
            "grand_prix_gate", 4.5f, 35.0f, 12, SoundType.METAL, false);

    private static DeferredBlock<Block> registerCitadelBlock(
            String name, float hardness, float resistance, int lightLevel, SoundType soundType, boolean noOcclusion) {
        return BLOCKS.register(name, () -> {
            BlockBehaviour.Properties props = BlockBehaviour.Properties.of()
                    .strength(hardness, resistance)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> lightLevel)
                    .sound(soundType);
            if (noOcclusion) {
                props.noOcclusion();
            }
            return new Block(props);
        });
    }
}

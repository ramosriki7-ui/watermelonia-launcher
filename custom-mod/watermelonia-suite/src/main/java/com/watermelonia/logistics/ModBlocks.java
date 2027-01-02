package com.watermelonia.logistics;

import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredRegister;

/**
 * Registers Watermelonia Logistics blocks.
 * BlockItem registrations live strictly in {@link ModItems} to avoid any {@code <clinit>} cycle.
 */
public class ModBlocks {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaLogistics.MOD_ID);

    public static final DeferredBlock<Block> COMPRESSED_RIND_ASPHALT = BLOCKS.register(
            "compressed_rind_asphalt",
            () -> new RindRoadBlock(
                    BlockBehaviour.Properties.of()
                            .strength(4.5f, 50.0f)
                            .requiresCorrectToolForDrops()
                            .sound(SoundType.STONE),
                    1,
                    "tooltip.watermelonia_logistics.compressed_rind_asphalt"
            )
    );

    public static final DeferredBlock<Block> INDUCTIVE_LANE_MARKER = BLOCKS.register(
            "inductive_lane_marker",
            () -> new RindRoadBlock(
                    BlockBehaviour.Properties.of()
                            .strength(4.0f, 40.0f)
                            .requiresCorrectToolForDrops()
                            .lightLevel(state -> 10)
                            .sound(SoundType.METAL),
                    2,
                    "tooltip.watermelonia_logistics.inductive_lane_marker"
            )
    );

    public static final DeferredBlock<Block> POSTAL_LANDING_PAD = BLOCKS.register(
            "postal_landing_pad", () -> new PostalLandingPadBlock(BlockBehaviour.Properties.of()
                    .strength(5.0f, 100.0f)
                    .requiresCorrectToolForDrops()
                    .lightLevel(state -> 0)
                    .sound(SoundType.METAL)
                    .noOcclusion()));

    public static final DeferredBlock<Block> VEHICLE_REPAIR_LIFT = registerLogisticsBlock(
            "vehicle_repair_lift", 6.0f, 120.0f, 0, SoundType.METAL, false);

    public static final DeferredBlock<Block> SOVEREIGN_TRANSIT_ARCH = registerLogisticsBlock(
            "sovereign_transit_arch", 10.0f, 1200.0f, 12, SoundType.METAL, false);

    private static DeferredBlock<Block> registerLogisticsBlock(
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

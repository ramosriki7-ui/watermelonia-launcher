package com.watermelonia.warfront;

import net.minecraft.core.registries.Registries;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.BlockItem;
import net.minecraft.world.item.CreativeModeTab;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Rarity;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.SoundType;
import net.minecraft.world.level.block.entity.BlockEntityType;
import net.minecraft.world.level.block.state.BlockBehaviour;
import net.neoforged.neoforge.registries.DeferredBlock;
import net.neoforged.neoforge.registries.DeferredHolder;
import net.neoforged.neoforge.registries.DeferredRegister;

import java.util.ArrayList;
import java.util.List;

public final class WarfrontRegistry {
    public static final DeferredRegister.Blocks BLOCKS = DeferredRegister.createBlocks(WatermeloniaWarfront.MOD_ID);
    public static final DeferredRegister.Items ITEMS = DeferredRegister.createItems(WatermeloniaWarfront.MOD_ID);
    public static final DeferredRegister<BlockEntityType<?>> BLOCK_ENTITIES =
            DeferredRegister.create(Registries.BLOCK_ENTITY_TYPE, WatermeloniaWarfront.MOD_ID);
    public static final DeferredRegister<CreativeModeTab> TABS =
            DeferredRegister.create(Registries.CREATIVE_MODE_TAB, WatermeloniaWarfront.MOD_ID);

    public static final String[] TIER_NAMES = {"rind", "alloy", "seedforged", "sovereign"};
    private static final Rarity[] RARITIES = {Rarity.COMMON, Rarity.UNCOMMON, Rarity.RARE, Rarity.EPIC};

    public static final List<DeferredBlock<TerritoryCoreBlock>> CORES = new ArrayList<>();
    public static final List<DeferredBlock<BreachChargeBlock>> CHARGES = new ArrayList<>();

    static {
        for (int i = 0; i < 4; i++) {
            final int tier = i + 1;
            String coreName = TIER_NAMES[i] + "_territory_core";
            DeferredBlock<TerritoryCoreBlock> core = BLOCKS.register(coreName, () -> new TerritoryCoreBlock(
                    BlockBehaviour.Properties.of().strength(25.0f, 1200.0f).sound(SoundType.METAL)
                            .lightLevel(s -> 6 + tier * 2).noOcclusion(), tier));
            final Rarity rarity = RARITIES[i];
            ITEMS.register(coreName, () -> new BlockItem(core.get(), new Item.Properties().rarity(rarity)));
            CORES.add(core);

            String chargeName = TIER_NAMES[i] + "_breach_charge";
            DeferredBlock<BreachChargeBlock> charge = BLOCKS.register(chargeName, () -> new BreachChargeBlock(
                    BlockBehaviour.Properties.of().strength(1.5f, 6.0f).sound(SoundType.METAL), tier));
            ITEMS.register(chargeName, () -> new BlockItem(charge.get(), new Item.Properties().rarity(rarity)));
            CHARGES.add(charge);
        }
    }

    public static final DeferredBlock<SpawnCitadelCoreBlock> CITADEL_SPAWN_CORE = BLOCKS.register("citadel_spawn_core",
            () -> new SpawnCitadelCoreBlock(BlockBehaviour.Properties.of()
                    .strength(-1.0f, 3600000.0f)
                    .sound(SoundType.AMETHYST)
                    .lightLevel(s -> 15)
                    .noOcclusion()
                    .noLootTable()));

    static {
        ITEMS.register("citadel_spawn_core", () -> new BlockItem(CITADEL_SPAWN_CORE.get(), new Item.Properties().rarity(Rarity.EPIC)));
    }

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<SpawnCitadelCoreBlockEntity>> SPAWN_CITADEL_CORE_BE =
            BLOCK_ENTITIES.register("citadel_spawn_core", () -> BlockEntityType.Builder.of(
                    SpawnCitadelCoreBlockEntity::new, CITADEL_SPAWN_CORE.get()).build(null));

    public static final DeferredHolder<BlockEntityType<?>, BlockEntityType<TerritoryCoreBlockEntity>> TERRITORY_CORE_BE =
            BLOCK_ENTITIES.register("territory_core", () -> BlockEntityType.Builder.of(
                    TerritoryCoreBlockEntity::new,
                    CORES.stream().map(DeferredBlock::get).toArray(Block[]::new)).build(null));

    public static final DeferredHolder<CreativeModeTab, CreativeModeTab> WARFRONT_TAB =
            TABS.register("warfront", () -> CreativeModeTab.builder()
                    .title(Component.translatable("itemGroup.watermelonia_warfront.warfront"))
                    .icon(() -> new ItemStack(CORES.get(3).get()))
                    .displayItems((params, output) -> {
                        output.accept(CITADEL_SPAWN_CORE.get());
                        CORES.forEach(b -> output.accept(b.get()));
                        CHARGES.forEach(b -> output.accept(b.get()));
                    })
                    .build());

    private WarfrontRegistry() {
    }
}

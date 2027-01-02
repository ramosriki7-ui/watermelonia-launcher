package com.watermelonia.industry;

import net.minecraft.core.BlockPos;
import net.minecraft.core.Direction;
import net.minecraft.core.HolderLookup;
import net.minecraft.core.particles.ParticleTypes;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.network.protocol.Packet;
import net.minecraft.network.protocol.game.ClientGamePacketListener;
import net.minecraft.network.protocol.game.ClientboundBlockEntityDataPacket;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.Block;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import net.neoforged.neoforge.capabilities.Capabilities;
import net.neoforged.neoforge.energy.IEnergyStorage;
import org.jetbrains.annotations.Nullable;

/**
 * Block entity backing {@link SovereignJuiceReactorBlock}.
 * Generates 12,000 FE/t clean endgame power (boosted to 24,000 FE/t when an adjacent
 * block is {@link ModBlocks#CRYO_JUICE_RADIATOR}) and pushes FE into adjacent cables/motors.
 */
public class SovereignJuiceReactorBlockEntity extends BlockEntity {
    public static final int BASE_FE_PER_TICK = 12_000;
    public static final int CRYO_BOOSTED_FE_PER_TICK = 24_000;
    public static final int CAPACITY = 1_000_000;
    public static final int MAX_EXTRACT = 100_000;

    private int energy = 0;
    private boolean cryoBoosted = false;
    private int scanCooldown = 0;

    private final IEnergyStorage energyPort = new IEnergyStorage() {
        @Override
        public int receiveEnergy(int maxReceive, boolean simulate) {
            return 0;
        }

        @Override
        public int extractEnergy(int maxExtract, boolean simulate) {
            int extracted = Math.min(energy, Math.min(MAX_EXTRACT, Math.max(0, maxExtract)));
            if (!simulate && extracted > 0) {
                energy -= extracted;
                setChanged();
            }
            return extracted;
        }

        @Override
        public int getEnergyStored() {
            return energy;
        }

        @Override
        public int getMaxEnergyStored() {
            return CAPACITY;
        }

        @Override
        public boolean canExtract() {
            return true;
        }

        @Override
        public boolean canReceive() {
            return false;
        }
    };

    public SovereignJuiceReactorBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.SOVEREIGN_JUICE_REACTOR.get(), pos, state);
    }

    public IEnergyStorage getEnergyStorage(@Nullable Direction side) {
        return energyPort;
    }

    public boolean isCryoBoosted() {
        return cryoBoosted;
    }

    public int getEnergy() {
        return energy;
    }

    public int getCurrentGenerationRate() {
        return cryoBoosted ? CRYO_BOOSTED_FE_PER_TICK : BASE_FE_PER_TICK;
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, SovereignJuiceReactorBlockEntity be) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }

        boolean dirty = false;
        if (--be.scanCooldown <= 0) {
            be.scanCooldown = 20;
            boolean foundRadiator = hasAdjacentCryoRadiator(serverLevel, pos);
            if (foundRadiator != be.cryoBoosted) {
                be.cryoBoosted = foundRadiator;
                dirty = true;
                serverLevel.sendBlockUpdated(pos, state, state, Block.UPDATE_CLIENTS);
            }
            if (be.cryoBoosted) {
                serverLevel.sendParticles(
                        ParticleTypes.SNOWFLAKE,
                        pos.getX() + 0.5, pos.getY() + 1.25, pos.getZ() + 0.5,
                        3, 0.28, 0.18, 0.28, 0.01
                );
            }
        }

        int genRate = be.getCurrentGenerationRate();
        if (be.energy < CAPACITY) {
            int next = Math.min(CAPACITY, be.energy + genRate);
            if (next != be.energy) {
                be.energy = next;
                dirty = true;
            }
        }

        if (be.energy > 0) {
            for (Direction dir : Direction.values()) {
                if (be.energy <= 0) {
                    break;
                }
                BlockPos neighborPos = pos.relative(dir);
                IEnergyStorage receiver = serverLevel.getCapability(
                        Capabilities.EnergyStorage.BLOCK, neighborPos, dir.getOpposite());
                if (receiver != null && receiver.canReceive()) {
                    int offer = Math.min(be.energy, MAX_EXTRACT);
                    int accepted = receiver.receiveEnergy(offer, false);
                    if (accepted > 0) {
                        be.energy -= accepted;
                        dirty = true;
                    }
                }
            }
        }

        if (dirty) {
            be.setChanged();
        }
    }

    private static boolean hasAdjacentCryoRadiator(Level level, BlockPos pos) {
        Block radiator = ModBlocks.CRYO_JUICE_RADIATOR.get();
        for (Direction dir : Direction.values()) {
            if (level.getBlockState(pos.relative(dir)).is(radiator)) {
                return true;
            }
        }
        return false;
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        tag.putInt("Energy", energy);
        tag.putBoolean("CryoBoosted", cryoBoosted);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        energy = Math.max(0, Math.min(CAPACITY, tag.getInt("Energy")));
        cryoBoosted = tag.getBoolean("CryoBoosted");
    }

    @Override
    public CompoundTag getUpdateTag(HolderLookup.Provider registries) {
        CompoundTag tag = new CompoundTag();
        tag.putBoolean("CryoBoosted", cryoBoosted);
        return tag;
    }

    @Override
    public Packet<ClientGamePacketListener> getUpdatePacket() {
        return ClientboundBlockEntityDataPacket.create(this);
    }
}

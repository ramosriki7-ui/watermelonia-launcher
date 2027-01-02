package com.watermelonia.machines;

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
 * Block entity backing {@link BioMelonGeneratorBlock}.
 * Generates 40 FE/t passively via ambient bio-trickle, or 320 FE/t when fueled
 * with Melon Slices (+400t) or Melon Essence (+1,200t), and pushes FE to all
 * adjacent NeoForge energy receivers (Create Additions, Better Motors, Mekanism, Powah, AE2).
 */
public class BioMelonGeneratorBlockEntity extends BlockEntity {
    public static final int PASSIVE_FE_PER_TICK = 40;
    public static final int ACTIVE_FE_PER_TICK = 320;
    public static final int CAPACITY = 64_000;
    public static final int MAX_EXTRACT = 1_280;
    public static final int MAX_BURN_TICKS = 24_000;

    private int energy = 0;
    private int burnTicks = 0;
    private boolean syncedFueled = false;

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

    public BioMelonGeneratorBlockEntity(BlockPos pos, BlockState state) {
        super(ModBlockEntities.BIO_MELON_GENERATOR.get(), pos, state);
    }

    public IEnergyStorage getEnergyStorage(@Nullable Direction side) {
        return energyPort;
    }

    public boolean isFueled() {
        return burnTicks > 0 || syncedFueled;
    }

    public int getBurnTicks() {
        return burnTicks;
    }

    public int getEnergy() {
        return energy;
    }

    public int getCurrentGenerationRate() {
        return burnTicks > 0 ? ACTIVE_FE_PER_TICK : PASSIVE_FE_PER_TICK;
    }

    public boolean addFuel(int ticksToAdd) {
        if (burnTicks >= MAX_BURN_TICKS) {
            return false;
        }
        boolean wasFueled = burnTicks > 0;
        burnTicks = Math.min(MAX_BURN_TICKS, burnTicks + ticksToAdd);
        syncedFueled = burnTicks > 0;
        setChanged();
        if (!wasFueled && level instanceof ServerLevel serverLevel) {
            serverLevel.sendBlockUpdated(worldPosition, getBlockState(), getBlockState(), Block.UPDATE_CLIENTS);
        }
        return true;
    }

    public static void serverTick(Level level, BlockPos pos, BlockState state, BioMelonGeneratorBlockEntity be) {
        if (!(level instanceof ServerLevel serverLevel)) {
            return;
        }

        boolean wasFueled = be.burnTicks > 0;
        int genRate = wasFueled ? ACTIVE_FE_PER_TICK : PASSIVE_FE_PER_TICK;
        if (wasFueled) {
            be.burnTicks--;
            if (serverLevel.getGameTime() % 20L == 0L) {
                serverLevel.sendParticles(
                        ParticleTypes.COMPOSTER,
                        pos.getX() + 0.5, pos.getY() + 1.15, pos.getZ() + 0.5,
                        2, 0.22, 0.12, 0.22, 0.01
                );
            }
        }

        boolean dirty = wasFueled;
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

        boolean nowFueled = be.burnTicks > 0;
        if (wasFueled != nowFueled) {
            be.syncedFueled = nowFueled;
            dirty = true;
            serverLevel.sendBlockUpdated(pos, state, state, Block.UPDATE_CLIENTS);
        }

        if (dirty) {
            be.setChanged();
        }
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        tag.putInt("Energy", energy);
        tag.putInt("BurnTicks", burnTicks);
        tag.putBoolean("Fueled", burnTicks > 0);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        energy = Math.max(0, Math.min(CAPACITY, tag.getInt("Energy")));
        burnTicks = Math.max(0, Math.min(MAX_BURN_TICKS, tag.getInt("BurnTicks")));
        syncedFueled = tag.getBoolean("Fueled") || burnTicks > 0;
    }

    @Override
    public CompoundTag getUpdateTag(HolderLookup.Provider registries) {
        CompoundTag tag = new CompoundTag();
        tag.putBoolean("Fueled", burnTicks > 0);
        return tag;
    }

    @Override
    public Packet<ClientGamePacketListener> getUpdatePacket() {
        return ClientboundBlockEntityDataPacket.create(this);
    }
}

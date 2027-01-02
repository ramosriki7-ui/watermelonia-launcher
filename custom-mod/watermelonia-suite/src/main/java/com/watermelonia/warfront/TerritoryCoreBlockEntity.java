package com.watermelonia.warfront;

import net.minecraft.core.BlockPos;
import net.minecraft.core.HolderLookup;
import net.minecraft.core.registries.BuiltInRegistries;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.nbt.ListTag;
import net.minecraft.nbt.NbtUtils;
import net.minecraft.nbt.Tag;
import net.minecraft.network.protocol.Packet;
import net.minecraft.network.protocol.game.ClientGamePacketListener;
import net.minecraft.network.protocol.game.ClientboundBlockEntityDataPacket;
import net.minecraft.server.level.ServerLevel;
import net.minecraft.server.level.ServerPlayer;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.level.Level;
import net.minecraft.world.level.block.entity.BlockEntity;
import net.minecraft.world.level.block.state.BlockState;
import org.jetbrains.annotations.Nullable;

import java.util.HashSet;
import java.util.Set;
import java.util.UUID;

/**
 * State of one claim: owner, trusted members, health, upkeep stock and decay.
 */
public class TerritoryCoreBlockEntity extends BlockEntity {
    @Nullable
    private UUID owner;
    private String ownerName = "";
    private final Set<UUID> trusted = new HashSet<>();
    private int health = 0;
    private int upkeepUnits = 0;
    private long lastUpkeepTick = 0L;
    private long decayStartTick = -1L;
    private long lastDamageTick = 0L;
    private int checkCounter = 0;
    @Nullable
    private BlockPos lastIndexedCenter;
    private int lastIndexedRadius = 0;

    public TerritoryCoreBlockEntity(BlockPos pos, BlockState state) {
        super(WarfrontRegistry.TERRITORY_CORE_BE.get(), pos, state);
    }

    // ---- basic queries ----

    public int getTier() {
        return getBlockState().getBlock() instanceof TerritoryCoreBlock block ? block.getTier() : 1;
    }

    private int idx() {
        return Math.min(3, Math.max(0, getTier() - 1));
    }

    public boolean isMobile() {
        return level != null && com.watermelonia.warfront.compat.SableBridge.isOnShip(level, worldPosition);
    }

    public BlockPos getEffectiveWorldPos() {
        return level != null ? com.watermelonia.warfront.compat.SableBridge.toWorldPos(level, worldPosition) : worldPosition;
    }

    @Nullable
    BlockPos getLastIndexedCenter() {
        return lastIndexedCenter;
    }

    int getLastIndexedRadius() {
        return lastIndexedRadius;
    }

    void markIndexedAt(BlockPos center, int radius) {
        this.lastIndexedCenter = center;
        this.lastIndexedRadius = radius;
    }

    public int getRadius() {
        return isMobile() ? WarfrontConfig.SHIP_RADIUS[idx()] : WarfrontConfig.RADIUS[idx()];
    }

    public int getMaxHealth() {
        return WarfrontConfig.MAX_HEALTH[idx()];
    }

    public int getDailyCost() {
        return WarfrontConfig.DAILY_COST[idx()];
    }

    public int getHealth() {
        return health;
    }

    public int getUpkeepUnits() {
        return upkeepUnits;
    }

    public String getOwnerName() {
        return ownerName;
    }

    @Nullable
    public UUID getOwner() {
        return owner;
    }

    public boolean isActive() {
        return owner != null;
    }

    public boolean isDecaying() {
        return decayStartTick >= 0L;
    }

    public boolean isBreached() {
        return isActive() && health <= getMaxHealth() * WarfrontConfig.BREACH_FRACTION;
    }

    public boolean covers(BlockPos p) {
        BlockPos c = getEffectiveWorldPos();
        int r = getRadius();
        return Math.abs(p.getX() - c.getX()) <= r && Math.abs(p.getZ() - c.getZ()) <= r;
    }

    public boolean isMember(UUID id) {
        return owner != null && (owner.equals(id) || trusted.contains(id));
    }

    /** Whether this player may build, break and open containers inside the claim. */
    public boolean canModify(Player player) {
        if (!isActive() || isBreached() || isMember(player.getUUID())) {
            return true;
        }
        return player.isCreative() && player.hasPermissions(2);
    }

    public Set<UUID> getTrusted() {
        return trusted;
    }

    public int daysOfUpkeepLeft() {
        return getDailyCost() <= 0 ? 0 : upkeepUnits / getDailyCost();
    }

    // ---- mutations ----

    public void claimBy(Player player) {
        this.owner = player.getUUID();
        this.ownerName = player.getGameProfile().getName();
        this.health = getMaxHealth();
        this.upkeepUnits = 0;
        this.decayStartTick = -1L;
        if (level != null) {
            this.lastUpkeepTick = level.getGameTime();
            this.lastDamageTick = level.getGameTime();
        }
        syncChanged();
    }

    public void release() {
        this.owner = null;
        this.ownerName = "";
        this.trusted.clear();
        this.decayStartTick = -1L;
        syncChanged();
    }

    public boolean trust(UUID id) {
        boolean added = trusted.add(id);
        if (added) {
            setChanged();
        }
        return added;
    }

    public boolean untrust(UUID id) {
        boolean removed = trusted.remove(id);
        if (removed) {
            setChanged();
        }
        return removed;
    }

    /** How many items of this stack the core would accept as upkeep right now (modifies nothing). */
    public int upkeepAccepted(ItemStack stack) {
        if (stack.isEmpty() || !isActive()) {
            return 0;
        }
        int value = WarfrontConfig.upkeepValue(BuiltInRegistries.ITEM.getKey(stack.getItem()).toString());
        if (value <= 0) {
            return 0;
        }
        int room = getDailyCost() * WarfrontConfig.MAX_STORED_DAYS - upkeepUnits;
        return Math.max(0, Math.min(stack.getCount(), room / value));
    }

    private final net.neoforged.neoforge.items.IItemHandler upkeepHandler = new net.neoforged.neoforge.items.IItemHandler() {
        @Override
        public int getSlots() {
            return 1;
        }

        @Override
        public ItemStack getStackInSlot(int slot) {
            return ItemStack.EMPTY;
        }

        @Override
        public ItemStack insertItem(int slot, ItemStack stack, boolean simulate) {
            int canTake = upkeepAccepted(stack);
            if (canTake <= 0) {
                return stack;
            }
            ItemStack remainder = stack.copy();
            remainder.shrink(canTake);
            if (!simulate) {
                ItemStack taken = stack.copy();
                taken.setCount(canTake);
                addUpkeep(taken);
            }
            return remainder;
        }

        @Override
        public ItemStack extractItem(int slot, int amount, boolean simulate) {
            return ItemStack.EMPTY;
        }

        @Override
        public int getSlotLimit(int slot) {
            return 64;
        }

        @Override
        public boolean isItemValid(int slot, ItemStack stack) {
            return WarfrontConfig.upkeepValue(BuiltInRegistries.ITEM.getKey(stack.getItem()).toString()) > 0;
        }
    };

    /** Item handler for hoppers, Create belts, AE2 buses, Tom's Storage etc. Accepts upkeep items only. */
    public net.neoforged.neoforge.items.IItemHandler getUpkeepHandler() {
        return upkeepHandler;
    }

    /** Consumes payment items from the stack; returns how many items were used. */
    public int addUpkeep(ItemStack stack) {
        int canTake = upkeepAccepted(stack);
        if (canTake <= 0) {
            return 0;
        }
        int value = WarfrontConfig.upkeepValue(BuiltInRegistries.ITEM.getKey(stack.getItem()).toString());
        stack.shrink(canTake);
        upkeepUnits += canTake * value;
        if (isDecaying() && upkeepUnits >= getDailyCost()) {
            upkeepUnits -= getDailyCost();
            decayStartTick = -1L;
            if (level != null) {
                lastUpkeepTick = level.getGameTime();
            }
        }
        syncChanged();
        return canTake;
    }

    /** Applies charge damage. Returns the damage actually dealt. */
    public int damage(ServerLevel serverLevel, int amount, int chargeTier) {
        if (!isActive()) {
            return 0;
        }
        double mult = chargeTier < getTier() ? WarfrontConfig.LOW_TIER_DAMAGE_MULT : 1.0;
        if (!anyMemberOnline(serverLevel)) {
            mult *= WarfrontConfig.OFFLINE_DAMAGE_MULT;
        }
        int dealt = Math.max(1, (int) Math.round(amount * mult));
        health = Math.max(0, health - dealt);
        lastDamageTick = serverLevel.getGameTime();
        if (health <= 0) {
            collapse(serverLevel);
        } else {
            syncChanged();
        }
        return dealt;
    }

    private void collapse(ServerLevel serverLevel) {
        release();
        serverLevel.destroyBlock(getBlockPos(), true);
    }

    public boolean anyMemberOnline(ServerLevel serverLevel) {
        if (owner == null || serverLevel.getServer() == null) {
            return false;
        }
        if (serverLevel.getServer().getPlayerList().getPlayer(owner) != null) {
            return true;
        }
        for (UUID id : trusted) {
            if (serverLevel.getServer().getPlayerList().getPlayer(id) != null) {
                return true;
            }
        }
        return false;
    }

    // ---- ticking ----

    public static void serverTick(Level level, BlockPos pos, BlockState state, TerritoryCoreBlockEntity core) {
        if (!(level instanceof ServerLevel serverLevel) || !core.isActive()) {
            return;
        }
        if (++core.checkCounter < 20) {
            return;
        }
        core.checkCounter = 0;
        // Mobile flying ship core: re-index ONLY when crossing a chunk boundary (zero idle overhead)
        BlockPos worldNow = core.getEffectiveWorldPos();
        BlockPos prev = core.lastIndexedCenter;
        if (prev == null || (worldNow.getX() >> 4) != (prev.getX() >> 4) || (worldNow.getZ() >> 4) != (prev.getZ() >> 4)) {
            TerritoryManager.reindex(serverLevel, core, worldNow);
        }
        long now = serverLevel.getGameTime();
        boolean changed = false;

        int cost = core.getDailyCost();
        if (core.isDecaying()) {
            if (core.upkeepUnits >= cost) {
                core.upkeepUnits -= cost;
                core.decayStartTick = -1L;
                core.lastUpkeepTick = now;
                changed = true;
            } else {
                long elapsed = now - core.decayStartTick;
                if (elapsed >= WarfrontConfig.DECAY_GRACE_TICKS) {
                    core.release();
                    return;
                }
                int allowed = (int) (core.getMaxHealth() * (1.0 - (double) elapsed / WarfrontConfig.DECAY_GRACE_TICKS));
                if (core.health > allowed) {
                    core.health = Math.max(1, allowed);
                    changed = true;
                }
            }
        } else {
            long days = (now - core.lastUpkeepTick) / WarfrontConfig.DAY_TICKS;
            for (long i = 0; i < days; i++) {
                if (core.upkeepUnits >= cost) {
                    core.upkeepUnits -= cost;
                    core.lastUpkeepTick += WarfrontConfig.DAY_TICKS;
                    changed = true;
                } else {
                    core.decayStartTick = core.lastUpkeepTick + WarfrontConfig.DAY_TICKS;
                    core.lastUpkeepTick = now;
                    changed = true;
                    break;
                }
            }
            if (!core.isDecaying() && core.health < core.getMaxHealth()
                    && now - core.lastDamageTick > WarfrontConfig.REGEN_IDLE_TICKS) {
                core.health = Math.min(core.getMaxHealth(), core.health + Math.max(1, core.getMaxHealth() / 200));
                changed = true;
            }
        }
        if (changed) {
            core.syncChanged();
        }
    }

    private void syncChanged() {
        setChanged();
        if (level != null && !level.isClientSide()) {
            level.sendBlockUpdated(worldPosition, getBlockState(), getBlockState(), 3);
        }
    }

    // ---- lifecycle & persistence ----

    @Override
    public void onLoad() {
        super.onLoad();
        if (level != null && !level.isClientSide()) {
            TerritoryManager.register(level, this);
        }
    }

    @Override
    public void setRemoved() {
        if (level != null && !level.isClientSide()) {
            TerritoryManager.unregister(level, this);
        }
        super.setRemoved();
    }

    @Override
    protected void saveAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.saveAdditional(tag, registries);
        if (owner != null) {
            tag.putUUID("Owner", owner);
        }
        tag.putString("OwnerName", ownerName);
        ListTag list = new ListTag();
        for (UUID id : trusted) {
            list.add(NbtUtils.createUUID(id));
        }
        tag.put("Trusted", list);
        tag.putInt("Health", health);
        tag.putInt("Upkeep", upkeepUnits);
        tag.putLong("LastUpkeep", lastUpkeepTick);
        tag.putLong("DecayStart", decayStartTick);
        tag.putLong("LastDamage", lastDamageTick);
    }

    @Override
    protected void loadAdditional(CompoundTag tag, HolderLookup.Provider registries) {
        super.loadAdditional(tag, registries);
        owner = tag.hasUUID("Owner") ? tag.getUUID("Owner") : null;
        ownerName = tag.getString("OwnerName");
        trusted.clear();
        for (Tag t : tag.getList("Trusted", Tag.TAG_INT_ARRAY)) {
            trusted.add(NbtUtils.loadUUID(t));
        }
        health = tag.getInt("Health");
        upkeepUnits = tag.getInt("Upkeep");
        lastUpkeepTick = tag.getLong("LastUpkeep");
        decayStartTick = tag.contains("DecayStart") ? tag.getLong("DecayStart") : -1L;
        lastDamageTick = tag.getLong("LastDamage");
    }

    @Override
    public CompoundTag getUpdateTag(HolderLookup.Provider registries) {
        return saveWithoutMetadata(registries);
    }

    @Nullable
    @Override
    public Packet<ClientGamePacketListener> getUpdatePacket() {
        return ClientboundBlockEntityDataPacket.create(this);
    }
}

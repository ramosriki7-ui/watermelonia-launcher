package com.watermelonia.quests;

import net.minecraft.core.registries.BuiltInRegistries;
import net.minecraft.nbt.CompoundTag;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.server.MinecraftServer;
import net.minecraft.server.level.ServerPlayer;
import net.minecraft.world.entity.Entity;
import net.minecraft.world.entity.player.Inventory;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.Items;
import net.minecraft.world.scores.Objective;
import net.minecraft.world.scores.ReadOnlyScoreInfo;
import net.minecraft.world.scores.Scoreboard;
import net.neoforged.neoforge.items.ItemHandlerHelper;

import java.lang.reflect.Method;
import java.util.List;
import java.util.Optional;

/**
 * Shared 8-Chapter v4.0 Campaign specification and server/client requirement verification.
 * Synced 1:1 with 05_spawn_quests.js and modpack/config/ftbquests/.
 */
public final class QuestChapters {
    public static final String CLAIMED_KEY_PREFIX = "wm_q_claimed_";
    public static final String CODEX_GIFTED_KEY = "wm_codex_gifted";
    public static final String AIRSHIPS_KEY = "wm_airships_commissioned";
    public static final String RANGE_SCORE_OBJECTIVE = "wm_range_score";

    private QuestChapters() {
    }

    public enum SpecialCheck {
        NONE,
        RANGE_SCORE_100,
        AIRSHIP_COMMISSIONED
    }

    public record ItemCandidate(String itemId, int requiredCount) {
    }

    public record RowProgress(boolean met, int current, int target, String counterText) {
    }

    public record RequirementRow(String label, List<ItemCandidate> alternatives, SpecialCheck specialCheck) {
        public static RequirementRow item(String label, String itemId, int count) {
            return new RequirementRow(label, List.of(new ItemCandidate(itemId, count)), SpecialCheck.NONE);
        }

        public static RequirementRow anyOf(String label, List<ItemCandidate> alternatives) {
            return new RequirementRow(label, alternatives, SpecialCheck.NONE);
        }

        public static RequirementRow anyOrSpecial(String label, List<ItemCandidate> alternatives, SpecialCheck special) {
            return new RequirementRow(label, alternatives, special);
        }

        public ItemStack resolveDisplayStack() {
            for (ItemCandidate cand : alternatives) {
                Optional<Item> itemOpt = lookupItem(cand.itemId());
                if (itemOpt.isPresent() && itemOpt.get() != Items.AIR) {
                    return new ItemStack(itemOpt.get(), 1);
                }
            }
            return new ItemStack(Items.COMPASS, 1);
        }

        public RowProgress evaluate(Player player, int rangeScore, int airshipsCommissioned) {
            if (specialCheck == SpecialCheck.RANGE_SCORE_100 && rangeScore >= 100) {
                return new RowProgress(true, rangeScore, 100, "Range " + rangeScore + "/100");
            }
            if (specialCheck == SpecialCheck.AIRSHIP_COMMISSIONED && airshipsCommissioned >= 1) {
                return new RowProgress(true, airshipsCommissioned, 1, "Fleet " + airshipsCommissioned + "/1");
            }

            int bestCurrent = 0;
            int bestTarget = alternatives.isEmpty() ? 1 : alternatives.get(0).requiredCount();
            double bestRatio = -1.0D;

            for (ItemCandidate cand : alternatives) {
                Optional<Item> itemOpt = lookupItem(cand.itemId());
                if (itemOpt.isEmpty() || itemOpt.get() == Items.AIR) {
                    continue;
                }
                int count = countInInventory(player, itemOpt.get());
                int req = Math.max(1, cand.requiredCount());
                if (count >= req) {
                    return new RowProgress(true, count, req, count + " / " + req);
                }
                double ratio = (double) count / (double) req;
                if (ratio > bestRatio) {
                    bestRatio = ratio;
                    bestCurrent = count;
                    bestTarget = req;
                }
            }

            if (bestCurrent == 0 && specialCheck == SpecialCheck.RANGE_SCORE_100 && rangeScore > 0) {
                return new RowProgress(false, rangeScore, 100, "Range " + rangeScore + "/100");
            }

            return new RowProgress(false, bestCurrent, bestTarget, bestCurrent + " / " + bestTarget);
        }
    }

    public record RewardEntry(String itemId, int count, String label) {
        public ItemStack resolveDisplayStack() {
            Optional<Item> itemOpt = lookupItem(itemId);
            Item item = itemOpt.filter(i -> i != Items.AIR).orElse(Items.DIAMOND);
            int displayCount = Math.max(1, Math.min(64, count));
            return new ItemStack(item, displayCount);
        }
    }

    public record ChapterDef(
            int id,
            String roman,
            String shortTitle,
            String fullTitle,
            String tierBadge,
            String loreBlurb,
            String synergyTip,
            List<RequirementRow> requirements,
            List<RewardEntry> rewards
    ) {
    }

    public static final List<ChapterDef> ALL = List.of(
            new ChapterDef(
                    1,
                    "Ch. I",
                    "Iron Footing",
                    "Chapter I: Arrival & Iron Footing",
                    "T1 RIND",
                    "Establish your foothold inside the Alpine Citadel. Raid instanced Lootr caches across the base, smelt iron reserves, and press your first Rind Plates.",
                    "Tip: Combine 2x Melon Slices + 2x Iron Ingots for 4x Rind Plates, and craft a Sophisticated Backpack ([B] key) early so vault runs never clog your slots.",
                    List.of(
                            RequirementRow.anyOf("32x Iron Ingots (or 64x Raw Iron)", List.of(
                                    new ItemCandidate("minecraft:iron_ingot", 32),
                                    new ItemCandidate("minecraft:raw_iron", 64)
                            )),
                            RequirementRow.item("4x Rind Plates", "watermelonia_machines:rind_plate", 4),
                            RequirementRow.anyOf("1x Sophisticated Backpack", List.of(
                                    new ItemCandidate("sophisticatedbackpacks:backpack", 1),
                                    new ItemCandidate("sophisticatedbackpacks:copper_backpack", 1),
                                    new ItemCandidate("sophisticatedbackpacks:iron_backpack", 1),
                                    new ItemCandidate("sophisticatedbackpacks:gold_backpack", 1),
                                    new ItemCandidate("sophisticatedbackpacks:diamond_backpack", 1),
                                    new ItemCandidate("sophisticatedbackpacks:netherite_backpack", 1)
                            ))
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 4, "4x Diamonds"),
                            new RewardEntry("minecraft:iron_block", 4, "4x Iron Blocks"),
                            new RewardEntry("minecraft:cooked_beef", 16, "16x Steak Rations")
                    )
            ),
            new ChapterDef(
                    2,
                    "Ch. II",
                    "Bio-Factory",
                    "Chapter II: Courtyard Bio-Factory & Elevator",
                    "T1 RIND",
                    "Spin up your Courtyard bio-refinery and restore vertical transit by wiring Forge Energy into the 4-floor Create Tower Elevator.",
                    "Tip: Right-click the Melon Juicer with whole Melons (1 Melon -> 5 Melon Essence!) and feed the Bio-Melon Generator (320 FE/t active) wired to (11, 128, -8).",
                    List.of(
                            RequirementRow.item("1x Melon Juicer", "watermelonia_machines:melon_juicer", 1),
                            RequirementRow.item("1x Bio-Melon Generator (320 FE/t)", "watermelonia_machines:bio_melon_generator", 1),
                            RequirementRow.anyOf("1x FE Connector / Starter Motor / Cable", List.of(
                                    new ItemCandidate("createaddition:connector", 1),
                                    new ItemCandidate("createaddition:large_connector", 1),
                                    new ItemCandidate("createaddition:copper_spool", 1),
                                    new ItemCandidate("create_better_motors:starter_motor", 1),
                                    new ItemCandidate("mekanism:basic_universal_cable", 1)
                            ))
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 6, "6x Diamonds"),
                            new RewardEntry("createaddition:large_connector", 4, "4x Large Connectors"),
                            new RewardEntry("createaddition:gold_spool", 2, "2x Gold Spools"),
                            new RewardEntry("watermelonia_agriculture:growth_accelerator_block", 2, "2x Growth Accelerators")
                    )
            ),
            new ChapterDef(
                    3,
                    "Ch. III",
                    "Melon-Diesel",
                    "Chapter III: Melon-Diesel Refinery & Motors",
                    "T2 ALLOY",
                    "Transition from hand-crafting to industrial kinetic refining. Brew Melon Alloy in heated basins and distill bio-ethanol to drive heavy diesel torque.",
                    "Tip: Create Heated Mixing (Iron + Brass + Melon Essence) yields a 3x Melon Alloy Ingot bonus! Pair Refined Melon Ethanol with Diesel Engines or Hardened Motors.",
                    List.of(
                            RequirementRow.item("8x Melon Alloy Ingots", "watermelonia_machines:melon_alloy_ingot", 8),
                            RequirementRow.item("8x Refined Melon Ethanol", "watermelonia_logistics:refined_melon_ethanol", 8),
                            RequirementRow.anyOf("1x Diesel Engine / Hardened Motor", List.of(
                                    new ItemCandidate("createdieselgenerators:diesel_engine", 1),
                                    new ItemCandidate("createdieselgenerators:large_diesel_engine", 1),
                                    new ItemCandidate("createdieselgenerators:huge_diesel_engine", 1),
                                    new ItemCandidate("create_better_motors:hardened_motor", 1),
                                    new ItemCandidate("mekanismdieselgenerators:engine_casing", 1),
                                    new ItemCandidate("mekanism:steel_casing", 4)
                            ))
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 8, "8x Diamonds"),
                            new RewardEntry("watermelonia_machines:tier_alloy_upgrade", 1, "1x T2 Alloy Upgrade"),
                            new RewardEntry("watermelonia_machines:juice_cell", 4, "4x Juice Cells")
                    )
            ),
            new ChapterDef(
                    4,
                    "Ch. IV",
                    "Armory & Range",
                    "Chapter IV: Rind Armory & Point Blank Range",
                    "T2 ALLOY",
                    "Kit up for deep vault breaches and perimeter defense. Forge 3D Rind Exosuit plating, calibrate thermal optics, and test live firepower downrange.",
                    "Tip: Print custom firearms at a Vic's Point Blank Printer with 24x batch ammo recipes, or score 100+ points at the SW Shooting Range!",
                    List.of(
                            RequirementRow.anyOf("1x 3D Rind Exosuit Armor Piece", List.of(
                                    new ItemCandidate("watermelonia:rind_armor_chestplate", 1),
                                    new ItemCandidate("watermelonia:rind_armor_helmet", 1),
                                    new ItemCandidate("watermelonia:rind_armor_leggings", 1),
                                    new ItemCandidate("watermelonia:rind_armor_boots", 1)
                            )),
                            RequirementRow.item("1x Juice Thermal Scope", "watermelonia_arsenal:juice_thermal_scope", 1),
                            RequirementRow.anyOrSpecial("Point Blank Weapon/Printer OR Range 100+", List.of(
                                    new ItemCandidate("pointblank:seed_spitter_smg", 1),
                                    new ItemCandidate("watermelonia:seed_spitter_smg", 1),
                                    new ItemCandidate("pointblank:melon_cannon", 1),
                                    new ItemCandidate("watermelonia:melon_cannon", 1),
                                    new ItemCandidate("pointblank:obsidian_rail", 1),
                                    new ItemCandidate("watermelonia:obsidian_rail", 1),
                                    new ItemCandidate("pointblank:printer", 1)
                            ), SpecialCheck.RANGE_SCORE_100)
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 10, "10x Diamonds"),
                            new RewardEntry("watermelonia_arsenal:seed_forged_ap_rounds", 24, "24x Seed-Forged AP Rounds"),
                            new RewardEntry("watermelonia_arsenal:adrenaline_injector", 4, "4x Adrenaline Injectors")
                    )
            ),
            new ChapterDef(
                    5,
                    "Ch. V",
                    "Sky-Fleet Hangar",
                    "Chapter V: Sky-Fleet Hangar & Highway",
                    "T2-T3 FLEET",
                    "Connect your Courtyard Factory to the skies. Pave high-speed arterial highways, light up a cushioned landing pad, and fund your MelonOps fleet.",
                    "Tip: Compressed Rind Asphalt grants Speed II, Sky-Dock Beacons project a Slow Falling landing cushion, and MelonOps at SE Hangar (18.5, 121, 32.5) commissions ships for 36-144 Diamonds!",
                    List.of(
                            RequirementRow.item("32x Compressed Rind Asphalt", "watermelonia_logistics:compressed_rind_asphalt", 32),
                            RequirementRow.item("1x Sky-Dock Beacon", "watermelonia_aviation:sky_dock_beacon", 1),
                            RequirementRow.anyOrSpecial("4x Diamond Blocks (36 Diamonds) OR Fleet Ship", List.of(
                                    new ItemCandidate("minecraft:diamond_block", 4),
                                    new ItemCandidate("minecraft:diamond", 36)
                            ), SpecialCheck.AIRSHIP_COMMISSIONED)
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 12, "12x Diamonds"),
                            new RewardEntry("create:super_glue", 2, "2x Super Glue"),
                            new RewardEntry("watermelonia_aviation:aero_fuel_canister", 4, "4x Aero Fuel Canisters")
                    )
            ),
            new ChapterDef(
                    6,
                    "Ch. VI",
                    "Garrison & CBC",
                    "Chapter VI: Automated Garrison & Big Cannons",
                    "T3 SEED-FORGED",
                    "Turn your outpost into a living fortress. Unlock Tier 3 Seed-Forged circuitry to field autonomous LOS sentry turrets, self-healing beacons, and siege artillery.",
                    "Tip: Sentry Frames auto-fire at hostiles within 16 blocks every 20 ticks while Repair Beacon Cores mend nearby armor durability every 40 ticks!",
                    List.of(
                            RequirementRow.item("1x T3 Seed-Forged Upgrade", "watermelonia_machines:tier_seed_forged_upgrade", 1),
                            RequirementRow.anyOf("2x Sentry Frames (or 1x Seed Turret)", List.of(
                                    new ItemCandidate("watermelonia_defense:sentry_frame", 2),
                                    new ItemCandidate("watermelonia:seed_turret", 1)
                            )),
                            RequirementRow.anyOf("1x Repair Beacon Core", List.of(
                                    new ItemCandidate("watermelonia_defense:repair_beacon_core", 1),
                                    new ItemCandidate("watermelonia:auto_repair_beacon", 1)
                            )),
                            RequirementRow.anyOf("1x CBC Cannon Mount / Shield Projector", List.of(
                                    new ItemCandidate("createbigcannons:cannon_mount", 1),
                                    new ItemCandidate("createbigcannons:fixed_cannon_mount", 1),
                                    new ItemCandidate("shieldgrid:shield_projector", 1),
                                    new ItemCandidate("createbigcannons:powder_charge", 4)
                            ))
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 16, "16x Diamonds"),
                            new RewardEntry("watermelonia_defense:bunker_blast_plate", 16, "16x Bunker Blast Plates"),
                            new RewardEntry("createbigcannons:he_shell", 4, "4x CBC HE Shells")
                    )
            ),
            new ChapterDef(
                    7,
                    "Ch. VII",
                    "Vault Relics",
                    "Chapter VII: Deep Vault Relics & Diamond Botany",
                    "T3 VAULTS",
                    "Venture beyond the perimeter into Alpine Seed Vaults and outer Lootr dungeons to recover un-craftable Frontier relics and break open endgame botany.",
                    "Tip: Sovereign Melon Geodes cannot be crafted — loot one from outer Lootr vaults using a Seed-Forged Keycard to craft the gated Diamond Melon Seed!",
                    List.of(
                            RequirementRow.item("1x Seed-Forged Keycard", "watermelonia_frontier:seed_forged_keycard", 1),
                            RequirementRow.anyOf("1x Sovereign Melon Geode (Vault Relic)", List.of(
                                    new ItemCandidate("watermelonia_frontier:sovereign_melon_geode", 1),
                                    new ItemCandidate("watermelonia_frontier:ancient_juice_chalice", 1),
                                    new ItemCandidate("watermelonia_frontier:rind_titan_trophy", 1)
                            )),
                            RequirementRow.item("1x Diamond Melon Seed", "watermelonia_agriculture:diamond_melon_seed", 1)
                    ),
                    List.of(
                            new RewardEntry("minecraft:diamond", 24, "24x Diamonds"),
                            new RewardEntry("watermelonia_citadel:seed_forged_omnipouch", 1, "1x Seed-Forged Omnipouch"),
                            new RewardEntry("watermelonia_citadel:rind_vending_kiosk", 1, "1x Rind Vending Kiosk")
                    )
            ),
            new ChapterDef(
                    8,
                    "Ch. VIII",
                    "Space & Reactor",
                    "Chapter VIII: Northstar Space & Sovereign Reactor",
                    "T4 SOVEREIGN",
                    "Launch off-world to the Moon and Mars aboard Northstar spacecraft, refine extraterrestrial alloys, and ignite the Sovereign Juice Reactor core.",
                    "Tip: Mine Moon Lunar Sapphire + Mars Martian Steel for T4 Sovereign Upgrade, and place a Cryo-Juice Radiator beside your Sovereign Juice Reactor to double output from 12,000 -> 24,000 FE/t!",
                    List.of(
                            RequirementRow.item("1x T4 Sovereign Upgrade", "watermelonia_machines:tier_sovereign_upgrade", 1),
                            RequirementRow.item("1x Cryo-Juice Radiator", "watermelonia_industry:cryo_juice_radiator", 1),
                            RequirementRow.item("1x Sovereign Juice Reactor (24k FE/t)", "watermelonia_industry:sovereign_juice_reactor", 1)
                    ),
                    List.of(
                            new RewardEntry("create_better_motors:nitro_motor", 1, "1x T4 Nitro Motor"),
                            new RewardEntry("minecraft:diamond_block", 8, "8x Diamond Blocks"),
                            new RewardEntry("watermelonia_citadel:hall_trophy_plaque", 1, "1x Hall Trophy Plaque")
                    )
            )
    );

    public static Optional<ChapterDef> byId(int id) {
        for (ChapterDef ch : ALL) {
            if (ch.id() == id) {
                return Optional.of(ch);
            }
        }
        return Optional.empty();
    }

    public static Optional<Item> lookupItem(String itemId) {
        ResourceLocation rl = ResourceLocation.tryParse(itemId);
        if (rl == null) {
            return Optional.empty();
        }
        return BuiltInRegistries.ITEM.getOptional(rl);
    }

    public static int countInInventory(Player player, Item target) {
        if (player == null || target == null || target == Items.AIR) {
            return 0;
        }
        Inventory inv = player.getInventory();
        int total = 0;
        for (int i = 0; i < inv.getContainerSize(); i++) {
            ItemStack stack = inv.getItem(i);
            if (!stack.isEmpty() && stack.is(target)) {
                total += stack.getCount();
            }
        }
        return total;
    }

    private static volatile boolean kjsMethodChecked = false;
    private static volatile Method kjsPersistentDataMethod = null;

    /**
     * Bridges KubeJS's EntityMixin `kjs$getPersistentData` (`KubeJSPersistentData` NBT tag)
     * alongside NeoForge's `player.getPersistentData()` (`NeoForgeData`) so `/wmquest`,
     * `wm_airships_commissioned`, `wm_codex_gifted`, and `QuestCodexScreen` share 100% state
     * with zero double-claims or double-gifts.
     */
    public static CompoundTag getKubeJsPersistentData(Player player) {
        if (player == null) {
            return null;
        }
        if (!kjsMethodChecked) {
            try {
                kjsPersistentDataMethod = Entity.class.getMethod("kjs$getPersistentData");
            } catch (NoSuchMethodException ignored) {
                kjsPersistentDataMethod = null;
            }
            kjsMethodChecked = true;
        }
        Method m = kjsPersistentDataMethod;
        if (m == null) {
            return null;
        }
        try {
            Object res = m.invoke(player);
            if (res instanceof CompoundTag tag) {
                return tag;
            }
        } catch (ReflectiveOperationException ignored) {
        }
        return null;
    }

    public static boolean isClaimed(Player player, int chapterId) {
        String key = CLAIMED_KEY_PREFIX + chapterId;
        boolean neo = player.getPersistentData().getBoolean(key);
        CompoundTag kjs = getKubeJsPersistentData(player);
        boolean kjsVal = kjs != null && kjs.getBoolean(key);
        if (neo || kjsVal) {
            if (!neo) {
                player.getPersistentData().putBoolean(key, true);
            }
            if (kjs != null && !kjsVal) {
                kjs.putBoolean(key, true);
            }
            return true;
        }
        return false;
    }

    public static void markClaimed(Player player, int chapterId) {
        String key = CLAIMED_KEY_PREFIX + chapterId;
        player.getPersistentData().putBoolean(key, true);
        CompoundTag kjs = getKubeJsPersistentData(player);
        if (kjs != null) {
            kjs.putBoolean(key, true);
        }
    }

    public static boolean isCodexGifted(Player player) {
        if (player.getPersistentData().getBoolean(CODEX_GIFTED_KEY)) {
            return true;
        }
        CompoundTag kjs = getKubeJsPersistentData(player);
        return kjs != null && kjs.getBoolean(CODEX_GIFTED_KEY);
    }

    public static void markCodexGifted(Player player) {
        player.getPersistentData().putBoolean(CODEX_GIFTED_KEY, true);
        CompoundTag kjs = getKubeJsPersistentData(player);
        if (kjs != null) {
            kjs.putBoolean(CODEX_GIFTED_KEY, true);
        }
    }

    public static int computeClaimedBitmask(Player player) {
        int mask = 0;
        for (ChapterDef ch : ALL) {
            if (isClaimed(player, ch.id())) {
                mask |= (1 << (ch.id() - 1));
            }
        }
        return mask;
    }

    public static int readServerRangeScore(ServerPlayer player) {
        MinecraftServer server = player.getServer();
        if (server == null) {
            return 0;
        }
        Scoreboard sb = server.getScoreboard();
        Objective obj = sb.getObjective(RANGE_SCORE_OBJECTIVE);
        if (obj == null) {
            return 0;
        }
        ReadOnlyScoreInfo info = sb.getPlayerScoreInfo(player, obj);
        return info != null ? Math.max(0, info.value()) : 0;
    }

    public static int readAirshipsCommissioned(Player player) {
        int neo = player.getPersistentData().getInt(AIRSHIPS_KEY);
        CompoundTag kjs = getKubeJsPersistentData(player);
        int kjsVal = kjs != null ? kjs.getInt(AIRSHIPS_KEY) : 0;
        return Math.max(0, Math.max(neo, kjsVal));
    }

    public static boolean areAllRequirementsMet(Player player, ChapterDef chapter, int rangeScore, int airshipsCommissioned) {
        for (RequirementRow row : chapter.requirements()) {
            if (!row.evaluate(player, rangeScore, airshipsCommissioned).met()) {
                return false;
            }
        }
        return true;
    }

    public static void grantRewards(ServerPlayer player, ChapterDef chapter) {
        for (RewardEntry reward : chapter.rewards()) {
            Optional<Item> itemOpt = lookupItem(reward.itemId());
            if (itemOpt.isEmpty() || itemOpt.get() == Items.AIR) {
                WatermeloniaQuests.LOGGER.warn("Skipping missing reward item {} in chapter {}", reward.itemId(), chapter.id());
                continue;
            }
            Item item = itemOpt.get();
            int remaining = reward.count();
            int maxStack = Math.max(1, item.getDefaultInstance().getMaxStackSize());
            while (remaining > 0) {
                int batch = Math.min(remaining, maxStack);
                ItemHandlerHelper.giveItemToPlayer(player, new ItemStack(item, batch));
                remaining -= batch;
            }
        }
        player.giveExperiencePoints(60 * chapter.id());
    }
}

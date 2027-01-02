# Watermelonia Mod Suite — Master Identity & Progression Blueprint

Synthesized from the **Watermelonia Progression Architect** + **Critical Modpack Designer (Goldfish Critic)** audits.

## 1. Unique Non-Overlapping Fantasy for All 10 Core Mods
| Mod | Core Fantasy | Signature Gameplay |
| :--- | :--- | :--- |
| **`agriculture`** | *Living Ore-Botany* | Grow vanilla & modded ore melons in vertical `growth_accelerator_block` columns (keep `diamond_melon_seed` late-game gated!). |
| **`machines`** | *Bio-Hydraulic Core* | Primary juice/rind refinery (`melon_juicer`, `rind_smelter`, `hydro_rind_infuser`, `seed_synthesizer`) → 4 shared intermediates + `tier_*_upgrade`. |
| **`industry`** | *Cryo-Magitek Megapower* | Endgame `sovereign_juice_reactor`, `mana_fe_converter`, `cryo_juice_radiator`, `sovereign_nanite_printer` + Northstar space fabrication. |
| **`logistics`** | *Highway & Capsule Transit* | Car-drivable `compressed_rind_asphalt`, `inductive_lane_marker`, `sovereign_transit_arch`, `postal_landing_pad`, `vehicle_capsule`, `astral_juice_octane`. |
| **`aviation`** | *Airship Mooring & Sky-Docking* | `sky_dock_beacon`, `mooring_cleat`, `altitude_thruster`, `melon_propeller`, `sky_chart` tying ground bases to MelonOps ships. |
| **`armory`** | *Bio-Plated Exosuit & Masonry* | Wearable `rind_armor_*` kits & heavy blast walls (`reinforced_rind_wall`, `alloy_bunker_wall`). |
| **`defense`** | *Active Perimeter Overwatch* | **Real** auto-targeting `sentry_frame` + `turret_targeting_chip`, `repair_beacon_core`, `bunker_blast_plate`, `supply_drop_flare`. |
| **`arsenal`** | *Spec-Ops & Juice-Arcana* | `adrenaline_injector`, `cluster_seed_grenade`, `arcane_breacher_charge`, `sovereign_juice_grimoire`, `bounty_board`, `arena_rind_totem`. |
| **`frontier`** | *Rift Cartography & Dungeon Relics* | **Un-craftable dungeon relics** (`sovereign_melon_geode`, `ancient_juice_chalice`, `rind_titan_trophy`), `seed_forged_keycard`, `compass_first_vine`, `juice_grapple_hook`. |
| **`citadel`** | *Snowy City Civic & Social Hub* | `sovereign_town_banner`, `rind_vending_kiosk`, `rind_cask_distiller`, `grand_prix_gate`, `squad_radio`. |

## 2. True T1 → T4 Survival Loop
**Dungeon Lootr (36 base caches + outer vaults)** → **Courtyard Factory** → **MelonOps Hangar Fleet** → **3× Snowy City** → **Northstar Space**
1. **T1 Rind (`tier_rind_upgrade`):** Explore base Lootr caches → craft `rind_plate`, `rind_armor_*`, `bio_melon_generator`, `melon_juicer`, T1 Muscle/Sports Cars (`36–48◆`).
2. **T2 Melon Alloy (`tier_alloy_upgrade`):** Move to **Create Mixing / Mekanism Infusing** → `melon_alloy_ingot` + `juice_cell` → active `sentry_frame`, `repair_beacon_core`, T2 Scout/Fighter Jets (`72–96◆`).
3. **T3 Seed-Forged (`tier_seed_forged_upgrade`):** `seed_circuit` + `frontier` **Seed-Forged Keycard** vaults → `sky_dock_beacon`, `postal_landing_pad`, `citadel` city blocks, T3 Cannon Balloons/Gunships (`128–144◆`).
4. **T4 Sovereign (`tier_sovereign_upgrade`):** **Requires Northstar Moon/Mars ore** + `sovereign_melon_geode` + `liquid_cryo_juice` → `sovereign_juice_reactor`, `astral_juice_octane`, T4 Delta Interceptor / Wedge Cruiser (`216–288◆`).

## 3. Top 5 High-Impact Fixes (Next Recursive Build Cycles)
1. **Wire Real `BlockEntity` Mechanics First:** Make **`sentry_frame`** (scans hostiles, fires seed-bolts, respects `turret_targeting_chip`), **`repair_beacon_core`** (repairs nearby armor/blocks on tick), and **`bio_melon_generator` / `melon_juicer`** actually work — not just pretty props!
2. **Fix the Economy Bypass:** Gate `diamond_melon_seed` behind `sovereign_melon_geode`, and tie **T2–T4 MelonOps commissions** to **Diamonds + `tier_*_upgrade` + fuel**.
3. **Make Relics Truly Found, Not Crafted:** Remove basic crafting recipes for `sovereign_melon_geode`, `ancient_juice_chalice`, and `rind_titan_trophy`; spawn **Alpine Seed Vaults** in the snowy outer ring with Lootr relic chests.
4. **Hook Northstar Space Into T4:** Require **Moon/Mars Northstar ore** inside `tier_sovereign_upgrade` & `sovereign_juice_reactor`.
5. **Deepen Recipes & Quests:** Move T2–T4 intermediates onto **Create Mixing / Sequenced Assembly & Mekanism Infusing**; extend `05_spawn_quests.js` through Ch. VI–VIII (*Frontier Vault → Sovereign Reactor → Northstar Landing*).

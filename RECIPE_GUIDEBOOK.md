# Watermelonia Modded — Living Recipe & Progression Guidebook (`v4.0.0`)

> Every recipe, live machine mechanic, cross-mod synergy route, and Quest Codex gate across the unified **Watermelonia Suite v2.0** (`watermelonia-suite-2.0.0.jar`, all 10 modules in 1 jar) and curated **v4.0 NeoForge 1.21.1** tech/combat/space stack.

---

## 1. Starter Handbooks & Core Shared Intermediates (`04` + `07` + `08`)

| Item | Crafting / Processing Routes | Notes |
| :--- | :--- | :--- |
| **`watermelonia:quest_codex`** | `minecraft:book` + `minecraft:melon_slice` (shapeless) | **Auto-gifted on first login!** Right-click (or press `H` / click any `bounty_board`) to open the graphical **8-Chapter Quest Codex** |
| **`watermelonia_citadel:watermelonia_field_guide`** | `minecraft:book` + `minecraft:melon_seeds` (shapeless) | Citadel civic handbook (zero recipe collision with `quest_codex`) |
| **`melon_essence`** (`watermelonia_agriculture:melon_essence`) | • **Hand-Juicing (`melon_juicer` right-click):** `1× melon → 5×` or `2× melon_slice → 1×` *(0 redstone!)*<br>• **Bench:** `minecraft:melon` + `#c:dusts/redstone` → `4×`<br>• **Create Millstone:** `1× melon → 5×` (+50% `2× melon_seeds`)<br>• **Create Crushing Wheel / Mekanism Crusher:** `1× melon → 6×` | Universal bio-industrial essence across all 10 modules |
| **`rind_plate`** (`watermelonia_machines:rind_plate`) | • **Bench:** 2× `melon_slice` + 2× `#c:ingots/iron` → `4×`<br>• **Create Compacting (`08`):** `#c:ingots/iron` + `melon_slice` → **`3×` (+50% bonus!)** | Core Stage 1 Rind structural & machine plate |
| **`melon_alloy_ingot`** (`watermelonia_machines:melon_alloy_ingot`) | • **Bench:** 4× `#c:ingots/iron` + 2× `create:brass_ingot` + 2× `melon_essence` → `4×`<br>• **Create Heated Mixing (`07`):** `#c:ingots/iron` + `create:brass_ingot` + `melon_essence` → **`3×` (+125% brass efficiency!)** | Core Stage 2 alloy for armor, defense, diesel & aviation |
| **`juice_cell`** (`watermelonia_machines:juice_cell`) | • **Bench:** `#c:ingots/copper` + 2× `melon_slice` + `#c:dusts/redstone` + `glass_bottle` → `2×`<br>• **Citadel Vending Kiosk:** Right-click with `1× emerald` → **`2× juice_cell`** | Bio-electrochemical power & coolant canister |
| **`seed_circuit`** (`watermelonia_machines:seed_circuit`) | • **Bench:** `melon_seeds` + 2× `#c:dusts/redstone` + `rind_plate` + `#c:ingots/copper` → `2×`<br>• **Mekanism Metallurgic Infusing (`08`):** `1× rind_plate` + `20 mB redstone` → **`2×`** | Logic board for machines, turrets & industrial motors |
| **`defense_armor_plate`** (`watermelonia_defense:defense_armor_plate`) | • **Bench:** 4× `rind_plate` + 2× `obsidian` + 2× `melon_alloy_ingot` → `4×`<br>• **Create Heated Compacting (`08`):** `rind_plate` + `melon_alloy_ingot` + `obsidian` → **`3×` (+50% alloy efficiency!)** | Heavy blast plating for Rind Exosuit, Sentries, CBC shells & ShieldGrid |

---

## 2. Four-Stage Progression & Tier Upgrade Ladder

| Stage / Tier | Upgrade Item | Recipe Summary | What Unlocks in This Stage |
| :--- | :--- | :--- | :--- |
| **Stage 1 — T1 Rind** | `tier_rind_upgrade` | `4× rind_plate` + `4× #c:ingots/iron` + `redstone_block` | Courtyard Bio-Factory (`melon_juicer`, `growth_accelerator_block`, **`auto_harvester`**, `bio_melon_generator` **`320 FE/t`**), Overworld `electric_motor` & `starter_motor`, Tower Elevator |
| **Stage 2 — T2 Melon Alloy** | `tier_alloy_upgrade` | `4× melon_alloy_ingot` + `2× seed_circuit` + `2× juice_cell` + `tier_rind_upgrade` | Create Heated Mixing `3× melon_alloy_ingot`, `refined_melon_ethanol` → **Create: Diesel Generators**, `hardened_motor`/`blazing_motor`, **Point Blank** guns + 3D **Rind Exosuit** & `juice_thermal_scope`, Speed-boosted `compressed_rind_asphalt`, MelonOps T1–T2 vehicles (`36◆–96◆`) |
| **Stage 3 — T3 Seed-Forged** | `tier_seed_forged_upgrade` | `2× diamond` + `powah:steel_energized` + `2× obsidian` + `tier_alloy_upgrade` + `2× melon_alloy_ingot` + `ae2:engineering_processor` | **Mekanism** + **AE2** + **Powah!**, `niotic_motor`/`spirited_motor`, live `sentry_frame` + `repair_beacon_core` + **Create Big Cannons** + **ShieldGrid**, MelonOps CBC Gunships (`128◆–144◆`), Lootr Deep Vault relics (`sovereign_melon_geode`) → gated `diamond_melon_seed` |
| **Stage 4 — T4 Sovereign** | `tier_sovereign_upgrade` | **`4× northstar:martian_steel_ingot`** + **`2× northstar:lunar_sapphire_crystal`** + `2× netherite_ingot` + `tier_seed_forged_upgrade` | MelonOps **Northstar** Spacefleet (`216◆–288◆`) + `northstar:biofuel_bucket`, Moon & Mars off-world mining, **`sovereign_juice_reactor` (`12,000 FE/t`, boosted to `24,000 FE/t` beside `cryo_juice_radiator`!)**, `nitro_motor`, `sovereign_nanite_printer` |

### Progression Integrity Rules (`07` + `08`)
- **Stage 1 Overworld Bio-Factory Fix (`04` + `06`):** `watermelonia_machines:auto_harvester` now uses `rind_plate` (no longer gated behind Nether Brass!), and `createaddition:electric_motor` uses `create:copper_sheet` / `#c:ingots/copper` so players can spin their first `electric_motor` and `starter_motor` directly off `bio_melon_generator` (`320 FE/t`) before visiting the Nether.
- **Dungeon-Only Frontier Relics (`07`):** Bench recipes removed for `sovereign_melon_geode`, `ancient_juice_chalice`, and `rind_titan_trophy` — found exclusively in **Lootr** caches and outer Alpine Seed Vaults.
- **Gated `diamond_melon_seed` (`07`):** Requires `4× diamond_block` + **`sovereign_melon_geode`** + `2× melon_essence` + `melon_seeds` + `mekanism:ingot_steel`.
- **Clean Aviation Engine Fallbacks (`04`):** `watermelonia_aviation:altitude_thruster` now uses `aeronautics:adjustable_burner` / `aeronautics:propeller_bearing` / `createdieselgenerators:diesel_engine` (`0` pruned-mod references).

---

## 3. Live `watermelonia-suite-2.0.0` Interactive Machine & Block Mechanics

| Block ID | Live Gameplay Mechanic (`NeoForge 1.21.1`) |
| :--- | :--- |
| **`watermelonia_machines:melon_juicer`** | Right-click with `minecraft:melon` (`→ 5× melon_essence`) or `minecraft:melon_slice` (`2 slices → 1× melon_essence`, buffers single slices) with splash particles & sound — zero redstone needed! |
| **`watermelonia_agriculture:growth_accelerator_block`** | Pulses accelerated growth ticks every `20t` (1s) up an **8-block vertical crop column** directly above it. |
| **`watermelonia_machines:auto_harvester`** | Scans `5×5×2` (`dx=-2..2, dz=-2..2, dy=0..1`) every `40t` (2s) for mature `CropBlock`s, replants at age 0 (consuming 1 seed so rare Melon Ore Seeds never dupe), and outputs drops into any adjacent Chest, Barrel, Drawer, or Hopper! |
| **`watermelonia_machines:bio_melon_generator`** | Real NeoForge `EnergyStorage` (`64,000 FE` buffer, pushes FE to all 6 sides): **`40 FE/t` passive** trickle, **`320 FE/t` active** when fueled via right-click (`melon_slice` = `+400t`/20s, `melon_essence` = `+1,200t`/60s; empty-hand click displays telemetry). |
| **`watermelonia_logistics:compressed_rind_asphalt`** | `stepOn` grants **`Speed II`** (`3s`) to players and player-ridden mounts for fast highway transit. |
| **`watermelonia_logistics:inductive_lane_marker`** | `stepOn` grants **`Speed III`** (`3s`) express boost along illuminated centerlanes. |
| **`watermelonia_aviation:sky_dock_beacon`** | Pulses **`Slow Falling`** (`4s`) every `20t` to players within `±10` blocks horizontally and `0..18` blocks above for cushioned airship/grapple landings. |
| **`watermelonia_defense:sentry_frame`** | Autonomous turret scanning a **`16-block` line-of-sight** and firing arrows at hostile mobs every `20t` (1s). |
| **`watermelonia_defense:repair_beacon_core`** | Pulses armor/gear durability restoration across a **`10-block` radius** every `40t` (2s). |
| **`watermelonia_citadel:rind_vending_kiosk`** | Right-click with `minecraft:emerald` to trade `1 Emerald → 2× juice_cell` (Power Supply mode) or empty-hand toggle to Field Rations mode (`1 Emerald → 4× golden_carrot`). |
| **`watermelonia_industry:sovereign_juice_reactor`** | Real NeoForge `EnergyStorage` (`1,000,000 FE` buffer, pushes FE to all 6 sides): outputs **`12,000 FE/t` base**, doubled to **`24,000 FE/t` (`[CRYO-BOOSTED]`)** when placed directly adjacent to at least one **`watermelonia_industry:cryo_juice_radiator`**! |

---

## 4. Cross-Mod Synergy Recipes (`08_v4_progression_overhaul.js` & `03_tags_and_cleanup.js`)

### A. Create 6.0 & Create Aeronautics Kinetic Bio-Processing
- **Automated Ore-Melon Heated Mixing (`create:mixing`, heated):** `2× <ore>_melon_essence` → **`4×`** `iron_ingot` / `gold_ingot` / `create:zinc_ingot` / `mekanism:ingot_osmium` / `powah:uraninite` (+33% yield over bench), or **`6× ae2:certus_quartz_crystal`** (+50% yield!).
- **Cryo-Coolant Scaling (`create:mixing`):** `blue_ice` + `juice_cell` + `melon_essence` → **`3× watermelonia_industry:liquid_cryo_juice`** (3× ice/cell efficiency for `cryo_juice_radiator` multiblocks).
- **Aeronautics Levitite Synthesis (`create:mixing`, heated):** `2× melon_essence` + `amethyst_shard` + `juice_cell` → **`4× aeronautics:levitite`**.

### B. Create: Diesel Generators & Northstar Biofuel Loop
- **Bulk Fermenter Tag (`03`):** `melon_essence` and `melon_slice` are tagged `#createdieselgenerators:fermentable`.
- **Basin Fermenting:** `melon_essence` + `sugar` → **`500 mB createdieselgenerators:ethanol`**.
- **Basin Compacting (Fluid Extraction):**
  - `1× refined_melon_ethanol` → **`250 mB createdieselgenerators:ethanol`**
  - `1× melon_essence` + `2× melon_seeds` → **`250 mB createdieselgenerators:plant_oil`** *(mixes 1:1 with Ethanol into CDG `biodiesel`!)*
- **Heated Biodiesel Super-Mix:** `1× astral_juice_octane` + `1× melon_essence` → **`500 mB createdieselgenerators:biodiesel`**.
- **Direct Bucket Fills (Shapeless):**
  - `4× refined_melon_ethanol` + `bucket` → **`1× createdieselgenerators:ethanol_bucket`**
  - `2× astral_juice_octane` + `bucket` → **`1× createdieselgenerators:biodiesel_bucket`**
  - `2× astral_juice_octane` + `2× aero_fuel_canister` + `bucket` → **`1× northstar:biofuel_bucket`** *(fuels Northstar space rockets!)*

### C. Mekanism Industrial Integrations
- **Crusher:** `1× minecraft:melon` → **`6× melon_essence`**.
- **Metallurgic Infuser:**
  - `1× rind_plate` + `20 mB redstone` → **`2× seed_circuit`**
  - `1× melon_alloy_ingot` + `20 mB carbon` → **`2× mekanism:ingot_steel`**
- **Enrichment Chamber:**
  - `2× certus_melon_essence` → **`6× ae2:certus_quartz_crystal`**
  - `2× uraninite_melon_essence` → **`4× powah:uraninite`**

### D. Create Big Cannons (CBC) & ShieldGrid Perimeter Defense
- **Ethanol Packed Gunpowder:** `2× gunpowder` + `refined_melon_ethanol` → **`2× createbigcannons:packed_gunpowder`** (shapeless).
- **Astral-Octane Nitropowder:** `2× gunpowder` + `astral_juice_octane` → **`4× createbigcannons:nitropowder`** (shapeless).
- **Bio-Propellant Powder Charge:** `empty_powder_charge` + `gunpowder` + `refined_melon_ethanol` → **`2× createbigcannons:powder_charge`** (shapeless).
- **Melon-Alloy HE Shell (`×2`):** `melon_alloy_ingot` + `2× defense_armor_plate` + `cluster_seed_grenade` + `#minecraft:wooden_slabs`.
- **Seed-Forged AP Shell (`×2`):** `melon_alloy_ingot` + `2× defense_armor_plate` + `seed_forged_ap_rounds` + `#minecraft:wooden_slabs`.
- **AP Autocannon Batch (`×16`):** `melon_alloy_ingot` + `seed_forged_ap_rounds` + `#c:ingots/copper` → **`16× createbigcannons:ap_autocannon_round`**.
- **Rind Impact Fuze (`×4`):** `#minecraft:buttons` + `2× #c:dusts/redstone` + `rind_plate` → **`4× createbigcannons:impact_fuze`**.
- **ShieldGrid T3 Bio-Defense Routes (no Trial Chamber Breeze required!):**
  - **`2× shieldgrid:shield_sphere`:** `4× defense_armor_plate` + `4× juice_cell` + `tier_seed_forged_upgrade`
  - **`1× shieldgrid:shield_projector`:** `6× defense_armor_plate` + `2× shieldgrid:shield_motherboard` + `juice_cell`
  - **`1× shieldgrid:shield_controller`:** `5× defense_armor_plate` + `shieldgrid:shield_motherboard` + `2× seed_circuit` + `shieldgrid:shield_sphere`

---

## 5. Balanced 7-Tier Watermelon Electric Motors (`06_balanced_motors.js`)

| Tier | Motor Block | Key Ingredients |
| :--- | :--- | :--- |
| **Entry (Stage 1)** | `createaddition:electric_motor` | `copper_spool` + `rind_plate` + `create:shaft` + `create:andesite_alloy` + `create:copper_sheet` *(Overworld Stage 1!)* |
| **T1 (Stage 1)** | `create_better_motors:starter_motor` | `electric_motor` + `rind_plate` + `copper_spool` + `seed_circuit` + `tier_rind_upgrade` |
| **T1+ (Brass)** | `create_better_motors:basic_motor` | `starter_motor` + `create:brass_sheet` + `juice_cell` + `seed_circuit` |
| **T2 (Stage 2)** | `create_better_motors:hardened_motor` | `basic_motor` + `melon_alloy_ingot` + `juice_cell` + `mekanism:ingot_steel` + `tier_alloy_upgrade` |
| **T2+** | `create_better_motors:blazing_motor` | `hardened_motor` + `mekanism:ingot_steel` + `blaze_rod` + `juice_cell` + `reggarfonite_gem` |
| **T3 (Stage 3)** | `create_better_motors:niotic_motor` | `blazing_motor` + `diamond` + `ae2:engineering_processor` + `powah:steel_energized` + `tier_seed_forged_upgrade` |
| **T3+** | `create_better_motors:spirited_motor` | `niotic_motor` + `emerald` + `create:precision_mechanism` + `juice_cell` + `powah:steel_energized` |
| **T4 (Stage 4)** | `create_better_motors:nitro_motor` | `spirited_motor` + `netherite_ingot` + `create:precision_mechanism` + `juice_cell` + `tier_sovereign_upgrade` |

---

## 6. 8-Chapter v4.0 Quest Codex Campaign & MelonOps Hangar (`(18.5, 121.0, 32.5)`)

Open your **`watermelonia:quest_codex`** (`H` key, right-click item, right-click any `bounty_board`, or run `/wmquest`):

| Chapter | Stage | Checklist Requirements | Rewards (Pure Diamonds `◆` + Gear) |
| :--- | :--- | :--- | :--- |
| **Ch. I — Arrival & Iron Footing** | Stage 1 (T1) | `32× iron_ingot` *(or `64× raw_iron`)*, `4× rind_plate`, `1× sophisticatedbackpacks:backpack` | `4◆` + `4× iron_block` + `16× cooked_beef` |
| **Ch. II — Courtyard Bio-Factory & Elevator** | Stage 1 (T1) | `1× melon_juicer`, `1× bio_melon_generator`, `1× createaddition:connector` *(or `starter_motor` / `basic_universal_cable`)* | `6◆` + `4× large_connector` + `2× gold_spool` + `2× growth_accelerator_block` |
| **Ch. III — Melon-Diesel Refinery & Motors** | Stage 2 (T2) | `8× melon_alloy_ingot`, `8× refined_melon_ethanol`, `1× createdieselgenerators:diesel_engine` *(or `hardened_motor` / `engine_casing`)* | `8◆` + `1× tier_alloy_upgrade` + `4× juice_cell` |
| **Ch. IV — Rind Armory & Point Blank Range** | Stage 2 (T2) | `1× rind_armor_chestplate` *(or helmet)*, `1× juice_thermal_scope`, `1× pointblank:seed_spitter_smg` *(or gun/printer / `wm_range_score >= 100`)* | `10◆` + `24× seed_forged_ap_rounds` + `4× adrenaline_injector` |
| **Ch. V — Sky-Fleet Hangar & Highway** | Stage 2→3 | `32× compressed_rind_asphalt`, `1× sky_dock_beacon`, `4× diamond_block` *(or `wm_airships_commissioned >= 1`)* | `12◆` + `2× create:super_glue` + `4× aero_fuel_canister` |
| **Ch. VI — Automated Garrison & Big Cannons** | Stage 3 (T3) | `1× tier_seed_forged_upgrade`, `2× sentry_frame`, `1× repair_beacon_core`, `1× createbigcannons:cannon_mount` *(or `shield_projector` / `4× powder_charge`)* | `16◆` + `16× bunker_blast_plate` + `4× createbigcannons:he_shell` |
| **Ch. VII — Deep Vault Relics & Diamond Botany** | Stage 3 (T3) | `1× seed_forged_keycard`, `1× sovereign_melon_geode` *(Lootr relic)*, `1× diamond_melon_seed` | `24◆` + `1× seed_forged_omnipouch` + `1× rind_vending_kiosk` |
| **Ch. VIII — Northstar Space & Sovereign Reactor** | Stage 4 (T4) | `1× tier_sovereign_upgrade`, `1× cryo_juice_radiator`, `1× sovereign_juice_reactor` | `1× nitro_motor` + `8× diamond_block` (`72◆`) + `1× hall_trophy_plaque` |

### MelonOps Hangar Commission Catalog (`(18.5, 121.0, 32.5)`)
All commissioned craft are **Create-glued**, **CBC-armed** (where applicable), and **anti-harvest protected** (`world/melonops_protected_ships.json`):
- **T1 GROUND:** Charger / Challenger Muscle Car (`36◆`) · Exotic Sports Coupe (`48◆`)
- **T2 AIR:** Prop Scout Plane (`72◆`) · Supersonic Fighter Jet (`96◆`)
- **T3 SKY:** Cannon Hot Air Balloon (`128◆`) · Broadside Cannon Dreadnought (`144◆`)
- **T4 SPACE:** Northstar Delta Interceptor (`216◆`) · Northstar Wedge Cruiser (`288◆`)

---

## 7. Change Log
- **`v4.0.0`:** Consolidated all 10 custom Watermelonia jars into **`watermelonia-suite-2.0.0.jar`** with real interactive machine capabilities (`bio_melon_generator` `40/320 FE/t`, `sovereign_juice_reactor` `12,000/24,000 FE/t` Cryo-Boosted, `melon_juicer` hand-pressing, `auto_harvester` `5×5×2` auto-crop harvest, `sky_dock_beacon` Slow Falling, Speed II/III asphalt/lanes, `rind_vending_kiosk` Emerald exchange) + graphical **`watermelonia:quest_codex`** (8 Chapters, pure Diamonds). Added `08_v4_progression_overhaul.js` (Create 6.0 crushing/pressing/mixing, Create: Diesel Generators & Northstar biofuel fluid loops, Mekanism crushing/infusing/enriching, Create Big Cannons ordnance/propellant & ShieldGrid T3 defense). Unlocked `auto_harvester` & `electric_motor` in Stage 1 Overworld and stripped all pruned third-party mod references (`refinedstorage`, `immersive_aircraft`, `automobility`) for 0-warning KubeJS reloads.
- **`v3.8.0`:** Completed 10/10 Watermelonia mod 3D & kinetic `BlockEntityRenderer` upgrades, 19/19 3D held items in Arsenal & Armory, [WATERMELONIA_SYNERGY_PLAYBOOK.md](file:///c:/Users/Gaap/Desktop/Minecraft%20Admin/WATERMELONIA_SYNERGY_PLAYBOOK.md), and `test.watermelonia.org` 61×61 Showcase Museum.
- **`v3.7.0`:** Live `SentryFrame` (16b LOS arrow turret) & `RepairBeaconCore` (10b durability repair) in `watermelonia-defense`.
- **`v3.6.0`:** Added `07_ecosystem_synergy.js` (Northstar T4 gates, dungeon-only relics, gated `diamond_melon_seed`, Create Heated Mixing `melon_alloy_ingot` bonus).
- **`v3.3.0`:** Added `06_balanced_motors.js` (Create: Better Motors 7-tier Watermelon progression).
- **`v3.1.x`:** Added `01_progression_recipes.js`–`05_spawn_quests.js`.

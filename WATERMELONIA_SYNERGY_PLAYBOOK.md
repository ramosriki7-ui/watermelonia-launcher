# Watermelonia Modded — Cross-Mod Synergy Playbook (`v4.0.0`)

> Six playable, end-to-end combos showing how all **10 Watermelonia Suite modules** (`watermelonia-suite-2.0.0.jar`) snap together with **Create 6.0**, **Create: Diesel Generators**, **Create Aeronautics**, **Create: Better Motors**, **Create Big Cannons**, **ShieldGrid**, **Northstar**, **Mekanism + MDG**, **Powah!**, **AE2**, **Lootr**, and **Vic's Point Blank**.

---

## Ecosystem Map at a Glance (`4 Stages · 8 Quest Codex Chapters`)

```mermaid
flowchart LR
    A["Stage 1 (T1 Rind)\nLootr + Bio-Factory\n320 FE/t & Starter Motor"] --> B["Stage 2 (T2 Alloy)\nHeated Mixing + Diesel\nPoint Blank + Sky-Fleet"]
    B --> C["Stage 3 (T3 Seed-Forged)\nMekanism + AE2 + Sentries\nCBC + ShieldGrid + Vaults"]
    C --> D["Stage 4 (T4 Sovereign)\nNorthstar Moon & Mars\n24,000 FE/t Cryo Reactor"]
```

| Namespace inside `watermelonia-suite-2.0.0.jar` | Module Role |
| :--- | :--- |
| **`watermelonia:*`** | `armory` & `quests` (`watermelonia:quest_codex`, 3D Rind Exosuit armor, bunker walls, turrets) |
| **`watermelonia_<name>:*`** | The other 9 modules (`agriculture`, `machines`, `industry`, `logistics`, `aviation`, `defense`, `arsenal`, `frontier`, `citadel`) |

All crafting routes and live mechanics match [`RECIPE_GUIDEBOOK.md`](file:///c:/Users/Gaap/Desktop/Minecraft%20Admin/RECIPE_GUIDEBOOK.md) and KubeJS scripts [`01_progression_recipes.js`](file:///c:/Users/Gaap/Desktop/Minecraft%20Admin/modpack/kubejs/server_scripts/01_progression_recipes.js) through [`08_v4_progression_overhaul.js`](file:///c:/Users/Gaap/Desktop/Minecraft%20Admin/modpack/kubejs/server_scripts/08_v4_progression_overhaul.js).

---

## Combo 1: Automated Melon-Diesel & Rocket Biofuel Loop
**Mods:** `watermelonia_agriculture` → `watermelonia_machines` → `watermelonia_logistics` / `watermelonia_aviation` → **Create 6.0** → **Create: Diesel Generators** → **Create Aeronautics** → **Northstar**
**Goal / Tier Unlocked:** Self-sustaining **Stage 1 → Stage 4 Bio-Fuel Spine** (clears **Chapters II & III**, powers **Chapter V** airships, and fuels **Chapter VIII** Mars rockets).

### Step-by-Step Item & Block Chain
1. **Stage 1 Courtyard Bio-Factory (`watermelonia_agriculture` + `watermelonia_machines`)**
   - Right-click **`watermelonia_machines:melon_juicer`** directly with whole Melons (`1× melon → 5× melon_essence`, or `2× melon_slice → 1× melon_essence` with **0 redstone cost!**) before you even build a Create Mixer.
   - Plant vertical crop beds above **`watermelonia_agriculture:growth_accelerator_block`** (pulses bonus growth up an 8-block column every `20t`).
   - Place **`watermelonia_machines:auto_harvester`** (now unlocked in **Stage 1 T1 Rind** using `rind_plate`!) beside a Chest, Barrel, or Storage Drawer — every `40t` it harvests & replants a `5×5×2` crop zone automatically!
2. **Stage 2 Kinetic Crushing & Heated Alloy Mixing (Create 6.0 via `07` & `08`)**
   - Upgrade melon juicing onto belts with **Create Millstones** (`5× melon_essence`) or **Crushing Wheels** (`6× melon_essence` + `75% 2× melon_seeds`), and stamp **`rind_plate`** via **Create Compacting** (`1 iron + 1 melon_slice → 3× rind_plate`, +50% yield!).
   - Multiply alloy output via **Create Heated Mixing** (`07_ecosystem_synergy.js`):
     - `#c:ingots/iron` + `create:brass_ingot` + `melon_essence` → **`3× watermelonia_machines:melon_alloy_ingot`**.
3. **Real Ethanol & Biodiesel Generation (`03` + `08` + Create: Diesel Generators)**
   - Distill **`watermelonia_logistics:refined_melon_ethanol`** (`×8`) and **`watermelonia_logistics:astral_juice_octane`** (`×8`), or feed `#createdieselgenerators:fermentable` (`melon_essence` / `melon_slice`) directly into a **Bulk Fermenter**!
   - Convert items into live engine fluids (`08_v4_progression_overhaul.js`):
     - **Basin Fermenting:** `melon_essence` + `sugar` → **`500 mB createdieselgenerators:ethanol`**
     - **Basin Compacting:** `1× refined_melon_ethanol` → **`250 mB ethanol`**; `1× melon_essence + 2× melon_seeds` → **`250 mB plant_oil`**
     - **Heated Mixing:** `1× astral_juice_octane` + `1× melon_essence` → **`500 mB createdieselgenerators:biodiesel`**
     - **Bench Bucket Fills:** `4× refined_melon_ethanol + bucket → ethanol_bucket`; `2× astral_juice_octane + bucket → biodiesel_bucket`
   - Burn fuel inside **`createdieselgenerators:diesel_engine`** / **`large_diesel_engine`** and **`mekanismdieselgenerators:engine_casing`** gensets for massive rotational SU & FE!
4. **Aeronautics Levitite & Northstar Rocket Propellant (`watermelonia_aviation` + Create Aeronautics + Northstar)**
   - Pack **`watermelonia_aviation:aero_fuel_canister`** (`×4`) to craft **`watermelonia_aviation:altitude_thruster`** (powered by `aeronautics:adjustable_burner` / `aeronautics:propeller_bearing` / `createdieselgenerators:diesel_engine`) and synthesize **`4× aeronautics:levitite`** via Heated Mixing (`2× melon_essence + amethyst_shard + juice_cell`).
   - In Stage 4, blend `2× astral_juice_octane + 2× aero_fuel_canister + bucket` directly into **`northstar:biofuel_bucket`** to fuel off-world rockets!

### Why It Feels Awesome
The melon patch you plant on Day 1 in the Courtyard scales all the way to Mars: hand-pressed in a `melon_juicer`, auto-harvested into drawers, fermented into real `createdieselgenerators` Ethanol & Biodiesel for engines, heated-mixed into `aeronautics:levitite` airship lift crystals, and finally refined into `northstar:biofuel_bucket` rocket propellant.

---

## Combo 2: Perimeter Sentry, Big Cannons & ShieldGrid Garrison
**Mods:** `watermelonia_defense` + `watermelonia` (Armory) + `watermelonia_arsenal` + **Create Big Cannons** + **ShieldGrid**
**Goal / Tier Unlocked:** Autonomous **Stage 3 (T3 Seed-Forged) Fortress** (**Chapter VI: Automated Garrison & Big Cannons**, earning **`16◆`** + blast plates + HE shells).

### Step-by-Step Item & Block Chain
1. **Kinetic Blast Plating (`04` + `08`)**
   - Stamp **`watermelonia_defense:defense_armor_plate`** in a **Heated Create Compactor** (`rind_plate + melon_alloy_ingot + obsidian → 3×`, +50% alloy efficiency!).
   - Fortify walls with **`watermelonia_defense:bunker_blast_plate`** (`×16`), **`watermelonia:alloy_bunker_wall`** (`×16`), and **`watermelonia:reinforced_rind_wall`** (`×8`).
2. **Live Overwatch Sentries & Self-Healing Core (`watermelonia_defense` + `watermelonia`)**
   - Deploy **`watermelonia_defense:sentry_frame`** — live `BlockEntity` turret scanning a **16-block line-of-sight** and firing arrows at hostiles every **20 ticks**, paired with **`watermelonia:seed_turret`** (`turret_targeting_chip` + `sentry_frame`).
   - Anchor your bunker with **`watermelonia_defense:repair_beacon_core`** — live `BlockEntity` pulsing gear durability repair across a **10-block radius every 40 ticks**, paired with **`watermelonia:auto_repair_beacon`**.
3. **Bio-Propellant Heavy Artillery (`08` + Create Big Cannons)**
   - Mount **`createbigcannons:cannon_mount`** batteries and feed them via Watermelonia's v4.0 ordnance & propellant synergy (`08_v4_progression_overhaul.js`):
     - `2× gunpowder + refined_melon_ethanol` → **`2× createbigcannons:packed_gunpowder`**
     - `empty_powder_charge + gunpowder + refined_melon_ethanol` → **`2× createbigcannons:powder_charge`**
     - `2× gunpowder + astral_juice_octane` → **`4× createbigcannons:nitropowder`**
     - `melon_alloy_ingot + 2× defense_armor_plate + cluster_seed_grenade + slab` → **`2× createbigcannons:he_shell`**
     - `melon_alloy_ingot + 2× defense_armor_plate + seed_forged_ap_rounds + slab` → **`2× createbigcannons:ap_shell`**
     - `melon_alloy_ingot + seed_forged_ap_rounds + copper_ingot` → **`16× createbigcannons:ap_autocannon_round`** (+ **`4× createbigcannons:impact_fuze`** from `rind_plate`)
4. **Active Energy Dome (`08` + ShieldGrid)**
   - Forge **`shieldgrid:shield_sphere`** (`×2`), **`shieldgrid:shield_projector`**, and **`shieldgrid:shield_controller`** directly from `defense_armor_plate` + `juice_cell` + `tier_seed_forged_upgrade` (zero Trial Chamber Breeze softlock!) to project an explosive-absorbing **ShieldGrid** barrier around your outpost.

### Why It Feels Awesome
Every defense mod now shares one unified ammo & engineering ecosystem: your ethanol refinery fuels **Create Big Cannons** powder charges, your Arsenal grenades & AP rounds assemble directly into CBC `he_shell` / `ap_shell` / `ap_autocannon_round` ordnance, `sentry_frame` turrets pick off anything inside 16 blocks, `ShieldGrid` projectors absorb siege impacts, and `repair_beacon_core` keeps defender armor at 100%.

---

## Combo 3: Gunship Factory-to-Sky Pipeline
**Mods:** **MelonOps Hangar** + `watermelonia_aviation` + `watermelonia_logistics` + **Create 6.0** (**Transmission Linkage** + **Linked Controller**) + **Create Aeronautics** + **Create Big Cannons**
**Goal / Tier Unlocked:** End-to-end **Stage 2 → Stage 3 Fleet Operations** (**Chapter V: Sky-Fleet Hangar & Highway**, `36◆–144◆` commissions).

### Step-by-Step Item & Block Chain
1. **High-Speed Alpine Highway (`watermelonia_logistics`)**
   - Pave runways and city arteries with **`watermelonia_logistics:compressed_rind_asphalt`** (`×32`, grants live **`Speed II`** on foot & mounts!) and centerlines of **`watermelonia_logistics:inductive_lane_marker`** (`×16`, grants live **`Speed III`**!).
   - Stage **`watermelonia_logistics:vehicle_repair_lift`**, **`watermelonia_logistics:postal_landing_pad`** (`×4` hopper-fed cargo pads), **`watermelonia_logistics:sovereign_transit_arch`**, and **`watermelonia_logistics:vehicle_capsule`**.
2. **Commission a Glued, CBC-Armed Craft (MelonOps Hangar at `(18.5, 121.0, 32.5)`)**
   - Bring **Diamonds (`◆`)** to **MelonOps** at the SE Hangar — every commissioned vehicle is **Create-glued**, **CBC-armed** (where applicable), and **anti-harvest protected**:
     - **T1 GROUND:** Charger / Challenger Muscle Car (`36◆`) · Exotic Sports Coupe (`48◆`)
     - **T2 AIR:** Prop Scout Plane (`72◆`) · Supersonic Fighter Jet (`96◆`)
     - **T3 SKY:** Cannon Hot Air Balloon (`128◆`) · Broadside Cannon Dreadnought (`144◆`)
3. **Cushioned Sky-Dock & Propulsion (`watermelonia_aviation` + Create Aeronautics)**
   - Armor custom airframes in **`watermelonia_aviation:rind_hull_plating`** (`×16`), mount **`watermelonia_aviation:melon_propeller`** (`create:propeller` / `aeronautics:andesite_propeller`) and **`watermelonia_aviation:altitude_thruster`**, and pack Heated-Mixed **`aeronautics:levitite`**.
   - Crown your landing pad with **`watermelonia_aviation:sky_dock_beacon`** — live `BlockEntity` pulsing **`Slow Falling` (4s)** across `±10` blocks horizontally and `18` blocks overhead so pilots can leap straight from hovering airships onto the deck with zero fall damage!
4. **Remote Handoff (Create 6.0 Transmission Linkage + Linked Controller)**
   - Drive hangar doors and mooring shafts through **Transmission Linkage** buses and bind thrusters & broadside latches to a handheld **Create Linked Controller**.

### Why It Feels Awesome
Sprinting down `inductive_lane_marker` roads at **Speed III** to the SE Hangar, launching a **`144◆` Broadside Cannon Dreadnought** loaded with bio-propellant CBC shells, and dropping out of the bomb bay onto a **`sky_dock_beacon`** cushion of **Slow Falling** feels straight out of an action sci-fi sandbox.

---

## Combo 4: Tactical Raid Loadout & Graphical Quest Codex
**Mods:** `watermelonia` (Armory & Quests) + `watermelonia_arsenal` + **Vic's Point Blank** + **Simply Swords / Silent Gear / Artifacts** + **Lootr** + `watermelonia_frontier` + `watermelonia_citadel`
**Goal / Tier Unlocked:** Full **Spec-Ops Dungeon-Cracking Kit** (**Chapters I, IV & VII** — clearing SW Shooting Range & outer Alpine Seed Vaults for dungeon-only relics).

### Step-by-Step Item & Block Chain
1. **Track Targets in the Graphical Quest Codex (`watermelonia:quest_codex`)**
   - Gifted automatically on first login (or crafted anytime from `1× book + 1× melon_slice`); press **`H`**, right-click in hand, or click any **`watermelonia_arsenal:bounty_board`** to view live inventory checklists and claim Diamond rewards across all 8 Chapters.
2. **3D Rind Exosuit & Point Blank Arsenal (`watermelonia` + `pointblank` + `watermelonia_arsenal`)**
   - Suit up in 3D **`watermelonia:rind_armor_{helmet,chestplate,leggings,boots}`**.
   - Build **`pointblank:printer`** and print **`pointblank:seed_spitter_smg`**, **`pointblank:melon_cannon`**, or **`pointblank:obsidian_rail`** with batch ammo (`ammo9mm ×24`, `ammo556 ×24`, `ammo762 ×16`, `ammo12gauge ×12`), alongside **Simply Swords** / **Silent Gear** melee backups and **Artifacts** trinkets.
   - Equip 3D **`watermelonia_arsenal:juice_thermal_scope`**, **`seed_forged_ap_rounds`** (`×24`), **`cluster_seed_grenade`** (`×6`), **`arcane_breacher_charge`** (`×2`), **`adrenaline_injector`** (`×4`), and **`sovereign_juice_grimoire`**.
3. **Raid Lootr Vaults & Trade at Citadel Kiosks (`watermelonia_frontier` + `watermelonia_citadel` + Lootr)**
   - Use **`compass_first_vine`**, **`juice_grapple_hook`**, and **`seed_forged_keycard`** to crack instanced **Lootr** caches and recover the **3 un-craftable dungeon relics** (`07_ecosystem_synergy.js`):
     - **`watermelonia_frontier:sovereign_melon_geode`**
     - **`watermelonia_frontier:ancient_juice_chalice`**
     - **`watermelonia_frontier:rind_titan_trophy`**
   - Stash loot in **`watermelonia_citadel:seed_forged_omnipouch`** (`sophisticatedbackpacks:backpack` + `tier_seed_forged_upgrade` + `ender_chest`) and spend surplus Emeralds at **`watermelonia_citadel:rind_vending_kiosk`** (`1 Emerald → 2× juice_cell` or toggle for `4× golden_carrot` rations!).

### Why It Feels Awesome
Instanced **Lootr** chests guarantee every squad member gets their own un-craftable `sovereign_melon_geode`, `rind_vending_kiosk` turns dungeon Emeralds directly into `juice_cell` ammo/machine fuel, and claiming **Chapters IV & VII** inside the graphical **Quest Codex** banks **`34◆`** + AP rounds + an Omnipouch right on the spot.

---

## Combo 5: Power Ladder — 320 FE/t Bio-Melon Gen to 24,000 FE/t Cryo Reactor
**Mods:** `watermelonia_machines` + **Create Crafts & Additions** + **Create: Better Motors** + **Mekanism** + **Powah!** + **AE2** + `watermelonia_industry`
**Goal / Tier Unlocked:** Complete **Stage 1 → Stage 4 FE ↔ SU Industrial Spine** (**Chapters II & VIII**).

### The 7-Tier Watermelon Electric Motor Ladder (`06_balanced_motors.js`)

```mermaid
flowchart LR
    G["Bio-Melon Gen\n(40 / 320 FE/t)"] --> M0["Electric Motor\n(Stage 1 Copper)"]
    M0 --> M1["Starter Motor\n(T1 Rind)"]
    M1 --> M2["Basic Motor\n(T1+ Brass)"]
    M2 --> M3["Hardened Motor\n(T2 Alloy + Steel)"]
    M3 --> M4["Blazing Motor\n(T2+ Blaze)"]
    M4 --> M5["Niotic Motor\n(T3 AE2 + Powah)"]
    M5 --> M6["Spirited Motor\n(T3+ Precision)"]
    M6 --> M7["Nitro Motor\n(T4 Sovereign)"]
```

### Step-by-Step Factory Integration
1. **Stage 1 Overworld Power (`watermelonia_machines` + `createaddition` + `create_better_motors`)**:
   - Place **`watermelonia_machines:bio_melon_generator`** (`40 FE/t` passive trickle; right-click with `melon_slice` [+400t] or `melon_essence` [+1,200t] for **`320 FE/t` active output**!).
   - Wire `createaddition:connector` + `copper_spool` into the Tower Elevator at `(11, 128, -8)` (**Chapter II**) and spin your first **`createaddition:electric_motor`** (now crafted with `create:copper_sheet` — zero Nether gate!) and **`create_better_motors:starter_motor`**.
2. **Stage 2–3 Mekanism, AE2 & Powah! Synthesis (`08` + `watermelonia_industry`)**:
   - Use **Mekanism Metallurgic Infuser** (`08_v4_progression_overhaul.js`) to turn `1× rind_plate + 20 mB redstone → 2× seed_circuit` and `1× melon_alloy_ingot + 20 mB carbon → 2× mekanism:ingot_steel`.
   - Use **Mekanism Enrichment Chamber** (or Create Heated Mixing!) to turn `2× certus_melon_essence → 6× ae2:certus_quartz_crystal` and `2× uraninite_melon_essence → 4× powah:uraninite`.
   - Climb `hardened_motor` → `blazing_motor` → `niotic_motor` (`ae2:engineering_processor` + `powah:steel_energized` + `tier_seed_forged_upgrade`) → `spirited_motor`, and assemble **`high_torque_gearbox`**, **`worker_bot_chip`**, **`bio_slag_compressor`**, **`pressurized_ore_washer`**, and **`quantum_repeater_core`**.
3. **Stage 4 Cryo-Boosted Megapower (`watermelonia_industry`)**:
   - Batch-mix **`3× liquid_cryo_juice`** (`blue_ice + juice_cell + melon_essence` in a Create Mixer) to craft **`watermelonia_industry:cryo_juice_radiator`**.
   - Place **`cryo_juice_radiator`** directly adjacent to **`watermelonia_industry:sovereign_juice_reactor`** — live adjacency detection boosts reactor generation from **`12,000 FE/t` → `24,000 FE/t` (`[CRYO-BOOSTED]`)**, effortlessly driving **`create_better_motors:nitro_motor`**, **`mana_fe_converter`**, and **`sovereign_nanite_printer`**!

### Why It Feels Awesome
From your very first `320 FE/t` melon-fed generator in the Courtyard to a **`24,000 FE/t` Cryo-Boosted Sovereign Juice Reactor**, every single tier of **Create: Better Motors**, **Mekanism**, **Powah!**, and **AE2** upgrades cleanly in place with zero dead-end machines.

---

## Combo 6: Endgame Space Race
**Mods:** `watermelonia_frontier` → `watermelonia_agriculture` → `watermelonia_logistics` / `watermelonia_aviation` → **Northstar** → `watermelonia_machines` → `watermelonia_industry` → **MelonOps Hangar**
**Goal / Tier Unlocked:** **Stage 4 (T4 Sovereign) Mastery** — completing **Chapters VII & VIII** of the **Watermelonia Quest Codex**!

### Step-by-Step Item & Block Chain
1. **Unlock Gated Diamond Botany (`watermelonia_frontier` → `watermelonia_agriculture`)**
   - Recover an un-craftable **`watermelonia_frontier:sovereign_melon_geode`** from outer **Lootr** vaults and forge **`watermelonia_agriculture:diamond_melon_seed`** (`4× diamond_block + sovereign_melon_geode + 2× melon_essence + melon_seeds + mekanism:ingot_steel`).
   - Farm Diamond Melons automatically with **`growth_accelerator_block`** + **`auto_harvester`** (`8× diamond_melon_essence → 1× diamond`) to fund **T4 MelonOps Spacefleet** commissions at `(18.5, 121.0, 32.5)`:
     - **Northstar Delta Interceptor** (`216◆`)
     - **Northstar Wedge Cruiser** (`288◆`)
2. **Fuel Up & Launch to the Moon & Mars (`08` + Northstar)**
   - Refine **`northstar:biofuel_bucket`** (`2× astral_juice_octane + 2× aero_fuel_canister + bucket`), launch off-world, and harvest the mandatory T4 off-world materials (`07_ecosystem_synergy.js`):
     - **`northstar:lunar_sapphire_crystal`** (Moon)
     - **`northstar:martian_steel_ingot`** (Mars)
3. **Forge T4 Sovereign Upgrade & `24,000 FE/t` Cryo Reactor (`watermelonia_machines` + `watermelonia_industry`)**
   - Craft **`watermelonia_machines:tier_sovereign_upgrade`** (`4× martian_steel_ingot + 2× lunar_sapphire_crystal + 2× netherite_ingot + tier_seed_forged_upgrade`).
   - Build **`watermelonia_industry:sovereign_juice_reactor`** (`4× martian_steel_ingot + cryo_juice_radiator + 2× tier_sovereign_upgrade + lunar_sapphire_crystal + juice_battery_cube`), snap a **`cryo_juice_radiator`** beside it for **`24,000 FE/t` `[CRYO-BOOSTED]`** output, and claim **Chapter VIII** in your **Quest Codex** for a **`create_better_motors:nitro_motor`**, **`8× diamond_block` (`72◆`)**, and **`watermelonia_citadel:hall_trophy_plaque`**!

### Why It Feels Awesome
Nothing is skippable and every single system pays off: **Lootr Dungeons** unlock **Diamond Melons**, **Melon Bio-Refineries** fuel **Northstar Rockets**, **Moon & Mars** metals forge **`tier_sovereign_upgrade`**, and placing **`cryo_juice_radiator`** beside **`sovereign_juice_reactor`** unleashes **`24,000 FE/t`** of endgame power.

---

## Quick Reference: All 10 Watermelonia Suite Modules Across Combos

| Module Namespace | Featured In Combos |
| :--- | :--- |
| `watermelonia_agriculture` | Combo 1 (`growth_accelerator_block` + `melon_essence`), Combo 5 (heated/enriched ore essences), Combo 6 (`diamond_melon_seed`) |
| `watermelonia_machines` | Combo 1 (`melon_juicer` + Stage 1 `auto_harvester`), Combo 5 (`bio_melon_generator` `320 FE/t`), Combo 6 (`tier_sovereign_upgrade`) |
| `watermelonia_industry` | Combo 5 & Combo 6 (`cryo_juice_radiator` + **`24,000 FE/t` `[CRYO-BOOSTED]`** `sovereign_juice_reactor` + `sovereign_nanite_printer`) |
| `watermelonia_logistics` | Combo 1 (ethanol/octane → CDG & Northstar fuels), Combo 2 (CBC propellants), Combo 3 (`Speed II/III` asphalt & lane markers) |
| `watermelonia_aviation` | Combo 1 (`aero_fuel_canister` + `aeronautics:levitite`), Combo 3 (`Slow Falling` `sky_dock_beacon` + `altitude_thruster`) |
| `watermelonia` *(armory & quests)* | Combo 2 (bunker walls & turrets), Combo 4 (`watermelonia:quest_codex` + 3D Rind Exosuit Armor) |
| `watermelonia_defense` | Combo 2 (`16b` `sentry_frame` + `10b` `repair_beacon_core` + `defense_armor_plate` → CBC shells & ShieldGrid) |
| `watermelonia_arsenal` | Combo 2 (CBC `he_shell` / `ap_shell` / `ap_autocannon_round`), Combo 4 (3D `juice_thermal_scope`, AP rounds, grenades, `bounty_board`) |
| `watermelonia_frontier` | Combo 4 & Combo 6 (`seed_forged_keycard`, dungeon-only `sovereign_melon_geode`, `ancient_juice_chalice`, `rind_titan_trophy`) |
| `watermelonia_citadel` | Combo 4 (`seed_forged_omnipouch`, `rind_vending_kiosk` Emerald→Juice Cell trade), Combo 6 (`hall_trophy_plaque`) |

# Watermelonia Warfront: Development Path

Merges Defense, Armory, Aviation and Arsenal into one mod, `watermelonia_warfront`. Brainstorm draft, rev. 2 (2026-12-31). Nothing here is built yet.

## 0. Decisions so far (Ricky)
| Topic | Decision |
|---|---|
| Mods | Defense, Armory, Aviation, Arsenal, merged into one mod |
| PvP | Heavy, **everywhere**, except the spawn and Tower area, which stays PvP-free (see 4.6) |
| Raids | **Any time.** No raid windows |
| Territory | Yes, a built-in territory feature with **Rust-style daily upkeep** (see 4.4) |
| Offline protection | 50% core damage reduction while no member is online |
| Mod name | `watermelonia_warfront` (confirmed) |
| Visuals | Smooth animations and moving models on everything |
| Overlap | The most fleshed-out mod owns an item (Defense, for turret, repair beacon, flare) |
| Guns | Weigh Point Blank vs our own system (section 3) |

## 1. Inventory (before merging)
| Mod | Models | Textures | Java | Content |
|---|---|---|---|---|
| defense | 9 | 6 | 12 | bunker_blast_plate, defense_armor_plate, repair_beacon_core, sentry_frame, supply_drop_flare, turret_targeting_chip |
| aviation | 11 | 7 | 11 | altitude_thruster, sky_dock_beacon, aero_fuel_canister, melon_propeller, mooring_cleat, rind_hull_plating, sky_chart |
| armory | 13 | 9 | 4 | Rind armor set, alloy_bunker_wall, reinforced_rind_wall, auto_repair_beacon, seed_turret |
| arsenal | 13 | 10 | 4 | adrenaline_injector, arcane_breacher_charge, arena_rind_totem, bounty_board, cluster_seed_grenade, juice_thermal_scope, rind_runestone, seed_forged_ap_rounds, sovereign_dog_tag, sovereign_juice_grimoire |

Findings:
- **Defense is the most fleshed out.** It has block entities and renderers (`SentryFrameBlockEntity` 206 lines, `RepairBeaconCoreBlockEntity` 83, `SupplyDropFlareItem` 78) plus loot tables. Armory and Arsenal have 4 Java files each, mostly registrations.
- **The pack recipes already treat Defense as the base.** `04_watermelonia_all_recipes.js` crafts `watermelonia_defense:supply_drop_flare` and converts the legacy `watermelonia:supply_drop_flare` into it. `seed_turret` is crafted from a Defense `sentry_frame`, and `auto_repair_beacon` from a Defense `repair_beacon_core`. So Armory's turret and beacon are upgrade tiers, not true duplicates.
- **The four mods already ship in one jar.** `watermelonia-suite` has a single `neoforge.mods.toml` that declares `watermelonia`, `watermelonia_machines`, `watermelonia_aviation`, `watermelonia_agriculture`, `watermelonia_defense`, `watermelonia_arsenal` (and the matching asset folders). So "make it one mod" is less work than it sounds: it is a namespace merge, not a repo merge. Armory's items sit under the base `watermelonia` namespace.
- **Behavior of most Armory and Arsenal items is unknown.** I only read item names and file sizes, not the code. Phase 0 produces a stub list.

## 2. Merge plan: one mod, `watermelonia_warfront`
- New mod ID `watermelonia_warfront`, as a package inside `watermelonia-suite` (it keeps one jar and one build).
- Move Defense, Armory, Aviation and Arsenal code into it, grouped as modules: `defense`, `armor`, `air`, `arms`, plus a new `territory` module (section 4) and a shared `animation` module (section 5).
- **Old IDs must keep working** (existing worlds, chests and KubeJS recipes). Register aliases with NeoForge's missing-mappings handling so `watermelonia_defense:*`, `watermelonia_arsenal:*`, `watermelonia_aviation:*` and the Armory items under `watermelonia:*` remap to the new namespace. Test on a copy of the live world first.
- Update `04_watermelonia_all_recipes.js`, the lang files, loot tables and tags in the same change.
- Keep the Machines, Industry, Agriculture, Citadel, Frontier and Logistics namespaces as they are.
- Gate: a world saved on the current pack loads on the merged build with zero missing items or blocks.

## 3. Guns: Point Blank vs our own

### What exists today
- `custom-mod/watermelonia-pointblank-pack/` is a content pack for **Vic's Point Blank**: `seed_spitter_smg`, `melon_cannon`, `obsidian_rail`. Weapon stats are defined. The final GeckoLib models and animations are not attached yet.
- The pack's README and `modpack/MODPACK_BLUEPRINT.md` describe Point Blank as **Fabric** 1.21.1. The live pack is **NeoForge** 1.21.1. A quick web search says a NeoForge 1.21.1 build exists, but I could not confirm it. **Verify first:** check the live pack's mod list for a Point Blank NeoForge jar. If there is none, the guns do not load today.
- CHANGELOG v3.1.0 mentions fixing `watermelonia:*` to `pointblank:*` weapon ID mismatches, so some Point Blank weapons are probably in use. Confirm by checking the live server `mods/`.

### Comparison
| | Use Point Blank | Build our own gun system |
|---|---|---|
| Time to playable | Days (content pack plus models) | Weeks to months |
| Animations | GeckoLib reload/fire/inspect animations, already supported | We build the animation state machine |
| Attachments, ammo, workbench | Included | We build all of it |
| Server and PvP control | Limited to its config and hooks | Full control (hit registration, damage tiers, territory interaction) |
| Maintenance | Depends on the author's NeoForge updates | We own every Minecraft update |
| Risk | Loader or version drift, license limits on redistribution | High scope, easy to ship half-finished |
| Fit with raids | Needs a compat layer for tiered block damage | Native |

### Recommendation: hybrid, "Point Blank now, own layer on top"
1. **Short term: use Point Blank for gun mechanics** (firing, reloading, attachments, animations). Finish our 3 weapons as a content pack with GeckoLib models and animations.
2. **Build our own** only what raids need and Point Blank cannot give: tiered block damage from breacher charges, grenades, turret fire and aircraft drops. Territory rules and PvP rules are also ours.
3. **Reuse GeckoLib** (already a Point Blank dependency) for all Warfront animations, so we have one animation system.
4. **Revisit "own guns" later** if Point Blank stops being updated for our Minecraft version or blocks a feature we need (for example per-territory damage rules). Keep our weapon stats in data files so a swap is cheap.
5. **Do not make "own guns" a launch dependency.**

## 4. Territory system
Because PvP is on everywhere and raids are allowed at any time, territory is the main defense mechanic.

### 4.1 Territory Core
- A placeable **Territory Core** block claims a radius. Tiers: T1 Rind (small), T2 Melon Alloy, T3 Seed-Forged, T4 Sovereign (large).
- Owner plus allowed team members (FTB Teams is already planned in the pack; support it).
- The core has **health** and a visible bar. Destroying it loses the territory.

### 4.2 Raid rules (raids any time)
- Inside a territory, normal block breaking and TNT/creeper damage by non-members are blocked.
- A raider breaks in only with **Warfront breach tools** (breacher charges, grenades, aircraft drops, cannons). Each tier of tool opens the same tier of wall or lower, so a T2 charge cannot crack a T3 wall.
- Sentries and repair beacons from Defense work for the owner at all times, so a base defends itself while the owner is offline.
- Repair beacons stop healing for about 30 seconds after taking damage, so a raid has a real window.

### 4.3 Protecting offline players (since raids are any time)
- **Core shield:** raiders must deal the breach damage to the core, which takes real time at higher tiers. Offline owners keep sentries and walls working.
- **Loot cap:** a vault inside a territory can only lose a capped share of items per raid (instanced loot), not everything.
- **Offline damage reduction:** core damage is reduced while no member is online. Suggested default 50%. Config value.
- **No grief bypass:** pistons, explosives and fluids cannot be used to bypass walls inside a territory.

### 4.4 Territory management
- Map markers on BlueMap (already live) for territory outlines, owner and tier.
- **Upkeep (Rust-style, decided):** the Territory Core has an upkeep inventory, like a Rust tool cupboard.
  - **Cost:** a daily cost in melon-alloy, diamonds or Rind plates, scaling with the core tier and the number of protected blocks. Exact numbers are config values to tune in playtests.
  - **Funding:** members drop resources into the core. The core shows "protected for X days" on its screen and on the BlueMap marker.
  - **Decay:** when the upkeep inventory runs out, protection decays instead of vanishing at once. Walls and the core lose health over hours, offline damage reduction stops, and after a grace period (suggested 48 hours) the claim is released and the blocks become normal and breakable.
  - **Why:** it clears abandoned claims, and it gives raiders a reason to hit bases that cannot afford their upkeep.
  - **Caps:** a maximum of days that can be stored (suggested 7) keeps rich players from banking permanent protection.
  - **Rust differences, on purpose:** no full-base wipe on decay (blocks stay, only protection ends), and no per-player base limit beyond the core cap.
- Commands and a UI screen for the core: members, tier, health, raid log.

### 4.5 Build vs reuse (territory)
FTB Chunks or Open Parties and Claims could supply claims, but our rules (tiered breaching, core health, vault caps) are specific. Recommendation: **build our own Territory Core** and optionally read FTB Teams for membership. Avoid depending on a claim mod whose rules conflict with ours.

### 4.6 PvP everywhere
- PvP is on in all dimensions and areas, **except the spawn and Tower area at `(0, 120, 0)`**, which stays PvP-free (assumed from your reply; tell me if you meant otherwise). Explosives and breach tools also do no block damage there.
- Suggested light protections (still PvP-everywhere, config values): about 60 seconds of respawn grace, a short new-player spawn protection that ends when they attack, and a "recently logged in" grace.
- Lootr-style instanced loot stays for world chests.

## 5. Animations and moving models (smooth by design)
- Use **GeckoLib** for animated block entities, items and armor. Blockbench exports geometry (`geo.json`) and animation (`animation.json`) files for each model.
- Every Warfront item and block gets an animation set. Examples:
  - **Sentry Frame:** idle scan sweep, lock-on, recoil on fire, overheat vent, retract when powered off.
  - **Repair Beacon Core:** slow rotating rings, pulse when healing, flicker when under attack.
  - **Territory Core:** rotating tier rings, a health-bar glow, and a shockwave when upgraded or damaged.
  - **Breacher charge / grenades:** arming animation, spinning, flashing lamps.
  - **Altitude Thruster and Melon Propeller:** spin-up, spin-down, exhaust particles that scale with throttle.
  - **Sky Dock Beacon and Mooring Cleat:** extend and retract clamp arms when an aircraft docks.
  - **Armor:** subtle idle animations (glowing seams, floating plates) per tier.
  - **Guns (Point Blank pack):** fire, reload, inspect and sprint animations on all 3 weapons.
- Rules to keep it smooth: animate in the renderer only (no per-tick server work), cull animations beyond about 48 blocks, and keep sound and particle events on animation keyframes.
- Replace every plain-cube model with a multi-element model (bevels, recessed glass, piping, gauges, lamps), per `RECURSIVE_MODPACK_LOOP.md`.

## 6. Phased path

### Phase 0: Verify and prepare (about 1 session)
- Confirm the live pack's Point Blank status (loader, version, which weapons are in `mods/`).
- Build the stub list: every item in the 4 mods that has no behavior, no recipe or no texture.
- Check models for missing textures.
- Confirm the Gradle build still passes on `gameserver`.
- Gate: stub list written, build green, Point Blank question answered.

### Phase 1: Merge and migrate
- Create `watermelonia_warfront` inside `watermelonia-suite`, move the four mods in, add ID aliases.
- Update recipes, lang, loot tables and tags.
- Gate: the current world loads with no missing registry entries.
- Release as a patch or minor pack version.

### Phase 2: Animation foundation (GeckoLib) plus Defense upgrades
- Add GeckoLib and the shared animation module.
- Upgrade Sentry Frame and Repair Beacon Core to multi-element animated models.
- Add 2 new Defense items: T1 `rind_sentry_post`, T3 `seed_forged_aegis_node`.
- Gate: judge panel score of 8 or higher on silhouette, palette, clarity and validity, with no frame drops with 20 turrets in view.

### Phase 3: Territory
- Territory Core block (4 tiers), claim logic, member list, core health, offline damage reduction.
- Block-protection rules with the tier-gated breach check.
- BlueMap markers and the management screen.
- Gate: two test players can raid and defend a base end to end, offline protection works, no piston or fluid bypass.

### Phase 4: Arsenal and PvP loop
- Give stub Arsenal items real behavior. Priority: `arcane_breacher_charge` (breach tier), `cluster_seed_grenade`, `seed_forged_ap_rounds`, `juice_thermal_scope`, `adrenaline_injector`.
- Bounty Board, `sovereign_dog_tag` and `arena_rind_totem` for the bounty and arena loop. Rewards in diamonds, matching MelonOps pricing.
- Finish the Point Blank content pack (3 weapons, models and animations) and wire `seed_forged_ap_rounds` to the ammo types.
- Gate: all consumables respect territory rules, and nothing can be duped.

### Phase 5: Armory
- Armor tiers T1 to T4 with small set bonuses and idle animations, so gear does not decide fights alone.
- Wall tiers matching the breach tiers.
- Gate: armor renders correctly on all player models, and recipes match the progression table.

### Phase 6: Aviation
- Fuel loop: `aero_fuel_canister` from the Biodiesel Lab, burned by `altitude_thruster`.
- Docking: `sky_dock_beacon` and `mooring_cleat` with animated clamp arms. Docked aircraft are protected from theft inside a territory.
- Raid role: air drops for supplies and breacher charges. Sky Chart shows territories (your own) and Northstar launch windows.
- `rind_hull_plating` tiers add armor to MelonOps vehicles.
- Gate: a MelonOps plane can be fueled, docked and used for an air drop.

### Phase 7: Balance and capstone
- One Sovereign capstone set across the four areas: armor, Bastion Core, grimoire, hull. Two together give a small bonus.
- Playtest PvP with at least 4 players for 2 sessions. Tune damage tiers, offline reduction and loot caps.
- Advancement tree "Watermelonia Warfront".
- Gate: full T1 to T4 playthrough with no dead-end recipes.

## 7. Release and safety plan
- Per phase: edit `custom-mod/`, build with Gradle on `gameserver`, check `latest.log`, bump the pack version, rebuild the `.mrpack`, update `CHANGELOG.md`.
- **Ask Ricky before:** restarting the live server with players online, publishing to `watermelonia.org/download/`, the Phase 1 ID migration on the live world, and removing any existing item ID.
- **Always back up the world** before Phase 1 and Phase 3.
- Never rename or delete an existing registry ID without an alias.

## 8. Risks
| Risk | Mitigation |
|---|---|
| Point Blank not available on NeoForge or not loading | Phase 0 check; own gun layer as fallback (kept data-driven) |
| Merge breaks existing worlds | Alias remap, test on a copy of the live world, back up first |
| Heavy PvP everywhere plus raids any time drives players away | Offline damage reduction, loot caps, respawn grace, all as server config values |
| Animation cost with many entities | Renderer-only animation, distance culling, performance test in Phase 2 |
| Scope too large | Each phase ships on its own; Phases 1 to 3 are the minimum useful release |

## 9. Open questions
Answered: spawn stays PvP-free, 50% offline reduction, daily Rust-style upkeep, module name confirmed.

Still open:
1. Upkeep numbers: how expensive should a small base be per day, and which resources? (Section 4.4, tune in playtests.)
2. Decay grace period (suggested 48 hours) and the cap on stored days (suggested 7).

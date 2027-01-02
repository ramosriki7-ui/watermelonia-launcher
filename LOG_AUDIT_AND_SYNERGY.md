# Test-server log audit and synergy brainstorm (2026-12-31)

Source: `test01` startup log (AMP instance, NeoForge 1.21.1, suite jar with Warfront). Installed mods read from `test01/mods`. Web research below came from search summaries and is **not verified**; check each mod's NeoForge 1.21.1 build before adding it.

## 1. Log findings

| # | Message | Owner | Cause | Action |
|---|---|---|---|---|
| 1 | `08_v4_progression_overhaul.js#142: redeclaration of var oreMixBonuses` (aborted the rest of that script's recipes) | **Ours** | Rhino (KubeJS) rejects a block-level `const` there | **Fixed.** `const` -> `var` on line 142. Verified on `test01`: no error, "Posted recipe events" runs clean. **The live pack has the same bug**, so script 08's recipes have never loaded there. Not deployed to live yet |
| 2 | Voice chat `BindException: Address already in use` (UDP 24454), server shuts down and AMP restarts it in a loop | Config conflict (test vs live) | Both servers use port 24454 | **Fixed on `test01`** (port 24455). Live is unaffected |
| 3 | `cnbridge:dimensional_drive` recipe parse error (`northstar:computer_chip`) | Third party (cnbridge + Northstar) | The recipe references an item that does not exist in this Northstar version | Ignore, or remove the recipe with KubeJS. Low priority |
| 4 | Loot tables for `create_better_motors:reggarfoniteblock` and `createdieselgenerators:andesite_girder_strut`, tag `c:raw_materials/reggarfonite` | Third party | Items missing in these mod versions | Harmless. Could be hidden with a KubeJS tag fix |
| 5 | Sable: `Unknown block: copycats:copycat_catwalk` (x12) | Third party (Sable + Copycats+) | Version mismatch between the two | Update Copycats+ or Sable; physics for that one block is skipped meanwhile |
| 6 | Mixin "Discarding @Unique method" warnings from Copycats+ (x16+) | Third party | Known duplicate-method warnings | Ignore |
| 7 | Mixin "Error loading class" for Framed Blocks, Lithium, Better Combat, Simulated Coasters, Let It Walk | Third party | Optional mixin targets for mods not installed | Ignore |
| 8 | Northstar `venus_vulture` mob category warning, missing TFMG fluids | Third party | Northstar data refers to mods that are absent | Ignore |

Nothing in the log comes from the Warfront code. Its recipes, loot tables, models and lang loaded without errors.

## 2. What of our mod can be worked into the mods already installed

Installed relevant mods: Create 6.0.10, Create Aeronautics (bundled) + Sable, Create Big Cannons 5.11.7 (+ Equally Opposite), Northstar, Point Blank 2.2.0, GeckoLib, Mekanism, AE2, Powah, Silent Gear, Simply Swords, Sophisticated Backpacks, Storage Drawers, Tom's Storage, Lootr, Waystones, JourneyMap, Jade, REI, Simple Voice Chat, ShieldGrid, Dummmmmmy, KubeJS.

| Our feature | Hook into | Idea | Effort |
|---|---|---|---|
| Territory Core upkeep | **Create belts, hoppers, AE2 export bus, Tom's Storage, Sophisticated** | Expose an item-handler capability on the core so any pipe or bus can pay upkeep automatically. Fully automated bases become possible | Low |
| Territory Core info | **Jade** | Tooltip plugin: owner, tier, HP, days of upkeep, breached/decaying | Low |
| Claim boundaries | **JourneyMap** (API jar is installed) | Draw claim squares, color by owner and state. Server BlueMap overlay in parallel | Medium |
| Breach damage | **Create Big Cannons** | Map cannon shells to breach tiers (for example HE = T2, AP = T3, nethersteel = T4) and let them damage cores. Needs a CBC explosion hook; verify the API | Medium |
| Arsenal ammo | **Point Blank** | Make `seed_forged_ap_rounds` and our 3 weapons real Point Blank ammo and guns (pack already exists, models and animations missing) | Medium |
| Warfront damage rules | **Point Blank** | Bullets damage cores only with a configured tier, never blocks, so guns stay for PvP | Low |
| Sky Dock, thrusters | **Create Aeronautics / Sable** | Docked ships protected inside own claim; Sable physics config for our blocks; air drops of breach charges | Medium |
| Spawn/respawn grace | **Waystones** | Waystones into an enemy claim: block or delay; set a "no teleport into breached claims" rule | Low |
| Vault safety | **Lootr** | Instanced loot caps a raid's take (planned) | Low |
| Armory tiers | **Silent Gear, Simply Swords** | Align Rind -> Sovereign tiers with their material tiers, so gear and armor scale together | Medium |
| Defense turrets | **ShieldGrid** | Check what it does; if it is an energy shield, a Sovereign core could power a shield dome | Unknown |
| Raid testing | **Dummmmmmy** | Use target dummies for damage-tier tests and balance | Low |
| Power | **Mekanism, Powah** | Sovereign cores and turrets consume FE (optional) | Medium |
| Recipes | **KubeJS, REI** | Recipes already auto-appear in REI; gate T3 and T4 behind Create machines | Low |

### Suggested first integrations (best value, least risk)
1. **Item-handler capability on the Territory Core** (automated upkeep)
2. **Jade tooltip** for cores
3. **Point Blank ammo and gun pack**
4. **JourneyMap claim overlay**
5. **CBC shell damage to cores**

## 3. Public mods that could synergize (not yet in the pack)

Verify NeoForge 1.21.1 availability and license for each.

| Area | Mod | Why it fits | Caution |
|---|---|---|---|
| Claims / teams | **FTB Teams** (and FTB Chunks or Open Parties and Claims) | Shared membership and chat for territories. Use Teams for members, keep our own claim rules | Do not run two claim systems that fight over block-break rules; configure OPAC/FTB Chunks to defer to Warfront or run Teams only |
| Siege | **Create Big Cannons: Advanced Technologies** | More shell types and heavy cannons for late-game breaching | Match versions to CBC 5.11.x |
| Siege / logistics | **Create: Steam 'n' Rails**, **Create Connected** | Trains and logistics for supply lines and raid transport | Check Create 6.0 builds |
| Combat feel | **Better Combat**, optionally **Epic Fight** + the Better Combat x Epic Fight compat bridge | Melee that feels good in base-fight PvP; our animated armor suits it | Do not run both without the compat bridge |
| Magic | **Iron's Spells 'n Spellbooks**, **Ars Nouveau** (+ bridges) | Fits Arsenal's `rind_runestone` and `sovereign_juice_grimoire`; spell damage can respect claims | Needs explicit claim-protection hooks |
| RPG loot | **Apotheosis (Apothic)** | Affixes and bosses give raid rewards | Heavy balance changes |
| Performance | **Spark**, **Krypton** (check if already covered by ModernFix/Lithium/FerriteCore) | Profiling for cannon, physics and explosion lag | Low risk |
| Mobility | A grappling hook mod | Wall-climbing raids | Check balance against claim walls |
| Colonies | **MineColonies** | Town defense NPCs | Large, conflicts with territory design; probably skip |

### Synergy themes
- **Industrial war economy:** Create + Mekanism produce ammo and charges. Territory upkeep draws on the same resources, so economy and war feed each other.
- **Mobile siege:** Create Aeronautics + Sable + CBC give ships and aircraft that can carry cannons. Warfront decides what they can damage.
- **Defense in depth:** walls (Armory), turrets and repair beacons (Defense), cores (Territory), plus shields if ShieldGrid fits.
- **Risk and reward:** Lootr instanced loot plus capped raid take keep raids profitable without wiping players.

## 4. Open questions
1. Deploy the KubeJS fix (item 1) to the live pack? It enables script 08's recipes for the first time, so those recipes will appear live.
2. Which two or three integrations from section 2 should come first?
3. Add FTB Teams, or keep membership inside Warfront only?

## 5. Update (same day): decisions and verification

Decisions from Ricky: do **automated upkeep**, **deploy the fixes**, **skip MineColonies**, verify how the integrations will really work, and compare to GregTech.

### Done
- **Automated upkeep:** Territory Cores now expose an item-handler capability on every side. Hoppers, Create belts/funnels, AE2 export buses and Tom's Storage can insert Diamonds, Melon Alloy and Rind Plates. Other items are rejected and nothing can be extracted.
  - Verified on an isolated dev server: a hopper above a claimed core moved 3 diamonds in (Upkeep 12 = 3 x 4) and left the 2 dirt blocks in the hopper.
  - Deployed to `test01`. Not on the live server.
- **KubeJS fix (script 08):** Deployed to the live `watchdog01` instance as a file swap. Backup: `script-backups/08_v4_progression_overhaul.js.pre-fix` in that instance. It only takes effect on the next `/reload` or restart. Not reloaded because players were online.
- **MineColonies:** dropped from the list.

### Verification: how the other mods will behave with claims
Checked by reading the installed jars on `test01` (class references only, no in-game test yet):

| Mod | Finding | Consequence |
|---|---|---|
| Create Big Cannons 5.11.7 | Has its own `PartialBlockDamageManager` and custom explosion classes. No reference to NeoForge's `ExplosionEvent`. References `BlockEvent.BreakEvent` in `CBCCommonNeoForgeEvents` | Cannon shells may **bypass** Warfront's explosion protection, or may be stopped depending on whether their explosions call vanilla code. Needs a real cannon test on `test01`. If they bypass, add a CBC-specific hook or a mixin |
| Point Blank 2.2.0 | Has its own `CustomExplosion` and its own `ExplosionEvent` class (not NeoForge's). `GunItem` also calls `destroyBlock` | Explosive rounds may break claimed blocks. Same test and possible hook needed |
| Jade | Plugin API is standard (`IWailaPlugin`) | Safe to add a core tooltip |
| Other mods in the web results | Search summaries contained pseudo-code and unverified claims | Treat as hints only |

Next test (on `test01`): fire a CBC cannon and a Point Blank launcher at a claimed wall and see whether protection holds.

### GregTech comparison
- **GregTech CEu Modern on 1.21.1 NeoForge:** Per search summaries, there are early ports, but development focus stayed on 1.20.1, and the 1.21.1 builds lag and have more bugs. Unverified; check the official Modrinth/CurseForge pages before planning around it.
- **Alternative:** Modern Industrialization is described as GregTech-inspired with solid newer-version support (unverified).
- **Our pack is not competing with it.** GregTech is hundreds of hours of deep multi-block tech. Watermelonia is Create + Mekanism + AE2 + Powah plus a lightweight four-tier ladder (Rind -> Sovereign) and PvP territory. Our edge is combat, vehicles, raids and claims, not machine depth.
- **If you want GregTech-style depth:** Use the tier ladder as a voltage-tier equivalent. Gate Warfront T3 and T4 behind Create and Mekanism machines, rather than adding GregTech.

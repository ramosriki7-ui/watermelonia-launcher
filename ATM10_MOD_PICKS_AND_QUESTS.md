# ATM10-Inspired Mod Picks & Spawn/Quest Blueprint

Curated 2027-01-02 for **Watermelonia (NeoForge 1.21.1)** — keeping the pack lean, PvP-first, and high-FPS instead of dumping 500 mods.

## 1. Best NeoForge 1.21.1 Additions from ATM10 / Top Packs
Verify exact Modrinth/CurseForge NeoForge 1.21.1 version + license before adding any jar.

| Category | Mod | Why it fits Watermelonia | Priority |
|---|---|---|---|
| **Quests / Squads** | **FTB Quests + FTB Teams** | Shared team progression, starter onboarding, diamond/ammo quest rewards | **High** |
| **Storage QoL** | **Sophisticated Storage** | Pairs with our Sophisticated Backpacks; in-place upgradable chests/barrels | **High** |
| **Loot & PvP Gear** | **Apotheosis** | Randomized affixes + spawner upgrades make raid rewards & PvP exciting | **Medium** |
| **Bosses & Raids** | **L_Ender's Cataclysm** | Hard boss fights dropping Sovereign-tier loot worth fighting over | **Medium** |
| **Dungeons** | **YUNG's Better Structures / Dungeons Arise** | Pairs with **Lootr** so every player gets private dungeon loot | **Medium** |
| **Magic Expansion** | **Iron's Spells 'n Spellbooks** | Expands our Grimoire & Runestone branch (needs claim-protection hooks) | **Low/Optional** |
| **Late-Game Tech** | **Industrial Foregoing** | Mob/plant automation feeding upkeep & ammo factories | **Low/Optional** |

### Intentionally Skipped
- **MineColonies** (conflicts with Warfront territory claims).
- **Refined Storage** (already have AE2 + Tom's Storage + Storage Drawers).
- **Chunky pre-gen** (holding until terrain mod selection is finalized).

## 2. Spawn Hub Design (Implemented Live on `test01` at `0, 121, 0`)
- **Centerpiece:** indestructible **`watermelonia_warfront:citadel_spawn_core`** (128m safe zone, 3 rotating halo rings, Jade tooltip, right-click tutorial guide).
- **East — Bounty & Market Wing:** `Bounty Board` (redeem PvP Dog Tags for Diamonds), `Rind Vending Kiosk`, `Ender Chest`.
- **West — Starter Workshop Wing:** `Repair Beacon Core`, `Crafting Table`, `Anvil`, `Smithing Table`, `Enchanting Table`, `Blast Furnace`.
- **South — PvP Arena Wing:** `Arena Rind Totem` (toggleable 20m duel ring, auto-heals on reset).
- **North — Info & Wayfinding:** Spawn Welcome Sign + Sprocket (Chief Spawn Guide) + MelonOps SE Hangar (`18.5, 121, 32.5`).
- **Overhead (`y=138`):** Full 4-ship display fleet (`skiff`, `frigate`, `dreadnought`, `citadel`).

## 3. FTB Quests Chapter Layout (ATM10-Inspired)
Starter SNBT files written in `modpack/config/ftbquests/quests/chapters/`:
1. **Welcome to Watermelonia** — Spawn Citadel Core, Sprocket, Lootr vaults, Waystones, MelonOps hangar.
2. **Warfront & Raiding** — Territory Core T1→T4, automated upkeep, Bounty Board & Dog Tags, Thermal Scope, Grimoire, Runestone, Cluster Grenade, Breacher Charge, Arena Totem.
3. **Skyships & Space** — Flying Ship Cores, Sky-Dock, Altitude Thrusters, CBC cannons, Northstar planets.
4. **Factory & Power** — Create → Mekanism → Powah → AE2 feeding upkeep and ammo production.

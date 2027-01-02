# Watermelonia Overnight Run Report — 2027-01-01 / 2027-01-02

All builds compiled cleanly on `gameserver` (**0 errors**), bulk Java drafting ran **100% locally** on the RX 7900 XTX (`qwen3-coder:30b`, up to **158 tok/s**, **$0 Gemini API dev spend**), and everything was deployed & tested on **`test01` (`192.168.4.35:25566`)** ONLY. **Live `watchdog01` was left untouched** for your morning approval.

## Built, Deployed & Verified on `test01`
- **Jar:** `custom-mod/watermelonia-suite/dist/watermelonia-suite-2.0.0-warfront.jar` (`665,091` bytes, MD5 `b4d965284d8bc4f2b5efdab66a170b4d`)
- **Backup on `test01`:** `jar-backups/watermelonia-suite-2.0.0.pre-overnight.jar`

### 1. Mobile Flying Ship Territory Cores (`watermelonia_warfront`)
- **Compact ship radii:** `WarfrontConfig.SHIP_RADIUS = {12, 18, 24, 32}` (vs land `{16, 24, 32, 48}`).
- **`SableBridge.isOnShip(level, pos)`** + cached `SubLevelContainer` lookup.
- **`TerritoryCoreBlockEntity`**: detects mobile ship mounting, computes dynamic `getEffectiveWorldPos()`, measures `covers()` around the ship's real world position, and **re-indexes only when crossing a chunk boundary** (`TerritoryManager.reindex`).
- **Contested airspace:** when two *different* owners' mobile ship cores overlap the same coordinate, `TerritoryManager.claimAt` returns `null` so both skyships can battle freely.
- **Jade tooltip:** displays **`Mode: Flying Ship Core`** (aqua) on mobile cores.

### 2. Bounty Board + Sovereign Dog Tags (`watermelonia_arsenal` + `WarfrontEvents`)
- **`WarfrontEvents.onDeath`:** PvP kills drop a stamped **`SovereignDogTagItem`** (`VictimName` + `Bounty`: `3` diamonds outside spawn, `1` inside).
- **`BountyBoardBlock`:** right-click with Dog Tags to redeem directly for **Diamonds** (feeds MelonOps's vehicle economy); empty-hand right-click reports active territory count.

### 3. Juice Thermal Scope (`watermelonia_arsenal`)
- **`JuiceThermalScopeItem`:** 48-block thermal recon scan — applies `GLOWING` (6s) to nearby entities and pings the nearest enemy Territory Core (distance, N/S/E/W direction, tier, and whether it's a flying ship!). 8s cooldown.

### 4. Rind Runestone (`watermelonia_arsenal`)
- **`RindRunestoneItem`:** one-shot consumable mini-spell scroll (`Mini Ward`, `Mini Blink`, `Mini Burst`). Sneak+RClick cycles; RClick casts (respects spawn safe zone). 4s cooldown.

### 5. BlueMap Live Territory Export (`WarfrontMapExporter`)
- Writes `warfront/territories.json` every 30s (600 ticks) on `test01`.
- Verified live on `test01`:
  ```json
  [
    {
      "owner": "RickyTest",
      "tier": 1,
      "mobile": false,
      "x": 10, "y": 121, "z": 10,
      "radius": 16,
      "hp": 1500, "maxHp": 1500,
      "upkeepDays": 6,
      "breached": false, "decaying": false,
      "members": 1
    }
  ]
  ```

## Ready When You Wake Up
1. Open **Watermelonia Admin Launcher** → click **`LAN test01 (Warfront)`** → join `192.168.4.35:25566`.
2. Check the standing test fortress at **`(10, 121, 10)`** (Jade tooltip, hopper upkeep, Sentry Frame, Repair Beacon, Sky-Dock Beacon).
3. Try the **Juice Thermal Scope**, **Rind Runestone**, **Bounty Board + Dog Tag**, **Sovereign Juice Grimoire**, **Cluster Seed Grenade**, and a **Territory Core mounted on an Aeronautics ship**.
4. When happy, say **"promote overnight build to live"** to push it onto `watchdog01`.

## Unchanged & Safe
- **Live `watchdog01`:** untouched overnight (still running the earlier promoted Warfront + Spark + Alternate Current + fixed KubeJS `08_v4_progression_overhaul.js` build).
- **Microsoft Store (`9NDW9QW4GVH2`):** Submission 1 (`v1.3.0.0`) untouched, In Certification.
- **Services on `gameserver`:** `watermelonia-webui`, `watermelonia-litellm`, `watermelonia-sprocket`, `watermelonia-melonops` all active with `shared_brain.py`.

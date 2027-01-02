# Watermelonia — STATUS (update at end of each session)

Last updated: 2027-01-01 (promoted Warfront + perf + Sprocket/MelonOps shared brain to live!)

## Known state (from CHANGELOG / SETUP_SUMMARY / git log)
- Modpack v3.1.0 on NeoForge 1.21.1: KubeJS recipe rebalance, 10 custom mods, `.mrpack` published at watermelonia.org/download/Watermelonia-Modded.mrpack
- Launcher v1.3.0: live 3D spawn radar, 5 themes, Microsoft Store MSIX pipeline (Partner Center identity configured)
- Server: watchdog + AMP tuning (8 GB heap, Aikar flags, view distance 10), Chunky installed, BlueMap live
- Git: last commit "Polish Play above-the-fold launch button spacing and 3D map toolbar fit". Untracked docs: CHANGELOG, RECIPE_GUIDEBOOK, SETUP_SUMMARY (secrets: do not commit), etc.

## Next (confirm with user)
- DONE 2026-12-31: AMP admin password rotated; stored only in server `.env`; scrubbed from SETUP_SUMMARY.md; watchdog restarted and healthy.
- Commit the untracked docs now that SETUP_SUMMARY.md is secret-free.
- **Microsoft Store (`9NDW9QW4GVH2`):** Submission 1 (`WatermeloniaLauncher.msix` v1.3.0.0, x64, 240 markets, free) is **already submitted & In Certification** as of 2026-12-29 (all 6 sections Complete, Pre-processing passed; awaiting `runFullTrust` review/certification). Do not resubmit until it clears or fails.
- **Launcher refactor (2027-01-01):** Split `MainWindow.cs` (6,443 -> 4,893 lines) into `MainWindow.World.cs`, `MainWindow.PackSync.cs`, and `#if ADMIN_EDITION` `MainWindow.WarfrontAdmin.cs` (adds `LAN test01 (Warfront)` pill -> `192.168.4.35:25566`). Rebuilt Player, Admin, and fresh `.msix` cleanly.

## Gotchas
- MOVED 2026-12-31: project now really lives at `C:\Users\Gaap\Projects\minecraft-watermelonia` (junction removed); the 3 Desktop shortcuts (Launcher, Mission Control, Local AI Assistant) were repointed.
- Leftover: an empty, locked `Desktop\Minecraft Admin\mission-control` stub. Delete `Desktop\Minecraft Admin` after a reboot/Explorer restart.

## Warfront (2027-01-01)
- New mod `watermelonia_warfront` inside watermelonia-suite (territory cores T1-T4, Rust-style upkeep + hopper/belt/AE2 item handler, breach charges, spawn PvP-safety, respawn grace). Plan: FOUR_MOD_DEVELOPMENT_PATH.md.
- Added `WarfrontJadePlugin` (Jade 15.10.6 tooltip for Territory Cores), `SovereignJuiceGrimoireItem` (4-rune Strangeways-inspired PvP caster: WARD / BLINK / BURST / PULSE), and `ClusterSeedGrenadeItem` (Tier 2 throwable cluster burst) — all drafted locally via `qwen3-coder:30b` at 82–158 tok/s ($0).
- Verified via `javap` + live world test at `(10, 121, 10)` (fortress, hopper upkeep `3 diamonds -> 12`, dirt rejected, breach charge fizzled in spawn, Sentry/Repair/SkyDock intact). Reusable script: `scripts/warfront_world_test.py` (`gameserver:~/scripts/`).
- Performance pass: 48-block `getViewDistance()` culling on 3 renderers; O(1) chunk-keyed `TerritoryManager` index; cached `SubLevelContainer` in `SableBridge`; added `spark-1.10.124-neoforge.jar` + `alternate_current-mc1.21-1.9.0.jar` (all existing mods kept, Chunky skipped).
- **Shared AI Brain:** Created `gameserver:~/player-bot/shared_brain.py` so both **Sprocket** (Chief Spawn Guide & Field Scout) and **MelonOps** (SE Hangar Shipwright & Admin) auto-reload `STATUS.md`, `SPROCKET_GUIDE.md`, and `modpack_index.json`. Fixed `watermelonia-webui.service` (`vector_db` ownership) & `watermelonia-backup.service` (`DeleteLocalBackup`).
- **Launcher:** Filtered AI players (`Sprocket`, `MelonOps`) from online count/roster (`MinecraftPingClient.cs`). Custom FancyMenu title & pause screens + zero first-launch popup configs committed (`iris.properties`, `journeymap.core.config`, `modpack_mode=true`).
- **Overnight `/goal` build (2027-01-02, on `test01` only — see `OVERNIGHT_REPORT.md`):**
  - Added **Mobile Flying Ship Territory Cores** (`SHIP_RADIUS` 12/18/24/32, chunk-boundary reindex, contested airspace rule, Jade `Mode: Flying Ship Core`).
  - Added **`BountyBoardBlock`**, **`SovereignDogTagItem`** (dropped on PvP kills, redeemed for Diamonds), **`JuiceThermalScopeItem`** (48m glowing scan + nearest enemy core ping), **`RindRunestoneItem`** (consumable mini-spells), and **`WarfrontMapExporter`** (`warfront/territories.json` verified live on `test01`).
  - Jar MD5 on `test01`: deployed with **ArenaRindTotemBlock** (20m toggleable duel zone), **ArcaneBreacherChargeBlock** (sticky Tier-3 fuse 0..6 breacher), **TurretTargetingChipItem** + `SentryFrameBlockEntity` target modes (ship-aware PvP defense), **diegetic floating HP bar** on `TerritoryCoreRenderer`, and `09_warfront_progression.js` KubeJS recipes (`675,708` bytes). Ready for morning playtest before promoting to live `watchdog01`.
- Ollama optimization: unloaded Forever-pinned `qwen3:4b` (7.5 GB), set `OLLAMA_KEEP_ALIVE=10m`, locked `num_ctx` to 4096/8192 in `mc-hybrid-agent/litellm_config.yaml` so `qwen3-coder:30b` runs 100% GPU (19 GB).

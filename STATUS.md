# Watermelonia — STATUS (update at end of each session)

Last updated: 2026-12-31 (written during reorganization; details are in CHANGELOG.md)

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
- Added `WarfrontJadePlugin` (Jade 15.10.6 tooltip for Territory Cores) and `SovereignJuiceGrimoireItem` (4-rune Strangeways-inspired PvP caster: WARD / BLINK / BURST / PULSE, drafted via local `qwen3-coder:30b` at 82–158 tok/s).
- Verified via `javap` on `test01` jars: **CBC 5.11.7** (`PartialBlockDamageManager`) and **Point Blank 2.2.0** (`CustomExplosion`) bypass NeoForge's `ExplosionEvent`. Added `@Pseudo` Mixins (`CbcPartialBlockDamageMixin`, `PointBlankExplosionMixin`, registered in `watermelonia_warfront.mixins.json`) + `WarfrontProtection` + `SableBridge` (Create Aeronautics ship sub-level -> overworld coords) and hooked into `WarfrontEvents` + `BreachChargeBlock`.
- Performance pass (2027-01-01): 48-block `getViewDistance()` culling on `TerritoryCoreRenderer`, `RepairBeaconCoreRenderer`, `SentryFrameRenderer`; O(1) chunk-keyed spatial index in `TerritoryManager`; cached `SubLevelContainer` per `Level` in `SableBridge`; added `spark-1.10.124-neoforge.jar` + `alternate_current-mc1.21-1.9.0.jar` to `test01` (kept all existing mods, skipped Chunky per Ricky).
- Built cleanly (`643,293` bytes) and deploying to `test01` (port 25566; live `watchdog01` untouched). Jar: `custom-mod/watermelonia-suite/dist/watermelonia-suite-2.0.0-warfront.jar`.
- Ollama optimization: unloaded Forever-pinned `qwen3:4b` (7.5 GB), set `OLLAMA_KEEP_ALIVE=10m`, locked `num_ctx` to 4096/8192 in `mc-hybrid-agent/litellm_config.yaml` so `qwen3-coder:30b` runs 100% GPU (19 GB).

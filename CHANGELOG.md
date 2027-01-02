# Watermelonia Changelog

## Modpack Updates

### v3.1.0 — 2026-12-28 *(Major: Recipes, KubeJS & `.mrpack`)*
- **Added KubeJS + Rhino + Better Advanced Tooltips** on NeoForge `1.21.1` (`2101.7.2-build.381`).
- **Complete Recipe & Progression Rebalance** (`04_watermelonia_all_recipes.js`):
  - Made all **112 craftable items/blocks** across all 10 custom Watermelonia mods obtainable in survival (plus 10 melon-essence → resource conversions and legacy flare conversion).
  - Fixed silent `watermelonia:*` → `pointblank:*` weapon ID mismatches.
  - Balanced ATM-style progression tiers: **Rind** → **Melon Alloy** → **Seed-Forged** → **Sovereign Melon**.
  - Cut `alloy_bunker_wall` cost (`×8` steel → `×16` melon alloy), removed `rind_armor` iron fallback cliff, lowered `seed_turret` processor tax, added missing `auto_repair_beacon`.
  - Updated `#c:` unification tags for NeoForge `1.21.1` (`03_tags_and_cleanup.js`) and fixed Rhino `const` redeclaration in `01_progression_recipes.js`.
- **Published `.mrpack` for Prism / Modrinth App** (zero SmartScreen / Smart App Control blocks):
  - `https://watermelonia.org/download/Watermelonia-Modded.mrpack` (66 Modrinth mods + 10 bundled custom Watermelonia jars).
- **Normalized `manifest.json` schema** across all 77 mods.

### v3.0.0 — 2026-12-28
- Migrated full pack to **NeoForge `1.21.1` (`21.1.269`)**.
- Deployed all **10 custom Watermelonia mods** + Destiny 2 Tower-inspired `watermelonia_spawn` v2.0.

---

## Launcher Updates

### v1.2.5 — 2026-12-28 *(Minor: Shaders, Resource Packs & Quick Play)*
- Added **automatic shader & resource pack syncing** (`ExtrasSync`): downloads **Complementary Reimagined** + **Faithful 32x** right alongside mods on launch.
- Added **sensible first-run game defaults** (`renderDistance: 12`, `simulationDistance: 8`, `maxFps: 144`, `autoJump: false`, `guiScale: 2`, music `25%`, Iris shader enabled) without overwriting custom settings.
- Added a **Quick Play** button directly on the **Watermelonia SMP** hero card.

### v1.2.4 — 2026-12-28 *(Patch: Tribe Leader Ricky Popup)*
- Added themed **"New update from Tribe Leader Ricky!"** popup and banner notification whenever a launcher update is available.

### v1.2.3 — 2026-12-28 *(Minor: Aesthetic Refresh)*
- Modernized UI to **slate-obsidian + muted emerald** palette.
- Embedded **Alpine Pines** atmospheric backdrop with subtle dark gradient behind the Play tab.

### v1.2.2 — 2026-12-28 *(Patch: Update Safety)*
- Added **SmartScreen guidance popup** before relaunching on **Update Now**.
- Added `#if ADMIN_EDITION` guard so Admin builds never overwrite themselves with the public Player binary.

### v1.2.1 — 2026-12-28 *(Minor: Out-of-the-Box Setup)*
- Added **`NeoForgeBootstrap`** to auto-download portable **Temurin Java 21** + install **NeoForge `21.1.269`** if missing.
- Auto-creates and defaults to the **`Watermelonia Modded (1.21.1)`** profile (`8 GB` G1GC flags).

### v1.2.0 — 2026-12-28
- Added **Auto-Sync Pack on Launch** and built-in **self-updater** (`launcher-version.json` + SHA-1 verification).

---

## Server, AI & Voice Updates

### 2026-12-28 — MelonOps 2-Way Voice, RAG & Admin
- Installed **`watermelonia-melonops-voice-1.0.0.jar`** (server-side Simple Voice Chat proximity bridge, zero client update needed).
- Added **Piper TTS** (`en_US-lessac-medium`, CPU, 0 GB VRAM) for real-time voice replies (`~0.7s`).
- Added **Whisper STT** (`faster-whisper` `base.en` int8 CPU) + `MicrophonePacketEvent` for **2-way proximity voice**.
- Added **natural random Tower wandering**, **proximity auto-greet** (6.5 blocks), and **smart head tracking** (locks onto last speaker, switches on wake words: `MelonOps`, `Melon`, `AI`, `Bot`, etc.).
- Added **Modpack RAG knowledge base** (`97` indexed chunks from jars, manifest, KubeJS, FTB Quests, and docs) answering in `< 1s` on RTX 2080.
- Granted `op MelonOps` and locked destructive admin commands (`save`, `backup`, `maintenance on/off`, `restart`, `reload kb`) to **`JinnGapp`**.

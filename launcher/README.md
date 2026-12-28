# Watermelonia Launcher

Native Windows WPF launcher for **Watermelonia SMP** (`play.watermelonia.org:25565`).
Compiled with Windows' built-in `.NET Framework 4.x csc.exe`.

## Features

- **Play**
  - Live Minecraft **Server List Ping** (TCP VarInt SLP 1.7+ protocol) showing Online/Offline status, player count (`X / Y`), latency (`ms`), version, and color-rendered MOTD (`§x` codes, hex colors, and JSON chat components).
  - **Refresh Ping** and **Copy IP** buttons.
  - **Profile / Instance Selector** reading `%APPDATA%\.minecraft\launcher_profiles.json` and subfolders inside `launcher\instances\`.
  - **RAM Slider (2–16 GB)** synced to `launcher-settings.json`, plus **Apply RAM to Profile** (creates `launcher_profiles.json.bak` before updating `-Xms`/`-Xmx` JVM args on the selected official profile).
  - **Launch Minecraft** button invoking the official Minecraft Launcher (`C:\XboxGames\Minecraft Launcher\Content\Minecraft.exe` by default, configurable in Settings). Uses your official Microsoft login via Minecraft Launcher; direct OAuth login can be added with an Azure Client ID.
- **Watermelonia Pack**
  - Centralized modpack sync reading `https://watermelonia.org/pack/manifest.json` by default (falls back automatically to local `watermelonia-pack.json` if the remote URL isn't reachable).
  - **Sync Pack** downloads missing/updated pack `.jar` files into `mods/`, checks SHA-1 checksums when supplied, tracks pack-managed filenames in `mods/.watermelonia-pack-state.json`, and disables removed pack mods without touching your personal extra mods.
  - **Player Edition (`WatermeloniaLauncher-Player.exe`)**: Locks the pack source to the official `https://watermelonia.org/pack/manifest.json` manifest and compiles out all pack-export and manifest-authoring code paths (`PLAYER_EDITION`).
  - **Admin Edition (`WatermeloniaLauncher-Admin.exe`)**: Includes the **Export Current Mods → `watermelonia-pack.json`** panel (scans enabled `.jar` files, hashes SHA-1, resolves Modrinth CDN URLs automatically by SHA-1) and editable manifest source / local file browsing (`ADMIN_EDITION`).
- **Mods**
  - Lists `.jar` (Enabled) and `.jar.disabled` (Disabled) mods from the active instance's `mods\` folder, reading metadata (`fabric.mod.json`, `quilt.mod.json`, `META-INF/neoforge.mods.toml`, `META-INF/mods.toml`) when present.
  - **Enable / Disable** toggle, **Delete**, **Add Local `.jar`**, **Open Folder**, **Refresh**, and instant filter box.
  - **Browse Modrinth** auto-loads popular mods on open (sorted by downloads), renders cached 40×40 mod icons with fallback badges, filters by loader (`fabric`, `neoforge`, `forge`, `quilt`, `any`) and MC version (e.g., `1.21.1` or `any`), and installs with 1 click.
- **Packs & Shaders**
  - Switch between `resourcepacks\` and `shaderpacks\`.
  - Manage local `.zip`/folder entries (**Add File**, **Open Folder**, **Delete**, **Refresh**) or browse and install from Modrinth (auto-loads popular packs/shaders with thumbnails).
- **Settings**
  - Server host & port (`play.watermelonia.org:25565`)
  - Active instance directory picker & Minecraft Launcher `.exe` path picker
  - RAM slider (2–16 GB) & custom JVM flags with **Reset to Recommended G1GC Flags**
  - Default Modrinth loader, MC version filter, Watermelonia Pack manifest source (read-only official source in Player Edition, editable in Admin Edition), and About / Edition info (`v1.1.1` vs `v1.1.1 (Admin)`)
  - Persists to `launcher\launcher-settings.json`

## Editions & Distribution

| Executable | Compile Flag | Who Should Use It | Pack Authoring & Export |
| --- | --- | --- | --- |
| `WatermeloniaLauncher-Player.exe` | `/define:PLAYER_EDITION` | **Distribute to players** | Compiled out; locked to official manifest URL |
| `WatermeloniaLauncher-Admin.exe` | `/define:ADMIN_EDITION` | **Keep private (server owner only)** | Full manifest editing, file browse, and pack export |

> **Distribution rule:** Always distribute **`WatermeloniaLauncher-Player.exe`** to players and keep **`WatermeloniaLauncher-Admin.exe`** private for building and publishing Watermelonia Pack updates.

## Build

From PowerShell inside `launcher\`:

```powershell
# Build BOTH editions (default): WatermeloniaLauncher-Player.exe and WatermeloniaLauncher-Admin.exe
powershell -ExecutionPolicy Bypass -File ".\build.ps1"

# Build only Player Edition
powershell -ExecutionPolicy Bypass -File ".\build.ps1" -Edition Player

# Build only Admin Edition
powershell -ExecutionPolicy Bypass -File ".\build.ps1" -Edition Admin

# Optional custom output filename for a single edition
powershell -ExecutionPolicy Bypass -File ".\build.ps1" -Edition Player -OutExeName "WatermeloniaLauncher.exe"
```

This regenerates `watermelonia.ico` (multi-size PNG-in-ICO: 16–256 px) from `..\assets\watermelonia-icon.png` (skip with `-SkipIcon`), embeds the icon resource, and compiles `src\*.cs` via `.NET Framework 4.x csc.exe` (C# 5 compatible). If a target `.exe` is currently running/locked, `build.ps1` automatically writes `<name>.new.exe` instead without interrupting the running launcher.

## Manifest Schema (`watermelonia-pack.json`)

```json
{
  "name": "Watermelonia Pack",
  "version": "1.0.0",
  "mcVersion": "1.21.1",
  "loader": "fabric",
  "updatedAt": "2026-12-28T03:40:00Z",
  "mods": [
    {
      "slug": "fabric-api",
      "name": "Fabric API",
      "filename": "fabric-api-0.x.x.jar",
      "url": "https://cdn.modrinth.com/...",
      "sha1": "...",
      "required": true
    }
  ]
}
```

## Code Signing Policy

Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

- **Committers and reviewers:** Project maintainers listed on the GitHub repository.
- **Approvers:** Only project maintainers may approve signing requests.
- **Build origin:** Signed binaries are built exclusively from this public GitHub repository using GitHub Actions (`.github/workflows/build-and-sign.yml`) and are never modified after building.
- **Privacy:** This program will not transfer any information to other networked systems unless specifically requested by the user or required for normal operation (server list ping, modpack/launcher updates, and Modrinth browsing).

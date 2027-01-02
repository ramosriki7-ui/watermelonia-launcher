# Minecraft Server & Watchdog Setup Summary

**Date:** December 27, 2026  
**Host:** `gameserver` (Ubuntu 26.04.1 LTS, Kernel `7.0.0-48-generic`, Python `3.14.4`, 45 GB RAM, 915 GB disk)

> **Security Note:** The AMP admin password is no longer stored in this file (rotated 2026-12-31). It lives only in `gameserver:~/minecraft-watchdog/.env` (mode 600). Do not paste it into chat or commit it.

---

## 1. Quick Reference & Connection Details

| Service | Address / Value | Notes |
| :--- | :--- | :--- |
| **Web Portal & Launcher Download** | `https://watermelonia.org` | Proxied Cloudflare `CNAME` → Tunnel `watermelonia-web` (`88678f51-9236-4b8c-8c12-579b2764e7f9`), Docker `nginx:alpine` (`--network host`, `127.0.0.1:8090`) + `cloudflared` |
| **Live 3D World Map (BlueMap)** | `https://watermelonia.org/map/` | Reverse-proxied via `watermelonia-nginx` → BlueMap `5.7` (`127.0.0.1:8100`, server-only) |
| **Minecraft (Primary Address)** | `play.watermelonia.org` | Verified live in Cloudflare (`A` → `184.16.81.178`, **DNS only**, zone `e5e7b839bd929285f1773ca70acb4eb3`) & synced by `ddns-updater` |
| **Minecraft (Local LAN)** | `192.168.4.35:25565` | Direct local fallback on home network |
| **CubeCoders AMP Panel** | `http://192.168.4.35:8080` | `ADS01` controller (`v2.8.0.8`) |
| **DDNS Updater Dashboard** | `http://192.168.4.35:8000` | Docker container `ddns-updater` (`qmcgaw/ddns-updater`, healthy) |
| **SSH Access** | `ssh gameserver` (alias → `jinngapp@192.168.4.35`) | Passwordless `ed25519` key auth configured in `C:\Users\Gaap\.ssh\config` (`BatchMode yes`) |
| **Local Minecraft Launcher** | `C:\XboxGames\Minecraft Launcher\Content\Minecraft.exe` | Pre-installed via Xbox App |

---

## 2. Credentials & SSH Keys

| Item | Username / Path | Password / Detail |
| :--- | :--- | :--- |
| **AMP Web Panel & API** | `admin` | *(stored only in `gameserver:~/minecraft-watchdog/.env`, rotated 2026-12-31)* |
| **AMP Instance Name** | `watchdog01` (Friendly Name: `watchdog`) | Instance ID: `7f3976d2-fa75-419b-ba38-0fbc7f46ea55` |
| **Linux SSH User** | `jinngapp` (`192.168.4.35`, port `22`) | Authenticated via SSH key below (Linux `sudo` uses your Linux password) |
| **SSH Private Key (Windows)** | `C:\Users\Gaap\.ssh\id_ed25519_gameserver` | No passphrase (local PC access) |
| **SSH Public Key (Windows)** | `C:\Users\Gaap\.ssh\id_ed25519_gameserver.pub` | Added to `/home/jinngapp/.ssh/authorized_keys` on `gameserver` |
| **Remote Watchdog `.env`** | `/home/jinngapp/minecraft-watchdog/.env` | Permissions `600` (owner read/write only) |

---

## 3. Actions Completed Today

1. **SSH Key Setup & Server Inspection**
   - Generated dedicated `ed25519` SSH key (`C:\Users\Gaap\.ssh\id_ed25519_gameserver`) and authorized it in `jinngapp@192.168.4.35:~/.ssh/authorized_keys`.
   - Verified `gameserver` specs (45 GB RAM / ~42 GB free, 915 GB disk / ~849 GB free, Python `3.14.4`), AMP controller `ADS01` on port `8080`, `Satisfactory01` on port `8081`, and Docker container `ddns-updater` on port `8000`.
2. **Built & Deployed AMP Watchdog & Admin Toolkit**
   - Created zero-dependency Python 3 AMP API client (`amp_client.py`), watchdog daemon (`watchdog.py`), CLI tool (`mc_admin.py`), optional Discord bot (`discord_bot.py`), systemd user units, and Windows SSH wrapper (`mc.ps1`).
   - Deployed all files to `gameserver:~/minecraft-watchdog/`, verified syntax on Python `3.14.4`, and installed `minecraft-watchdog.service` in `~/.config/systemd/user/`.
3. **AMP Login Reset & API Verification**
   - Reset `ADS01` admin credentials via `sudo su -l amp -c "ampinstmgr resetlogin ADS01"` (`admin` / *(stored only in `gameserver:~/minecraft-watchdog/.env`, rotated 2026-12-31)*).
   - Saved credentials to `~/minecraft-watchdog/.env` (`chmod 600`) and verified live AMP JSON API authentication.
4. **Created & Started `watchdog01` Minecraft Instance**
   - Created the `watchdog01` (`watchdog`) Minecraft Java instance in AMP and accepted the Minecraft EULA.
   - Pinned `AMP_INSTANCE_NAME=watchdog01` in `.env` and enabled/started `minecraft-watchdog.service` (`active`).
5. **Server Performance Optimization**
   - Put watchdog into maintenance mode, cleanly stopped `watchdog01`, and applied pro-admin performance tuning via AMP API:
     - **Server Engine:** Switched from Official Vanilla (`10`) to **Paper** (`31`, latest stable)
     - **Memory:** Increased from `1024 MB` max / `256 MB` min → **`8192 MB` min & max** (8 GB)
     - **JVM Flags:** Configured **Aikar's G1GC flags** (`MinecraftModule.Java.CustomOpts`)
     - **Sleep Mode:** Disabled (`MinecraftModule.Limits.SleepMode = False`, `SleepOnStart = False`)
     - **World Tuning:** `ViewDistance = 10`, `SimulationDistance = 7`, `NetworkCompressionThreshold = 256`
   - Installed **`Chunky-Paper-1.5.123.jar`** into `plugins/` via Modrinth + AMP FileManager (**Spark** is built natively into modern Paper).
   - Booted `watchdog01` to `Ready` (`AppState = 20`) and disabled watchdog maintenance mode.
6. **Local PC & Domain Verification**
   - Located existing local Minecraft Launcher at `C:\XboxGames\Minecraft Launcher\Content\Minecraft.exe` and launched it.
   - Verified Docker container `ddns-updater` (`Up 5 days (healthy)`) reports **`watermelonia.org` → Up to date → `184.16.81.178`** (matching current public IPv4).

---

## 4. Relevant Files

### Local Workspace (`c:\Users\Gaap\Desktop\Minecraft Admin\`)
- `SETUP_SUMMARY.md` — This setup record & quick reference
- `amp_client.py` — Zero-dependency CubeCoders AMP JSON API client (with optional `chmod 600` session cache reuse)
- `config.py` — `.env` loader & Discord webhook notifier
- `watchdog.py` — Background health-check & crash-recovery daemon (30s interval, crash-loop protection, maintenance mode, host RAM/disk alerts)
- `mc_admin.py` — CLI for `instances`, `status`, `start`, `stop`, `restart`, `cmd`, `backup`, `maintenance`, `sleep`, `batch` (single AMP session across commands / `--stdin`), `test-discord`
- `motd_rotate.py` — Daily Watermelonia MOTD rotator across all 5 Freshly Sliced MOTDs (AMP API only, no restart; `--list`, `--index`, `--seed-state`, `--dry-run`)
- `discord_bot.py` — Optional interactive Discord bot (unused — Discord integration scrapped per preference)
- `amp_inspect.py` — AMP settings & API spec inspector
- `amp_optimize.py` — Automated Paper + 8 GB + Aikar's flags + Chunky optimization script
- `amp_branding.py` — AMP MOTD & `server-icon.png` uploader/inspector (`MinecraftModule.Minecraft.ServerMOTD`)
- `mc.ps1` — Windows PowerShell shortcut to run `mc_admin.py` over `ssh gameserver`
- `assets/server-icon.png` — Custom 64×64 Watermelonia pixel-art Minecraft server icon
- `assets/watermelonia-icon.png` — Custom 256×256 Watermelonia high-res icon (for custom launcher)
- `.env.example` — Template environment config
- `minecraft-watchdog.service` — `systemd --user` service unit for the watchdog
- `watermelonia-motd.service` / `watermelonia-motd.timer` — Daily `04:00` (`Etc/UTC`) MOTD rotation units
- `minecraft-discord-bot.service` — Optional unused Discord bot unit

### Live Server Details (Verified Dec 28, 2026 — Watermelonia Modded `v3.0.0` on NeoForge `1.21.1`)
- **Server Engine & Version:** **NeoForge `1.21.1`** (protocol `767`, `ServerType=51`, `ReleaseStream=3`, **`SpecificNeoForgeVersion=21.1.269`**, **Temurin Java `21`** `/usr/lib/jvm/temurin-21-jdk-amd64/bin/java`, `online-mode=true`, `difficulty=easy`, `gamemode=survival`, `max-players=20`, `white-list=false`, `view-distance=10`, `simulation-distance=7`, `network-compression-threshold=256`, `8192 MB` min/max + Aikar's flags, `SleepMode=False`).
- **World:** Fresh **Terralith `2.6.2` + Create `6.0.10` + Mekanism + Powah! + AE2 + Refined Storage + Silent Gear** world (`level-name=world`, AMP default seed `CubeCodersPowered`, regenerated Dec 28, 2026 with **Destiny 2 Tower–inspired `watermelonia_spawn`** datapack). Old Paper `26.4.1` backup preserved in AMP `LocalBackups/` (`Pre-Fabric-1.21.1 Paper 26.4.1 Backup`, sticky).
- **Grand Spawn Hub (`watermelonia_spawn` `v2.0`):** Installed at `world/datapacks/watermelonia_spawn.zip` (`17,971 B`, `pack_format: 48`, 9 `.mcfunction`s). Hot-deployed live Dec 28, 2026 (no wipe/restart) at **`0 120 0`** (`forceload -80 -48 80 96` → `forceload remove all`, Steps 1–8 incl. grounded Tower piers, 3 stacked lobby levels, 3D buildings, pitched roofs & modern shooting range, **0 function errors**, `save-all` flushed, `bluemap update world` triggered). **Worldspawn:** **`0 121 0`** (`20.000 TPS`).
- **Boot Performance:** **`16.928s`** dedicated server load (`Done (0.868s)!`, zero errors — all **10** custom Watermelonia mods initialized cleanly!), idling at **`3%` CPU**, `8,947 / 8,192 MB` RSS, `Active Users: 0 / 20`, `Core/GetStatus = 20 Ready`.
- **Server Mods (`60` total in `mods/`, SHA-1 + AMP MD5 verified — `58` from pack + `2` server-only):**
  - *Server-only (2):* **`bluemap-5.7-neoforge.jar`** (`5,414,670 B`, SHA-1 `49675ada6be555e6f8393f49aff91750028e1239`; `accept-download: true`, bound strictly to `127.0.0.1:8100`, exposed at `https://watermelonia.org/map/`), **`neoforge-carpet-1.21.1-1.0.8+v251027.jar`** (`1,498,683 B`, SHA-1 `fffcc899d13b25c808d4d906cafa41de8cffc861`, beta — **`MelonOps`** spawned in Tower at `0.5, 121.0, 0.5` via `player MelonOps spawn at 0 121 0`; NOT in client `manifest.json`)
  - *Watermelonia Custom (10):* `watermelonia-armory` (`watermelonia`), `watermelonia-machines` (`watermelonia_machines`), `watermelonia-aviation` (`watermelonia_aviation`), `watermelonia-agriculture` (`watermelonia_agriculture`), `watermelonia-defense` (`watermelonia_defense`), `watermelonia-arsenal` (`watermelonia_arsenal`), `watermelonia-logistics` (`watermelonia_logistics`), `watermelonia-industry` (`watermelonia_industry`), `watermelonia-frontier` (`watermelonia_frontier`), `watermelonia-citadel` (`watermelonia_citadel`) — all served at `https://watermelonia.org/pack/mods/`
  - *Create Ecosystem (8):* `create 6.0.10`, `create-diesel-generators 1.3.16`, `create-aeronautics 1.3.3`, `sable 2.0.7`, `createaddition 1.7.2`, `create-steam-n-rails 1.8.2`, `create-deco 2.2.0`, `copycats 3.0.11`
  - *Power, Tech & Digital Storage (4):* `powah 6.2.10` (official NeoForge), `mekanism 10.7.20.86`, **`ae2 19.2.20`** (Applied Energistics 2), **`refined-storage 2.0.13`** (Refined Storage)
  - *Guns, Vehicles, Combat & Progression (7):* `vics-point-blank 2.2.0`, `geckolib 4.9.6`, `automobility 0.5.0.h`, `immersive-aircraft 1.8.0`, `simply-swords 1.70.2`, `artifacts 13.2.5`, `silent-gear 4.2.7`
  - *Storage & Building/Worldgen (9):* `sophisticated-backpacks`, `toms-storage`, `storagedrawers`, `trashslot`, `chipped`, `handcrafted`, `terralith`, `lootr`, `waystones`
  - *Optimization, UI & Social (8):* `lithium`, `ferrite-core`, `modernfix`, `chunky`, `rei` (beta), `jade`, `appleskin`, `simple-voice-chat` (bound `0.0.0.0:24454` UDP — forward UDP **`24454`** on router for proximity voice!)
  - *Dependencies (12):* `guideme`, `cloth-config`, `fzzy-config`, `kotlin-for-forge`, `simply-tooltips`, `architectury-api`, `silent-lib`, `sophisticated-core`, `balm`, `athena-ctm`, `resourcefullib`, `lithostitched` (`0` client-only visual/UI mods on server).
- **Published Pack Manifest:** **`https://watermelonia.org/pack/manifest.json`** (`HTTP 200`, **`v3.0.0`**, **`loader: neoforge`**, **`74` mods**: `58` server+both / `16` client-only, `bad_sha1=0`). Launcher **`v1.2.0`** live at `/download/WatermeloniaLauncher.exe` (`466,944 B`) & `/download/launcher-version.json` (`HTTP 200`, `DYNAMIC`).
- **Scoreboard:** `Deaths` (`deathCount`) re-created on fresh world, displayed on `sidebar`, styled bold red `☠ Deaths` (`{"text":"☠ Deaths","color":"red","bold":true}`)
- **Branding Status:** **Live** — Watermelonia 64×64 `server-icon.png` (`8,953 B`) served as SLP `favicon` (`11,758` chars) & daily MOTD `#5 Patch Badge` (`§2§l[§a§lW§2§l] §a§lWater§c§lmelonia §8— §fFresh Cut\n§7Sweet rind, juicy §a20 TPS §8• §eJoin the patch`, rotated automatically at `04:00 UTC` by `watermelonia-motd.timer`) verified live on `127.0.0.1:25565`. `motd_rotate.py` #1 → `1.21.1` and #4 → `NeoForge`; `web/index.html` updated to `NeoForge 1.21.1` (`HTTP 200`).
- **Daily MOTD Rotation:** `watermelonia-motd.timer` enabled (`OnCalendar=*-*-* 04:00:00`, `Persistent=true`); host timezone is `Etc/UTC` (`04:00 UTC` / `11:00 PM EST`). Updates AMP API only (no restarts; takes effect on next restart).
- **Optional Plugins Checked (Modrinth, not installed):**
  - `TAB` v6.3.0 (NEZNAMY) — supports Paper `26.4 / 26.4.1`
  - `MiniMOTD` (jpenilla) — latest `minimotd-paper 2.2.5` lists support up to `26.3` only (no official `26.4 / 26.4.1` build yet)
- **Player Agent Notes:** Installed Dec 28, 2026 under `~/player-bot/` (zero changes/restarts to `watchdog01`). Stock **Mineflayer `4.39.1`** supports up to **`26.1`** (`775`; `minecraft-data` has `26.4`/`778`, **no `26.4.1`/`779`** yet), so **ViaProxy `v3.5.1`** (which explicitly adds `26.4.1`/`779` support) runs as `watermelonia-viaproxy.service` on **`127.0.0.1:25568`** (localhost-only) translating to `127.0.0.1:25565`.
  - **Local project:** `c:\Users\Gaap\Desktop\Minecraft Admin\player-bot\` (`bot.js`, `auth_login.js`, `link_viaproxy_account.sh`, `setup_gameserver.sh`, `package.json`, `.env.example`, `README.md`, `profiles/`)
  - **Installed versions (`gameserver`):** Node.js **`v26.15.1` LTS ("Lithium")** / npm `11.21.3` at `/home/jinngapp/.local/node/bin/node`, Java **Temurin OpenJDK `25.0.4.1`** at `/usr/bin/java`, ViaProxy **`v3.5.1`** at `/home/jinngapp/player-bot/viaproxy/ViaProxy.jar`, Mineflayer **`4.39.1`**, `minecraft-protocol 1.68.0`, `prismarine-auth 3.1.1`
  - **Services:** `watermelonia-viaproxy.service` (active & enabled, `127.0.0.1:25568`), `watermelonia-bot.service` (**disabled & inactive** — replaced because NeoForge `21.1.269` rejects vanilla Mineflayer handshakes), **`watermelonia-melonops.service`** (**active & enabled** — Carpet + Ollama/Gemini bridge `melonops_bridge.py` using dedicated AMP `Core/GetUpdates` session, `@MelonOps` / `!melon` / `!bot`, 3s cooldown, safe Carpet actions + `tellraw`)
  - **Secrets / caches:** `/home/jinngapp/player-bot/.env` (`chmod 600`), `/home/jinngapp/player-bot/profiles/` (`chmod 700`), `/home/jinngapp/player-bot/viaproxy/saves.json` (`chmod 600`)
  - **One-time user setup (spare Microsoft account must own Minecraft: Java Edition):**
    1. `ssh gameserver -t 'bash ~/player-bot/link_viaproxy_account.sh'` → run `account add microsoft` (complete device-code login), `account select 0`, `stop` (auto-sets `auth-method: ACCOUNT`, `minecraft-account-index: 0`, `MC_AUTH=offline`, restarts ViaProxy)
    2. `nano ~/player-bot/.env` → set `MC_USERNAME=<bot MC username>` and `GEMINI_API_KEY=<your key>` (`gemini-3.8-flash`, zero idle burn, `@bot` / `!bot` trigger)
    3. `systemctl --user enable --now watermelonia-bot.service` (watch via `journalctl --user -u watermelonia-bot.service -f`)
- **Watermelonia Launcher (`v1.1.0` — Built & Verified):** Native Windows WPF `.exe` at `launcher\WatermeloniaLauncher.exe` (`455,168 B`, compiled via built-in `csc.exe`, embedded 7-size `watermelonia.ico`). Includes Play (live `play.watermelonia.org` ping + color MOTD + RAM slider), auto-loading Browse Modrinth with 40×40 mod/shader icons (`IconCache.cs`), **Watermelonia Pack** sync & export (`PackSyncService.cs`, default `https://watermelonia.org/pack/manifest.json`), Packs/Shaders, and Settings.
- **Watermelonia Web Portal (`web/` — Published Live Dec 28, 2026):** Live at **`https://watermelonia.org`** via Cloudflare Tunnel **`watermelonia-web`** (`88678f51-9236-4b8c-8c12-579b2764e7f9`, Account `0cbef07509e02d880b22a8174a0710fe`, Zone `e5e7b839bd929285f1773ca70acb4eb3`). Proxied `CNAME` `watermelonia.org` (`27329f1cf4099a71da4a8edb4898b3bf`) → `88678f51-9236-4b8c-8c12-579b2764e7f9.cfargotunnel.com`; **`play.watermelonia.org` DNS-only A record untouched**.
  - Docker containers (`--restart unless-stopped`, zero sudo, reboot-safe even with `Linger=no`): `watermelonia-nginx` (`nginx:alpine`, `--network host`, `127.0.0.1:8090`, proxies `/map/` → `127.0.0.1:8100`), `watermelonia-cloudflared` (`cloudflare/cloudflared:latest`, `--network host`, 4/4 QUIC connections `ewr14/ord14/ewr11/ord08`), and `watermelonia-status` (`python:3.12-alpine`, `--network host`, writes `status.json` every 30s via SLP on `127.0.0.1:25565`).
  - Verified live: `/` (`HTTP/2 200` + live status pill), `/status.json` (`HTTP/2 200`, `application/json`, `Cache-Control: no-store`, `cf-cache-status: DYNAMIC`), `/pack/manifest.json` (`HTTP 200`, valid JSON), `/download/WatermeloniaLauncher.exe` (`HTTP/2 200`, **Player** edition `451,584 B`, `Content-Disposition: attachment; filename="WatermeloniaLauncher.exe"`), `/.cloudflared.env`, `/nginx.conf` & `/status_writer.py` (`HTTP 404`). Note: Cloudflare edge caches `.exe` (`max-age=14400`), so purge cache or version query-string on launcher updates.
- **Discord:** Scrapped (both personal bot and Discord notifications canceled)

### Remote Server (`ssh gameserver` → `jinngapp@192.168.4.35`)
- `/home/jinngapp/minecraft-watchdog/` — Deployed scripts (`amp_client.py`, `mc_admin.py`, `motd_rotate.py`, etc.), `server-icon.png` (8,953 B), `.env` (`600`), and `state/` (`amp_session.json` `600`, `motd_state.json`, `status.json`)
- `/home/jinngapp/player-bot/` — `melonops_bridge.py` (active Carpet + Ollama/Gemini bridge), legacy Mineflayer + Gemini bot (`bot.js`, `auth_login.js`, `.env` `600`, `profiles/` `700`, `viaproxy/` `ViaProxy.jar` `v3.5.1`)
- `/home/jinngapp/.local/node/` — Node.js `v26.15.1` LTS (`npm 11.21.3`, SHA-256 verified, no sudo)
- `/home/jinngapp/.config/systemd/user/watermelonia-viaproxy.service` — Active ViaProxy service (`127.0.0.1:25568` → `127.0.0.1:25565`)
- `/home/jinngapp/.config/systemd/user/watermelonia-melonops.service` — Active & enabled `MelonOps` Carpet + Ollama/Gemini bridge (`active (running)`)
- `/home/jinngapp/.config/systemd/user/watermelonia-bot.service` — Disabled & inactive legacy Mineflayer bot
- `/home/jinngapp/.config/systemd/user/minecraft-watchdog.service` — Active watchdog service (`active (running)`)
- `/home/jinngapp/.config/systemd/user/watermelonia-motd.{service,timer}` — Enabled daily MOTD timer (`linger=no` currently — enable linger below so user services/timers survive logout/reboot)
- `/home/jinngapp/watermelonia-web/` — Live web portal (`index.html`, `nginx.conf`, `assets/`, `pack/manifest.json`, `download/WatermeloniaLauncher.exe` Player edition `451,584 B`, `.cloudflared.env` `600` — blocked from HTTP)
- `/home/jinngapp/ddns-data/` — `ddns-updater` Docker data volume

### Saved Screenshots (`c:\Users\Gaap\Desktop\Minecraft Admin\screenshots\`)
- [01-ssh-login-gameserver.png](./screenshots/01-ssh-login-gameserver.png) — Initial SSH connection to `jinngapp@192.168.4.35` (`gameserver`, Ubuntu 26.04.1 LTS)
- [02-amp-resetlogin-credentials.png](./screenshots/02-amp-resetlogin-credentials.png) — SSH key authorization & `ampinstmgr resetlogin ADS01` credential entry
- [03-amp-ads01-restart.png](./screenshots/03-amp-ads01-restart.png) — `ADS01` soft-stop/restart applying the new AMP login

---

## 5. Useful Commands & Remaining Optional Step

### One-Time Persistence Step (on `gameserver`)
Run once in your `gameserver` terminal so `minecraft-watchdog.service` stays running after SSH logout and starts automatically on reboot:
```bash
sudo loginctl enable-linger jinngapp
```

### Remote Admin from Windows PowerShell (`c:\Users\Gaap\Desktop\Minecraft Admin`)
```powershell
.\mc.ps1 status
.\mc.ps1 restart
.\mc.ps1 cmd "say Server restarting in 1 minute!"
.\mc.ps1 backup
.\mc.ps1 maintenance on    # pause auto-restart during manual maintenance
.\mc.ps1 maintenance off   # resume auto-restart
```

### Check Watchdog Service Logs (on `gameserver`)
```bash
systemctl --user status minecraft-watchdog.service
journalctl --user -u minecraft-watchdog.service -n 50 --no-pager
```

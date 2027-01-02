# Watermelonia Minecraft server + modpack + launcher (agent guide)

Read this first. Keep chats cheap: **open only what the task needs.**

## What this is
Home-hosted modded Minecraft community "Watermelonia".
- Host `gameserver` (Ubuntu, `ssh gameserver`, alias in `~/.ssh/config`), LAN 192.168.4.35
- AMP (CubeCoders) panel :8080, instance `watchdog01` (Paper -> modpack runs NeoForge 1.21.1 per CHANGELOG)
- Public: `play.watermelonia.org` (DNS only, DDNS updater), web portal `watermelonia.org` (Cloudflare Tunnel + nginx), BlueMap at `/map/`
- Windows PC: Watermelonia Launcher + Mission Control (Desktop shortcuts point into this folder)

## Map
| Path | What |
|---|---|
| `amp_client.py`, `watchdog.py`, `mc_admin.py`, `discord_bot.py`, `motd_rotate.py`, `config.py`, `mc.ps1` | Admin toolkit; deployed to `gameserver:~/minecraft-watchdog/` |
| `modpack/`, `custom-mod/`, `datapacks/` | Pack manifest, 10 custom mods, datapacks |
| `launcher/`, `mission-control/` | Windows launcher (.exe, MSIX Store pipeline), admin dashboard |
| `web/` | watermelonia.org site + launcher download |
| `player-bot/`, `assistant/` | In-game bot, AI assistant |
| `CHANGELOG.md` | Versions (pack v3.1.0, launcher v1.3.0) — read this for current state |
| `RECIPE_GUIDEBOOK.md`, `WATERMELONIA_*.md`, `RECURSIVE_MODPACK_LOOP.md` | Design/brainstorm docs; open only when working on that topic |

## Never read or print
`.env`, `assets/` (21 MB media), `launcher/` binaries, `__pycache__/`, `.git/`. `SETUP_SUMMARY.md` is large (20 KB) and mostly historical; open only for a specific connection detail.

## Work loop
- Explore Python/mod/launcher code via `codegraph` MCP instead of scanning folders, and use `context-mode` MCP for bulky server logs or command outputs.
- Admin actions: `./mc.ps1 <cmd>` (SSH wrapper) or `mc_admin.py` on the server. Watchdog restarts the instance; put it in maintenance mode before manual stop/start.
- Pack changes: edit `modpack/`, rebuild `.mrpack`, publish to `watermelonia.org/download/`, bump `CHANGELOG.md`.
- Ask before: restarting the live server with players online, deleting worlds, changing DNS/Cloudflare records, publishing launcher releases.

## Security
AMP admin password was rotated 2026-12-31 (28 random chars). It exists **only** in `gameserver:~/minecraft-watchdog/.env` (mode 600), used by the watchdog, `mc_admin.py` and the MOTD timer on the server. Your PC never needs it: admin actions go through `ssh gameserver` / `mc.ps1`. If you ever need to log into the AMP web panel, read it on the server (`ssh gameserver "grep AMP_PASSWORD ~/minecraft-watchdog/.env"`) and do not paste it into chat. To rotate again: Core/ChangeUserPassword via the AMP API (needs `TwoFactorPIN` field, empty if 2FA is off), then update that `.env` and restart `minecraft-watchdog.service`.
`SETUP_SUMMARY.md` is now secret-free, but still do not commit `.env` files.

## State
See `STATUS.md` (short, update at end of each session).

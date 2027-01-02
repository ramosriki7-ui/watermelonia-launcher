# Watermelonia Pack — Brainstorm Report

**Agents:** `pack-visionary` (creative pitches) × `pack-architect` (compatibility & performance review) — bounded 1-round each (`flash`).  
**Target:** `play.watermelonia.org` (Paper `26.4.1`, 8 GB RAM) + `WatermeloniaLauncher-Player.exe` (Fabric client).

---

## 1. The 3 Concepts

### A. Melon Porch — *Vanilla+ Cozy/Social*
- **Verdict:** **Best to start**
- **Vibe:** Silky-smooth, shader-ready hangout for late-night builds, proximity banter, and clean QoL.
- **Breakdown:**
  - *Client (Fabric):* Sodium, Iris Shaders, AppleSkin, Jade, Emotecraft *(needs server plugin to sync)*, Distant Horizons *(flag: heavy RAM/GPU, lags behind `26.4.1` updates)*
  - *Server (Paper):* Simple Voice Chat *(needs Fabric mod + open UDP port)*, BlueMap *(heavy disk/RAM on 8 GB)*

### B. Rind & Ruin — *Adventure/Chaos*
- **Verdict:** **Optional later**
- **Vibe:** High-stakes boss hunts, proximity screams, and death-counter rivalry.
- **Breakdown:**
  - *Client (Fabric):* Simple Voice Chat, Xaero's World Map
  - *Server (Paper):* AxGraves *(lightweight)*, BreweryX, BetterStructures *(new chunks only)*, MythicMobs *(flag: heavy config/RAM, risky on `26.4.1`)*

### C. Freshly Sliced — *Watermelonia Signature*
- **Verdict:** **Skip for now**
- **Vibe:** Summer-arcade Vanilla+ with custom melon gear, town rivalries, and jingles.
- **Breakdown:**
  - *Client (Fabric):* Sodium, Iris, Simple Voice Chat
  - *Server (Paper):* TAB, AudioPlayer *(SVC addon)*, mcMMO, ItemsAdder & Lands *(flag: paid, heavy, resource-pack/version-risky on `26.4.1`)*

---

## 2. Recommended `Watermelonia Pack v1.0` Starter (8 Picks)
Zero world wipe, keeps `☠ Deaths` scoreboard intact, easy for friends to sync via `https://watermelonia.org`:

### Client-Side (Fabric — published to `https://watermelonia.org/pack/manifest.json`)
| # | Mod | Why |
| :- | :--- | :--- |
| 1 | **Sodium** | FPS baseline |
| 2 | **Iris Shaders** | Optional client-side shaders |
| 3 | **Jade** | Clean block/mob HUD info |
| 4 | **AppleSkin** | Food & saturation overlay |
| 5 | **Xaero's World Map** | Cozy party navigation |
| 6 | **Simple Voice Chat** | Proximity voice chat (social core) |

### Server-Side (Paper `26.4.1` on `gameserver`)
| # | Plugin | Why |
| :- | :--- | :--- |
| 1 | **Simple Voice Chat** | Matches client mod *(requires forwarding UDP port, default `24454`)* |
| 2 | **AxGraves** | Lightweight death chests (no stressful loot loss) |
| 3 | **TAB** | `v6.3.0` supports `26.4.1`; polished tablist + preserves `☠ Deaths` |

---

## Next Steps
- Pick your favorite mix (or approve the **Recommended v1.0 Starter Pack** above).
- Once approved, **`server-admin`** can verify exact `26.4.1` Modrinth builds, install the Paper plugins on `watchdog01` (with heads-up before any restart), and publish the populated **`watermelonia-pack.json`** to `https://watermelonia.org/pack/manifest.json`.

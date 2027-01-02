# Microsoft Store Submission Cheat Sheet — `Watermelonia Launcher`

Your Partner Center identity is cryptographically verified (`PFN: Jinngapp.WatermeloniaLauncher_ephvmwvvs1kzm`) and stamped into **`launcher\publish\WatermeloniaLauncher.msix`** (`x64`, `v1.3.0.0`).

---

## 1. Ready-to-Upload Package (`Packages` Page)
Drag and drop this file directly into **Partner Center → Packages**:
- **`C:\Users\Gaap\Projects\minecraft-watermelonia\launcher\publish\WatermeloniaLauncher.msix`**

*(Do **not** self-sign it—Partner Center automatically signs it with Microsoft's trusted root certificate upon certification.)*

### Stamped Identity Values
| Field | Stamped Value |
|---|---|
| `Package/Identity/Name` | `Jinngapp.WatermeloniaLauncher` |
| `Package/Identity/Publisher` | `CN=88B40D28-95D7-4884-AD50-BFA797BBD44B` |
| `Package/Properties/PublisherDisplayName` | `Jinngapp` |
| `Architecture` | `x64` (`PE32+ 0x8664`) |
| `Version` | `1.3.0.0` |

---

## 2. Copy-Paste Fields for Partner Center

### Properties Page
- **Category:** `Utilities & tools` *(or `Gaming` → `Companion` / `Tools`)*
- **Privacy Policy URL (Live):** `https://watermelonia.org/privacy.html`
- **Website URL:** `https://watermelonia.org`
- **Support Contact Info:** `https://github.com/ramosriki7-ui/watermelonia-launcher/issues`
- **Notes for Certification (`runFullTrust` explanation — paste this box):**
  > Watermelonia Launcher is a free open-source desktop companion utility (`Windows.FullTrustApplication`) for players of the Watermelonia Minecraft NeoForge 1.21.1 community server. It requires `runFullTrust` to synchronize community modpack `.jar` files, UI resource packs, and Iris shader packs into the user's standard `%APPDATA%\.minecraft` folder and to start the user's installed official Microsoft Minecraft Launcher executable. All application settings and logs are stored strictly inside `%LOCALAPPDATA%\WatermeloniaLauncher`, and the app contains no external self-updater.

### Pricing and Availability Page
- **Base price:** `Free` (`$0.00 USD`)
- **Visibility:** `Make this product available in the Store` (or `Hidden / Direct link only` if you only want people with your `watermelonia.org` Store link to see it—both get full Microsoft SmartScreen root signing!).

### Age Ratings Page
- **Questionnaire category:** `Utility / Reference / Companion Tool` (contains no playable violence, user-to-user unmoderated chat inside the launcher itself, or purchases → rates `Everyone / PEGI 3 / IARC 3+`).

### Store Listings Page (`en-us`)
- **Description:**
  > Official companion launcher and modpack manager for the Watermelonia Minecraft NeoForge 1.21.1 server.
  >
  > Features:
  > • Automatic 1-click synchronization of the official Watermelonia Modded pack, client UI bundle, and curated Iris shader packs.
  > • Live server telemetry with real-time player count, RTT latency sparkline, and quick server presets.
  > • Built-in 3D Isometric Spawn Citadel relief viewer and 2D tactical world radar powered by live BlueMap world tiles.
  > • Local mod, resource pack, and shader pack manager with direct Modrinth browsing.
  > • Fully customizable interface with 5 live color themes, custom hex accents, Spawn Citadel artwork backdrops, and adjustable UI density.
  >
  > Note: Requires an official copy of Minecraft: Java Edition and the official Minecraft Launcher. Not an official Minecraft product. Not approved by or associated with Mojang or Microsoft.
- **Ready-to-Upload Store Artwork & `1920×1080` Screenshots:**
  - Folder: `c:\Users\Gaap\Desktop\Minecraft Admin\launcher\publish\store-listing\`
  - `Screenshot-1-Play-Telemetry.png` (`1920×1080` — Desktop screenshot)
  - `Screenshot-2-Live-3D-Map.png` (`1920×1080` — Desktop screenshot)
  - `Screenshot-3-Theme-Studio.png` (`1920×1080` — Desktop screenshot)
  - `StoreLogo-300x300.png` (`300×300`), `Poster-720x1080.png` (`720×1080`), `BoxArt-1080x1080.png` (`1080×1080`)

---

## 3. Future Updates
Whenever you bump the version (e.g. `1.4.0.0`), run:
```powershell
powershell -ExecutionPolicy Bypass -File .\launcher\build-msix.ps1 -Version "1.4.0.0"
```
and upload the new `launcher\publish\WatermeloniaLauncher.msix` in Partner Center.

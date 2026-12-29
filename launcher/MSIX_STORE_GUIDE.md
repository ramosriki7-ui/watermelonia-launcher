# Microsoft Store `$0` MSIX Packaging Guide (`WatermeloniaLauncher`)

Microsoft Store automatically signs uploaded `.msix` packages with Microsoft's root certificate for **`$0`**, completely eliminating Windows SmartScreen *"Windows protected your PC / Unknown publisher"* warnings on every Windows 10 & 11 PC.

## 1. Grab Your 3 Strings in Microsoft Partner Center
1. Open [Microsoft Partner Center — Apps and Games](https://partner.microsoft.com/dashboard/apps-and-games/overview).
2. Click **+ New product → MSIX or PWA app** and reserve your app name (e.g. **`Watermelonia Launcher`**).
3. In the left sidebar, open **Product management → Product identity** and copy these three exact values:
   - **`Package/Identity/Name`** (e.g. `12345YourPublisher.WatermeloniaLauncher`)
   - **`Package/Identity/Publisher`** (e.g. `CN=XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX`)
   - **`Package/Properties/PublisherDisplayName`** (your exact Publisher Display Name shown on that page)

## 2. Build the Ready-to-Upload `.msix`
Run this single PowerShell command (or paste those 3 values in chat and I'll stamp it for you instantly):

```powershell
powershell -ExecutionPolicy Bypass -File .\launcher\build-msix.ps1 `
  -IdentityName "PASTE_IDENTITY_NAME_HERE" `
  -Publisher "CN=PASTE_PUBLISHER_GUID_HERE" `
  -PublisherDisplayName "PASTE_PUBLISHER_DISPLAY_NAME_HERE" `
  -DisplayName "Watermelonia Launcher" `
  -Version "1.3.0.0"
```

That produces:
- `launcher\publish\WatermeloniaLauncher.msix` *(do **not** self-sign before uploading to Partner Center — Microsoft Store requires unsigned or matching-publisher `.msix` uploads and signs the package automatically upon certification).*

## 3. Store Certification Checklist (Already Built Into `STORE_EDITION`)
- **Writable AppData Storage (`%LOCALAPPDATA%\WatermeloniaLauncher`):** Inside `WindowsApps`, the install directory is read-only. `STORE_EDITION` automatically stores `launcher-settings.json`, `launcher.log`, and portable `instances/` inside `%LOCALAPPDATA%\WatermeloniaLauncher`.
- **No External `.exe` Self-Updater:** Store policy prohibits apps from replacing their own `.exe` outside the Store. `STORE_EDITION` compiles out `UpdateService` self-updating while keeping **100% live Modpack, Client UI, NeoForge 21.1.269, and Shader syncing** into `%APPDATA%\.minecraft` active!
- **`runFullTrust` Notes for Reviewers:** In Partner Center → *Submission → Properties / Notes for certification*, paste:
  > *"Watermelonia Launcher is a desktop companion utility (`Windows.FullTrustApplication`) for players of the Watermelonia Minecraft NeoForge 1.21.1 community server. It requires `runFullTrust` to synchronize community modpack `.jar` files and Iris shader packs into the user's standard `%APPDATA%\.minecraft` directory and to launch the user's installed official Minecraft Launcher executable."*

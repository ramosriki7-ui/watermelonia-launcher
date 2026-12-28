# Watermelonia Launcher — Publishing & Windows Code Signing Checklist

This guide covers publishing the open-source Watermelonia Launcher to GitHub and enabling automated Authenticode code signing via **SignPath Foundation ($0)** or **Azure Trusted Signing ($9.99/mo)**.

---

## 1. Publish Repository to GitHub

1. **Install Git** (if not installed):
   ```powershell
   winget install Git.Git
   ```
   Restart your terminal so `git` is on `PATH`.

2. **Initialize and verify what will be committed**:
   Make sure `.gitignore` excludes secrets, `.env` files, `launcher/launcher-settings.json` (if it contains local paths/preferences), `launcher/publish/`, `launcher/_qwen_audit/`, and compiled `*.exe` binaries (let GitHub Actions build release binaries cleanly).
   ```powershell
   cd "c:\Users\Gaap\Desktop\Minecraft Admin"
   git init -b main
   git status
   ```

3. **Create a public GitHub repository** (e.g., `https://github.com/<your-org-or-user>/watermelonia-launcher`).
   SignPath Foundation requires the repository to be **public**, use an **OSI-approved license** (`launcher/LICENSE` — MIT), and have **reproducible CI builds** (`.github/workflows/build-and-sign.yml`).

4. **Commit and push**:
   ```powershell
   git add launcher/src launcher/build.ps1 launcher/LICENSE launcher/README.md launcher/PUBLISHING_AND_SIGNING.md assets/watermelonia-icon.png assets/alpine-bg.jpg .github/workflows/build-and-sign.yml
   # Optional: also track companion Windows apps if you want one SignPath project to sign them too:
   # git add mission-control/MissionControl.cs assistant/LocalAssistant.cs assistant/assistant.ico
   git commit -m "Initial open-source release of Watermelonia Launcher"
   git remote add origin https://github.com/<your-org-or-user>/watermelonia-launcher.git
   git push -u origin main
   ```

5. **Confirm CI succeeds**:
   Open the **Actions** tab on GitHub and verify the `Build & Sign Watermelonia Launcher` workflow produces:
   - `WatermeloniaLauncher-Player.exe`
   - `WatermeloniaLauncher-Admin.exe`
   - Their SHA-1 and SHA-256 hashes in the workflow summary / logs.
   - *(Optional)* Trigger the workflow manually with **include_companion_apps** checked (or set repo variable `BUILD_COMPANION_APPS=true`) to also build `MissionControl.exe` and `LocalAssistant.exe`.

---

## 2. Option A: SignPath Foundation ($0 Free OSS Code Signing)

Apply at [https://signpath.org/](https://signpath.org/) (**expected review timeline: 1–2 weeks**).

### Step-by-Step Application Checklist

- [ ] Repository is **public** on GitHub.
- [ ] OSI-approved license is present (`launcher/LICENSE` — **MIT License**).
- [ ] Reproducible CI build is green on GitHub Actions (`.github/workflows/build-and-sign.yml`).
- [ ] Code Signing Policy section is published in your repo `README.md` (states who approves signing and that signed binaries are built exclusively from GitHub Actions).
- [ ] Zero secrets, tokens, or prebuilt `.exe` binaries are committed to the repo.
- [ ] Application submitted with the exact field values below.

### Exact Application Fields

| Field | Value |
| --- | --- |
| **Project Name** | Watermelonia Launcher |
| **Description** | Ad-free, open-source native Windows WPF launcher for the Watermelonia Minecraft server (`play.watermelonia.org`), plus optional Watermelonia desktop utilities. Built reproducibly with `.NET Framework 4.x csc.exe`. |
| **Project URL / Website** | `https://watermelonia.org` (or your GitHub repo URL) |
| **Repository URL** | `https://github.com/<your-org-or-user>/watermelonia-launcher` |
| **License** | MIT License (`launcher/LICENSE`) |
| **Build System / Config** | GitHub Actions — `.github/workflows/build-and-sign.yml` (`.\launcher\build.ps1 -Edition Both`) |
| **Primary Files to Sign** | `WatermeloniaLauncher-Player.exe`, `WatermeloniaLauncher-Admin.exe` |
| **Optional Companion Files** | `MissionControl.exe`, `LocalAssistant.exe` (same repo, optional `build-companion-apps` job) |
| **Artifact Type** | Portable Executable (`.exe`, Windows desktop GUI) |
| **Expected Review Timeline** | ~1–2 weeks |
| **Origin / Team** | Solo/community open-source maintainer(s) — list GitHub handles of committers |
| **Signing Policy** | Manual approval (recommended) or auto-approve for tagged releases only |
| **Code Signing Policy URL** | Link to the Code Signing Policy section in your repo `README.md` |

### Flipping `SIGNPATH_ENABLED=true` After Approval

1. In SignPath, create/confirm your:
   - **Organization** (copy the Organization GUID)
   - **Project** (slug: `watermelonia-launcher`)
   - **Artifact Configuration** (slug: `exe-zip` — ZIP archive containing `WatermeloniaLauncher-Player.exe` and `WatermeloniaLauncher-Admin.exe`; optionally add a second config `companions-exe-zip` for `MissionControl.exe` and `LocalAssistant.exe`)
   - **Signing Policy** (slug: `release-signing`)
2. In GitHub (`Settings → Secrets and variables → Actions`), add **Secret**:
   - `SIGNPATH_API_TOKEN` — API token from your SignPath CI user
3. In GitHub (`Settings → Secrets and variables → Actions → Variables`), add **Variables**:
   - `SIGNPATH_ENABLED` = `true`
   - `SIGNPATH_ORGANIZATION_ID` = `<your SignPath org GUID>`
   - `SIGNPATH_PROJECT_SLUG` = `watermelonia-launcher`
   - `SIGNPATH_SIGNING_POLICY_SLUG` = `release-signing`
   - `SIGNPATH_ARTIFACT_CONFIG_SLUG` = `exe-zip`
   - *(Optional, for companion apps)* `BUILD_COMPANION_APPS` = `true`
   - *(Optional, separate artifact config for companion apps)* `SIGNPATH_COMPANIONS_ARTIFACT_CONFIG_SLUG` = `companions-exe-zip`
4. Uncomment the two SignPath steps (`signpath/github-action-submit-signing-request@v1` and `Upload signed launcher artifacts`) in `.github/workflows/build-and-sign.yml` (and the companion apps pair if you enabled them). Both are gated behind `github.event_name != 'pull_request' && vars.SIGNPATH_ENABLED == 'true'`.
5. Push a version tag to trigger a signed release build:
   ```powershell
   git tag v1.0.0
   git push origin v1.0.0
   ```
6. Approve the signing request in the SignPath dashboard (if using manual approval) and download the signed artifact `watermelonia-launcher-signed` from the GitHub Actions run.

---

## 3. Option B: Azure Trusted Signing ($9.99/mo)

Use this if you want instant, non-OSS-gated signing with Microsoft SmartScreen reputation.

1. **Create an Azure Trusted Signing account**:
   - In the Azure Portal, search **Trusted Signing** → **Create** (choose the **Basic** tier, ~$9.99/mo).
   - Create an **Identity Validation** request (Individual or Organization — Individual uses government ID verification).
   - Once validated, create a **Certificate Profile** (Type: `Public Trust`).
2. **Assign the signer role**:
   - Grant your user or GitHub Actions Federated Identity (Service Principal) the **Trusted Signing Certificate Profile Signer** role on the Certificate Profile.
3. **Sign locally or in CI**:
   - Install **Azure Trusted Signing Client Tools** (`winget install Microsoft.TrustedSigning.ClientTools`) or use `azure/trusted-signing-action@v0` in GitHub Actions.
   - Local signing via `signtool.exe` (with a local/EV cert store thumbprint) is also supported directly by `launcher/build.ps1`:
     ```powershell
     .\launcher\build.ps1 -Edition Both -SignCertThumbprint "<SHA1_THUMBPRINT>" -TimestampUrl "http://timestamp.digicert.com"
     ```
   - To verify a signed binary:
     ```powershell
     signtool verify /pa /v .\launcher\WatermeloniaLauncher-Player.exe
     ```

---

## 4. Quick Local Verification

```powershell
# Confirm build.ps1 still runs unsigned identically (no-op when -SignCertThumbprint is omitted)
.\launcher\build.ps1 -Edition Both

# Compute SHA-1 / SHA-256 checksums for release notes
Get-FileHash .\launcher\WatermeloniaLauncher-Player.exe, .\launcher\WatermeloniaLauncher-Admin.exe -Algorithm SHA1
Get-FileHash .\launcher\WatermeloniaLauncher-Player.exe, .\launcher\WatermeloniaLauncher-Admin.exe -Algorithm SHA256
```

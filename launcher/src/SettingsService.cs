using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class SettingsService
    {
        public const string CURRENT_LAUNCHER_VERSION = "1.3.0";
#if ADMIN_EDITION
        public const string LAUNCHER_UPDATE_URL = "https://watermelonia.org/download/launcher-admin-version.json";
#else
        public const string LAUNCHER_UPDATE_URL = "https://watermelonia.org/download/launcher-version.json";
#endif
        public const string AppVersion = CURRENT_LAUNCHER_VERSION;

#if ADMIN_EDITION
        public const string EditionName = "Admin";
        public const string VersionLabel = "v" + AppVersion + " (Admin)";
        public const string AppDisplayTitle = "Watermelonia Launcher v" + AppVersion + " (Admin)";
        public const string WindowTitle = "Watermelonia Launcher (Admin)";
#elif STORE_EDITION
        public const string EditionName = "Store";
        public const string VersionLabel = "v" + AppVersion;
        public const string AppDisplayTitle = "Watermelonia Launcher v" + AppVersion + " (Store)";
        public const string WindowTitle = "Watermelonia Launcher";
#else
        public const string EditionName = "Player";
        public const string VersionLabel = "v" + AppVersion;
        public const string AppDisplayTitle = "Watermelonia Launcher v" + AppVersion;
        public const string WindowTitle = "Watermelonia Launcher";
#endif

        public const string RecommendedG1GcFlags =
            "-XX:+UnlockExperimentalVMOptions -XX:+UseG1GC -XX:G1NewSizePercent=20 -XX:G1ReservePercent=20 -XX:MaxGCPauseMillis=50 -XX:G1HeapRegionSize=32M -XX:+ParallelRefProcEnabled -XX:+DisableExplicitGC";

        private static string _cachedUserDataDir = null;

        public static string BaseDir
        {
            get
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                if (string.IsNullOrEmpty(dir))
                {
                    return Environment.CurrentDirectory;
                }
                return dir.TrimEnd('\\', '/');
            }
        }

        public static string LocalAppDataLauncherDir
        {
            get
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                if (string.IsNullOrEmpty(local))
                {
                    local = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                }
                if (string.IsNullOrEmpty(local))
                {
                    return BaseDir;
                }
                return Path.Combine(local, "WatermeloniaLauncher");
            }
        }

        /// <summary>
        /// Writable directory for launcher-settings.json, launcher.log, and portable instances.
        /// Inside MSIX / WindowsApps / Program Files (or STORE_EDITION), always resolves to %LOCALAPPDATA%\WatermeloniaLauncher.
        /// </summary>
        public static string UserDataDir
        {
            get
            {
                if (!string.IsNullOrEmpty(_cachedUserDataDir))
                {
                    return _cachedUserDataDir;
                }

#if STORE_EDITION
                string target = LocalAppDataLauncherDir;
                EnsureDirectorySafe(target);
                MigratePortableSettingsIfPresent(target);
                _cachedUserDataDir = target;
                return target;
#else
                string baseDir = BaseDir;
                if (IsProtectedInstallDir(baseDir) || !IsDirectoryWritable(baseDir))
                {
                    string fallback = LocalAppDataLauncherDir;
                    EnsureDirectorySafe(fallback);
                    MigratePortableSettingsIfPresent(fallback);
                    _cachedUserDataDir = fallback;
                    return fallback;
                }

                _cachedUserDataDir = baseDir;
                return baseDir;
#endif
            }
        }

        private static bool IsProtectedInstallDir(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return true;
            string norm = dir.Replace('/', '\\');
            if (norm.IndexOf("\\WindowsApps\\", StringComparison.OrdinalIgnoreCase) >= 0 ||
                norm.EndsWith("\\WindowsApps", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(pf) && norm.StartsWith(pf, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string pfx86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            if (!string.IsNullOrEmpty(pfx86) && norm.StartsWith(pfx86, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        private static bool IsDirectoryWritable(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) return false;
                string probe = Path.Combine(dir, ".wm-write-test-" + Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(probe, "ok", new UTF8Encoding(false));
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void EnsureDirectorySafe(string dir)
        {
            try
            {
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }
            catch { }
        }

        private static void MigratePortableSettingsIfPresent(string targetDir)
        {
            try
            {
                string destFile = Path.Combine(targetDir, "launcher-settings.json");
                if (File.Exists(destFile)) return;

                string legacyFile = Path.Combine(BaseDir, "launcher-settings.json");
                if (!string.Equals(legacyFile, destFile, StringComparison.OrdinalIgnoreCase) && File.Exists(legacyFile))
                {
                    File.Copy(legacyFile, destFile, false);
                }
            }
            catch { }
        }

        public static string SettingsFilePath
        {
            get { return Path.Combine(UserDataDir, "launcher-settings.json"); }
        }

        public static string LogFilePath
        {
            get { return Path.Combine(UserDataDir, "launcher.log"); }
        }

        public const string DefaultPackManifestUrl = "https://watermelonia.org/pack/manifest.json";

        public static string DefaultPackManifestPath
        {
            get
            {
                string userCopy = Path.Combine(UserDataDir, "watermelonia-pack.json");
                if (File.Exists(userCopy)) return userCopy;
                return Path.Combine(BaseDir, "watermelonia-pack.json");
            }
        }

        public static string InstancesDir
        {
            get { return Path.Combine(UserDataDir, "instances"); }
        }

        public static string GetDefaultMinecraftDir()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrEmpty(appData))
            {
                return UserDataDir;
            }
            return Path.Combine(appData, ".minecraft");
        }

        public static string DetectDefaultMinecraftExe()
        {
            string[] candidates = new string[]
            {
                @"C:\XboxGames\Minecraft Launcher\Content\Minecraft.exe",
                @"C:\Program Files (x86)\Minecraft Launcher\MinecraftLauncher.exe",
                @"C:\Program Files\Minecraft Launcher\MinecraftLauncher.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\MinecraftLauncher.exe")
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                try
                {
                    if (!string.IsNullOrEmpty(candidates[i]) && File.Exists(candidates[i]))
                    {
                        return candidates[i];
                    }
                }
                catch
                {
                    // Ignore access errors when probing candidate paths.
                }
            }

            return candidates[0];
        }

        public static LauncherSettings Load()
        {
            LauncherSettings defaults = new LauncherSettings();
            try
            {
                if (!File.Exists(SettingsFilePath))
                {
                    return defaults;
                }

                string raw = File.ReadAllText(SettingsFilePath, Encoding.UTF8);
                Dictionary<string, object> dict = JsonHelper.ParseObject(raw);
                if (dict == null)
                {
                    return defaults;
                }

                defaults.ServerHost = CleanString(JsonHelper.GetString(dict, "serverHost", defaults.ServerHost), defaults.ServerHost);
                int port = JsonHelper.GetInt(dict, "serverPort", defaults.ServerPort);
                defaults.ServerPort = (port >= 1 && port <= 65535) ? port : 25565;

                defaults.MinecraftExePath = CleanString(JsonHelper.GetString(dict, "minecraftExePath", defaults.MinecraftExePath), defaults.MinecraftExePath);
                defaults.ActiveInstanceDir = CleanString(JsonHelper.GetString(dict, "activeInstanceDir", defaults.ActiveInstanceDir), defaults.ActiveInstanceDir);
                defaults.SelectedProfileKey = JsonHelper.GetString(dict, "selectedProfileKey", "");

                int ram = JsonHelper.GetInt(dict, "ramGb", defaults.RamGb);
                if (ram < 2) ram = 2;
                if (ram > 16) ram = 16;
                defaults.RamGb = ram;

                string flags = JsonHelper.GetString(dict, "jvmFlags", defaults.JvmFlags);
                defaults.JvmFlags = string.IsNullOrEmpty(flags) ? RecommendedG1GcFlags : flags.Trim();

                string loader = JsonHelper.GetString(dict, "defaultLoader", defaults.DefaultLoader);
                defaults.DefaultLoader = string.IsNullOrEmpty(loader) ? "neoforge" : loader.Trim().ToLowerInvariant();

                string mcVer = JsonHelper.GetString(dict, "defaultMcVersion", defaults.DefaultMcVersion);
                defaults.DefaultMcVersion = string.IsNullOrEmpty(mcVer) ? "1.21.1" : mcVer.Trim();

#if ADMIN_EDITION
                string manifestUrl = JsonHelper.GetString(dict, "packManifestUrl", defaults.PackManifestUrl);
                defaults.PackManifestUrl = string.IsNullOrEmpty(manifestUrl) ? DefaultPackManifestUrl : manifestUrl.Trim();
#else
                defaults.PackManifestUrl = DefaultPackManifestUrl;
#endif
                defaults.AutoSyncPack = JsonHelper.GetBool(dict, "autoSyncPack", true);

                // UI Customization & Telemetry fields
                string preset = JsonHelper.GetString(dict, "themePreset", defaults.ThemePreset).Trim().ToLowerInvariant();
                if (preset == "emerald" || preset == "crimson" || preset == "alpine" || preset == "brass" || preset == "graphite")
                {
                    defaults.ThemePreset = preset;
                }

                string customHex = JsonHelper.GetString(dict, "customAccentHex", "").Trim();
                defaults.CustomAccentHex = IsValidHexColor(customHex) ? customHex.ToUpperInvariant() : "";

                string bgMode = JsonHelper.GetString(dict, "backdropMode", defaults.BackdropMode).Trim().ToLowerInvariant();
                if (bgMode == "spawn" || bgMode == "tower" || bgMode == "alpine" || bgMode == "none" || bgMode == "custom")
                {
                    defaults.BackdropMode = bgMode;
                }

                int bgOpacity = JsonHelper.GetInt(dict, "backdropOpacity", defaults.BackdropOpacity);
                if (bgOpacity < 0) bgOpacity = 0;
                if (bgOpacity > 65) bgOpacity = 65;
                defaults.BackdropOpacity = bgOpacity;

                defaults.CustomBackdropPath = JsonHelper.GetString(dict, "customBackdropPath", "").Trim();

                int scale = JsonHelper.GetInt(dict, "uiScalePercent", defaults.UiScalePercent);
                if (scale != 90 && scale != 100 && scale != 110) scale = 100;
                defaults.UiScalePercent = scale;

                defaults.CompactSidebar = JsonHelper.GetBool(dict, "compactSidebar", false);

                string launchAct = JsonHelper.GetString(dict, "launchBehavior", defaults.LaunchBehavior).Trim().ToLowerInvariant();
                if (launchAct == "keep" || launchAct == "minimize" || launchAct == "close")
                {
                    defaults.LaunchBehavior = launchAct;
                }

                defaults.AutoPingServer = JsonHelper.GetBool(dict, "autoPingServer", true);
            }
            catch
            {
                // Return defaults if config is unreadable or malformed.
            }

            return defaults;
        }

        public static void Save(LauncherSettings settings)
        {
            EnsureDirectorySafe(UserDataDir);

            Dictionary<string, object> dict = new Dictionary<string, object>();
            dict["serverHost"] = string.IsNullOrEmpty(settings.ServerHost) ? "play.watermelonia.org" : settings.ServerHost.Trim();
            dict["serverPort"] = (settings.ServerPort >= 1 && settings.ServerPort <= 65535) ? settings.ServerPort : 25565;
            dict["minecraftExePath"] = settings.MinecraftExePath == null ? "" : settings.MinecraftExePath.Trim();
            dict["activeInstanceDir"] = settings.ActiveInstanceDir == null ? GetDefaultMinecraftDir() : settings.ActiveInstanceDir.Trim();
            dict["selectedProfileKey"] = settings.SelectedProfileKey == null ? "" : settings.SelectedProfileKey;
            dict["ramGb"] = Math.Max(2, Math.Min(16, settings.RamGb));
            dict["jvmFlags"] = settings.JvmFlags == null ? RecommendedG1GcFlags : settings.JvmFlags.Trim();
            dict["defaultLoader"] = string.IsNullOrEmpty(settings.DefaultLoader) ? "neoforge" : settings.DefaultLoader.Trim().ToLowerInvariant();
            dict["defaultMcVersion"] = string.IsNullOrEmpty(settings.DefaultMcVersion) ? "1.21.1" : settings.DefaultMcVersion.Trim();
#if ADMIN_EDITION
            dict["packManifestUrl"] = string.IsNullOrEmpty(settings.PackManifestUrl) ? DefaultPackManifestUrl : settings.PackManifestUrl.Trim();
#else
            dict["packManifestUrl"] = DefaultPackManifestUrl;
#endif
            dict["autoSyncPack"] = settings.AutoSyncPack;

            dict["themePreset"] = string.IsNullOrEmpty(settings.ThemePreset) ? "emerald" : settings.ThemePreset.Trim().ToLowerInvariant();
            dict["customAccentHex"] = IsValidHexColor(settings.CustomAccentHex) ? settings.CustomAccentHex.Trim().ToUpperInvariant() : "";
            dict["backdropMode"] = string.IsNullOrEmpty(settings.BackdropMode) ? "spawn" : settings.BackdropMode.Trim().ToLowerInvariant();
            dict["backdropOpacity"] = Math.Max(0, Math.Min(65, settings.BackdropOpacity));
            dict["customBackdropPath"] = settings.CustomBackdropPath == null ? "" : settings.CustomBackdropPath.Trim();
            dict["uiScalePercent"] = (settings.UiScalePercent == 90 || settings.UiScalePercent == 110) ? settings.UiScalePercent : 100;
            dict["compactSidebar"] = settings.CompactSidebar;
            dict["launchBehavior"] = string.IsNullOrEmpty(settings.LaunchBehavior) ? "keep" : settings.LaunchBehavior.Trim().ToLowerInvariant();
            dict["autoPingServer"] = settings.AutoPingServer;

            string json = JsonHelper.SerializePretty(dict);
            string tempPath = SettingsFilePath + ".tmp";
            try
            {
                File.WriteAllText(tempPath, json, new UTF8Encoding(false));
                ReplaceFileAtomic(tempPath, SettingsFilePath);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }

        public static bool IsValidHexColor(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return false;
            string s = hex.Trim();
            if (s.Length != 7 || s[0] != '#') return false;
            for (int i = 1; i < 7; i++)
            {
                char c = s[i];
                bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!ok) return false;
            }
            return true;
        }

        public static void ReplaceFileAtomic(string tempPath, string destPath)
        {
            try
            {
                if (File.Exists(destPath))
                {
                    try
                    {
                        File.Replace(tempPath, destPath, null, true);
                        return;
                    }
                    catch
                    {
                        // Fallback when volume/filesystem does not support File.Replace.
                    }

                    File.Copy(tempPath, destPath, true);
                    try { File.Delete(tempPath); } catch { }
                }
                else
                {
                    File.Move(tempPath, destPath);
                }
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }

        private static string CleanString(string val, string fallback)
        {
            if (string.IsNullOrEmpty(val) || string.IsNullOrEmpty(val.Trim()))
            {
                return fallback;
            }
            return val.Trim();
        }
    }
}

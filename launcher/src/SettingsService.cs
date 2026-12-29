using System;
using System.Collections.Generic;
using System.IO;

namespace WatermeloniaLauncher
{
    public static class SettingsService
    {
        public const string CURRENT_LAUNCHER_VERSION = "1.2.8";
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
#else
        public const string EditionName = "Player";
        public const string VersionLabel = "v" + AppVersion;
        public const string AppDisplayTitle = "Watermelonia Launcher v" + AppVersion;
        public const string WindowTitle = "Watermelonia Launcher";
#endif

        public const string RecommendedG1GcFlags =
            "-XX:+UnlockExperimentalVMOptions -XX:+UseG1GC -XX:G1NewSizePercent=20 -XX:G1ReservePercent=20 -XX:MaxGCPauseMillis=50 -XX:G1HeapRegionSize=32M -XX:+ParallelRefProcEnabled -XX:+DisableExplicitGC";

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

        public static string SettingsFilePath
        {
            get { return Path.Combine(BaseDir, "launcher-settings.json"); }
        }

        public const string DefaultPackManifestUrl = "https://watermelonia.org/pack/manifest.json";

        public static string DefaultPackManifestPath
        {
            get { return Path.Combine(BaseDir, "watermelonia-pack.json"); }
        }

        public static string InstancesDir
        {
            get { return Path.Combine(BaseDir, "instances"); }
        }

        public static string GetDefaultMinecraftDir()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrEmpty(appData))
            {
                return BaseDir;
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

                string raw = File.ReadAllText(SettingsFilePath);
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
            }
            catch
            {
                // Return defaults if config is unreadable or malformed.
            }

            return defaults;
        }

        public static void Save(LauncherSettings settings)
        {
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

            string json = JsonHelper.SerializePretty(dict);
            string tempPath = SettingsFilePath + ".tmp";
            try
            {
                File.WriteAllText(tempPath, json, new System.Text.UTF8Encoding(false));
                ReplaceFileAtomic(tempPath, SettingsFilePath);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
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

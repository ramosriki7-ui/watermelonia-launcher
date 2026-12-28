using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class NeoForgeBootstrap
    {
        public const string NEOFORGE_VERSION = "21.1.269";
        public const string PROFILE_KEY = "watermelonia";
        public const string PROFILE_NAME = "Watermelonia Modded (1.21.1)";
        public const string VERSION_ID = "neoforge-" + NEOFORGE_VERSION;
        private const string INSTALLER_URL =
            "https://maven.neoforged.net/releases/net/neoforged/neoforge/" + NEOFORGE_VERSION + "/neoforge-" + NEOFORGE_VERSION + "-installer.jar";
        private const string ADOPTIUM_JRE21_URL =
            "https://api.adoptium.net/v3/binary/latest/21/ga/windows/x64/jre/hotspot/normal/eclipse";

        public static bool IsNeoForgeInstalled(string mcDir)
        {
            if (string.IsNullOrEmpty(mcDir)) return false;
            string jsonPath = Path.Combine(mcDir, "versions", VERSION_ID, VERSION_ID + ".json");
            return File.Exists(jsonPath);
        }

        public static void EnsureWatermeloniaProfile(string mcDir, int ramGb)
        {
            if (string.IsNullOrEmpty(mcDir)) return;
            string profilesPath = Path.Combine(mcDir, "launcher_profiles.json");
            if (!File.Exists(profilesPath)) return;

            try
            {
                string raw = File.ReadAllText(profilesPath, Encoding.UTF8);
                Dictionary<string, object> root = JsonHelper.ParseObject(raw);
                if (root == null) return;
                Dictionary<string, object> profiles = JsonHelper.GetDict(root, "profiles");
                if (profiles == null)
                {
                    profiles = new Dictionary<string, object>();
                    root["profiles"] = profiles;
                }

                Dictionary<string, object> existing = null;
                if (profiles.ContainsKey(PROFILE_KEY))
                {
                    existing = profiles[PROFILE_KEY] as Dictionary<string, object>;
                }

                string desiredVersion = VERSION_ID;
                string existingVer = existing == null ? "" : JsonHelper.GetString(existing, "lastVersionId", "");
                if (existing != null && string.Equals(existingVer, desiredVersion, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                File.Copy(profilesPath, profilesPath + ".bak", true);

                Dictionary<string, object> entry = existing ?? new Dictionary<string, object>();
                entry["name"] = PROFILE_NAME;
                entry["type"] = "custom";
                entry["lastVersionId"] = desiredVersion;
                if (!entry.ContainsKey("created"))
                {
                    entry["created"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                }
                entry["lastUsed"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                entry["javaArgs"] = ProfileService.BuildMemoryArgs(Math.Max(6, ramGb), SettingsService.RecommendedG1GcFlags);
                entry["icon"] = "Melon";
                profiles[PROFILE_KEY] = entry;

                string tmp = profilesPath + ".watermelonia.tmp";
                File.WriteAllText(tmp, JsonHelper.SerializePretty(root), new UTF8Encoding(false));
                SettingsService.ReplaceFileAtomic(tmp, profilesPath);
            }
            catch
            {
                // Best-effort profile setup; never block launcher startup.
            }
        }

        public static string FindJavaExe(string mcDir)
        {
            List<string> candidates = new List<string>();

            // 1. Portable runtime downloaded by Watermelonia Launcher
            string portableRoot = Path.Combine(mcDir, "watermelonia-runtime");
            TryAddJavaUnder(portableRoot, candidates);

            // 2. JAVA_HOME
            string javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrEmpty(javaHome))
            {
                candidates.Add(Path.Combine(javaHome, "bin", "java.exe"));
            }

            // 3. Common Windows JDK/JRE folders
            string[] roots = new string[]
            {
                @"C:\Program Files\Eclipse Adoptium",
                @"C:\Program Files\Java",
                @"C:\Program Files\Microsoft",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Packages\Microsoft.4297127D64EC6_8wekyb3d8bbwe\LocalCache\Local\runtime")
            };
            for (int i = 0; i < roots.Length; i++)
            {
                TryAddJavaUnder(roots[i], candidates);
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                try
                {
                    if (!string.IsNullOrEmpty(candidates[i]) && File.Exists(candidates[i]))
                    {
                        return candidates[i];
                    }
                }
                catch { }
            }

            // 4. PATH lookup
            string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
            string[] dirs = pathEnv.Split(';');
            for (int i = 0; i < dirs.Length; i++)
            {
                try
                {
                    string d = dirs[i].Trim();
                    if (d.Length > 0)
                    {
                        string p = Path.Combine(d, "java.exe");
                        if (File.Exists(p)) return p;
                    }
                }
                catch { }
            }
            return null;
        }

        private static void TryAddJavaUnder(string root, List<string> target)
        {
            try
            {
                if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) return;
                string[] found = Directory.GetFiles(root, "java.exe", SearchOption.AllDirectories);
                for (int i = 0; i < found.Length; i++)
                {
                    target.Add(found[i]);
                }
            }
            catch { }
        }

        public static string EnsureJava21(string mcDir, Action<string> onStatus)
        {
            string existing = FindJavaExe(mcDir);
            if (!string.IsNullOrEmpty(existing)) return existing;

            if (onStatus != null) onStatus("Downloading Java 21 runtime (first-time setup)...");
            string runtimeDir = Path.Combine(mcDir, "watermelonia-runtime");
            Directory.CreateDirectory(runtimeDir);
            string zipPath = Path.Combine(runtimeDir, "temurin21-jre.zip");

            DownloadFile(ADOPTIUM_JRE21_URL, zipPath);
            if (onStatus != null) onStatus("Extracting Java 21 runtime...");
            ZipFile.ExtractToDirectory(zipPath, runtimeDir);
            try { File.Delete(zipPath); } catch { }

            string installed = FindJavaExe(mcDir);
            if (string.IsNullOrEmpty(installed))
            {
                throw new InvalidOperationException("Java 21 extraction completed but java.exe was not found.");
            }
            return installed;
        }

        public static bool InstallNeoForgeIfMissing(string mcDir, Action<string> onStatus)
        {
            if (IsNeoForgeInstalled(mcDir)) return false;

            string javaExe = EnsureJava21(mcDir, onStatus);
            if (onStatus != null) onStatus("Downloading NeoForge " + NEOFORGE_VERSION + " installer...");

            string cacheDir = Path.Combine(mcDir, "watermelonia-runtime");
            Directory.CreateDirectory(cacheDir);
            string installerPath = Path.Combine(cacheDir, "neoforge-" + NEOFORGE_VERSION + "-installer.jar");
            DownloadFile(INSTALLER_URL, installerPath);

            if (onStatus != null) onStatus("Installing NeoForge " + NEOFORGE_VERSION + " (may take 30-60s)...");
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = javaExe;
            psi.Arguments = "-jar \"" + installerPath + "\" --installClient \"" + mcDir + "\"";
            psi.WorkingDirectory = cacheDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;

            using (Process proc = Process.Start(psi))
            {
                if (proc == null)
                {
                    throw new InvalidOperationException("Failed to start NeoForge installer.");
                }
                string stdOut = proc.StandardOutput.ReadToEnd();
                string stdErr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                if (proc.ExitCode != 0)
                {
                    string tail = string.IsNullOrEmpty(stdErr) ? stdOut : stdErr;
                    if (tail.Length > 200) tail = tail.Substring(tail.Length - 200);
                    throw new InvalidOperationException("NeoForge installer exited with code " + proc.ExitCode + ": " + tail.Trim());
                }
            }

            try { File.Delete(installerPath); } catch { }
            return IsNeoForgeInstalled(mcDir);
        }

        private static void DownloadFile(string url, string destPath)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string tmp = destPath + ".part";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.AllowAutoRedirect = true;
            req.UserAgent = "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION;
            req.Timeout = 180000;
            req.ReadWriteTimeout = 180000;

            using (WebResponse resp = req.GetResponse())
            using (Stream input = resp.GetResponseStream())
            using (FileStream output = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] buf = new byte[65536];
                int n;
                while ((n = input.Read(buf, 0, buf.Length)) > 0)
                {
                    output.Write(buf, 0, n);
                }
            }
            SettingsService.ReplaceFileAtomic(tmp, destPath);
        }
    }
}

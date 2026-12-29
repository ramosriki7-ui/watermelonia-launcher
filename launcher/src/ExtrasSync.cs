using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class ExtrasSync
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public const string ClientUiManifestUrl = "https://watermelonia.org/pack/extras/watermelonia-client-ui.json";
        public const string ClientUiBundleUrl = "https://watermelonia.org/pack/extras/watermelonia-client-ui.zip";
        public const string ClientUiVersionMarker = ".watermelonia-ui-version";
        public const string WatermeloniaUiPackEntry = "file/Watermelonia-UI.zip";
        public const string DefaultShaderFileName = "ComplementaryReimagined_r5.10.1.zip";

        private static string LauncherUserAgent
        {
            get { return "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION + " (https://play.watermelonia.org)"; }
        }

        private class ExtraAsset
        {
            public string SubFolder;
            public string FileName;
            public string ModrinthSlug;
            public string DownloadUrl;
            public string ExpectedSha1;
            public string Label;
        }

        private static readonly ExtraAsset[] DefaultAssets = new ExtraAsset[]
        {
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "ComplementaryReimagined_r5.10.1.zip",
                ModrinthSlug = "complementary-reimagined",
                DownloadUrl = "https://cdn.modrinth.com/data/HVnmMxH1/versions/fokAwHpM/ComplementaryReimagined_r5.10.1.zip",
                ExpectedSha1 = "7fc947d1e7032616e39d6adf8a7c5e6fc171b807",
                Label = "Complementary Reimagined shader"
            },
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "ComplementaryUnbound_r5.10.1.zip",
                ModrinthSlug = "complementary-unbound",
                DownloadUrl = "https://cdn.modrinth.com/data/R6NEzAwj/versions/6R8q1g3h/ComplementaryUnbound_r5.10.1.zip",
                ExpectedSha1 = "25b3b06a6101c1e401e1d4074beaa9b23fe77cc5",
                Label = "Complementary Unbound shader"
            },
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "BSL_v10.1.10.zip",
                ModrinthSlug = "bsl-shaders",
                DownloadUrl = "https://cdn.modrinth.com/data/Q1vvjJYV/versions/7va59jcf/BSL_v10.1.10.zip",
                ExpectedSha1 = "c9e4e5a1b3be923201347335a8e3fbd152b4147e",
                Label = "BSL Shaders"
            },
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "MakeUp-UltraFast-9.6c.zip",
                ModrinthSlug = "makeup-ultra-fast-shaders",
                DownloadUrl = "https://cdn.modrinth.com/data/izsIPI7a/versions/ymrhTBZ7/MakeUp-UltraFast-9.6c.zip",
                ExpectedSha1 = "57b04255bfc188959785c4404c95491aebb6d28d",
                Label = "MakeUp - Ultra Fast shader"
            },
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "Solas Shader V3.10.zip",
                ModrinthSlug = "solas-shader",
                DownloadUrl = "https://cdn.modrinth.com/data/EpQFjzrQ/versions/wRYuBRyE/Solas%20Shader%20V3.10.zip",
                ExpectedSha1 = "534929871c21c286619e15e3eecc5b6a8ebcd8ce",
                Label = "Solas Shader"
            },
            new ExtraAsset
            {
                SubFolder = "resourcepacks",
                FileName = "Faithful 32x - 1.21.1.zip",
                ModrinthSlug = "faithful-32x",
                DownloadUrl = "https://cdn.modrinth.com/data/w0TnApE3/versions/bM7dP3rV/Faithful%2032x%20-%201.21.1.zip",
                ExpectedSha1 = "",
                Label = "Faithful 32x resource pack"
            }
        };

        public static void SyncRecommendedPacksAndDefaults(string instanceDir, Action<string> onStatus)
        {
            if (string.IsNullOrEmpty(instanceDir)) return;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            // 1. Sync Watermelonia Client UI bundle (FancyMenu, Drippy Loading Screen, Watermelonia-UI.zip, optimization configs)
            SyncClientUiBundle(instanceDir, onStatus);

            // 2. Sync all 5 curated Shaders + recommended resource packs
            for (int i = 0; i < DefaultAssets.Length; i++)
            {
                ExtraAsset a = DefaultAssets[i];
                try
                {
                    string folder = Path.Combine(instanceDir, a.SubFolder);
                    Directory.CreateDirectory(folder);
                    string dest = Path.Combine(folder, a.FileName);
                    if (File.Exists(dest) && new FileInfo(dest).Length > 1024)
                    {
                        if (string.IsNullOrEmpty(a.ExpectedSha1) ||
                            string.Equals(PackSyncService.ComputeSha1(dest), a.ExpectedSha1, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                    }
                    if (onStatus != null) onStatus("Downloading " + a.Label + "...");
                    DownloadAssetWithFallback(a, dest);
                }
                catch
                {
                    // Non-fatal: never block launch if an optional pack download fails.
                }
            }

            // 3. Apply sensible defaults & ensure Watermelonia-UI.zip and Complementary Reimagined are active
            ApplyDefaultOptionsAndResourcePacks(instanceDir);
            ApplyDefaultIrisIfMissing(instanceDir);
        }

        private static void SyncClientUiBundle(string instanceDir, Action<string> onStatus)
        {
            string tmpZip = Path.Combine(instanceDir, ".watermelonia-client-ui.zip.part");
            try
            {
                string remoteVersion = "4.0.0";
                string remoteSha1 = "";
                string downloadUrl = ClientUiBundleUrl;

                try
                {
                    HttpWebRequest mreq = (HttpWebRequest)WebRequest.Create(ClientUiManifestUrl);
                    mreq.Method = "GET";
                    mreq.UserAgent = LauncherUserAgent;
                    mreq.Accept = "application/json";
                    mreq.Timeout = 12000;
                    mreq.ReadWriteTimeout = 12000;
                    mreq.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                    using (HttpWebResponse mresp = (HttpWebResponse)mreq.GetResponse())
                    using (StreamReader sr = new StreamReader(mresp.GetResponseStream(), Encoding.UTF8))
                    {
                        string raw = sr.ReadToEnd();
                        Dictionary<string, object> dict = JsonHelper.ParseObject(raw);
                        if (dict != null)
                        {
                            remoteVersion = JsonHelper.GetString(dict, "version", remoteVersion).Trim();
                            remoteSha1 = JsonHelper.GetString(dict, "sha1", "").Trim().ToLowerInvariant();
                            string manifestUrl = JsonHelper.GetString(dict, "url", "").Trim();
                            if (!string.IsNullOrEmpty(manifestUrl))
                            {
                                downloadUrl = manifestUrl;
                            }
                        }
                    }
                }
                catch
                {
                    // If manifest endpoint is temporarily unreachable and local UI files already exist, skip gracefully.
                    if (AreCoreClientUiFilesPresent(instanceDir))
                    {
                        return;
                    }
                }

                string expectedMarker = string.IsNullOrEmpty(remoteSha1)
                    ? remoteVersion
                    : (remoteVersion + ":" + remoteSha1);

                string markerPath = Path.Combine(instanceDir, ClientUiVersionMarker);
                if (File.Exists(markerPath) && AreCoreClientUiFilesPresent(instanceDir))
                {
                    string localMarker = File.ReadAllText(markerPath, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(localMarker) &&
                        string.Equals(localMarker, expectedMarker, StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                if (onStatus != null)
                {
                    onStatus("Syncing Watermelonia UI & Loading Screen...");
                }

                DownloadFileToTemp(downloadUrl, tmpZip, 60000);

                string actualSha1 = PackSyncService.ComputeSha1(tmpZip);
                if (!string.IsNullOrEmpty(remoteSha1) &&
                    !string.Equals(actualSha1, remoteSha1, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("Client UI bundle SHA-1 mismatch.");
                }

                ExtractZipSafely(tmpZip, instanceDir);

                try { if (File.Exists(tmpZip)) File.Delete(tmpZip); } catch { }

                string finalMarker = string.IsNullOrEmpty(remoteSha1)
                    ? (remoteVersion + ":" + actualSha1)
                    : expectedMarker;
                WriteTextAtomicNoBom(markerPath, finalMarker + "\n");
            }
            catch
            {
                try { if (File.Exists(tmpZip)) File.Delete(tmpZip); } catch { }
            }
        }

        private static bool AreCoreClientUiFilesPresent(string instanceDir)
        {
            string uiPack = Path.Combine(instanceDir, Path.Combine("resourcepacks", "Watermelonia-UI.zip"));
            string titleLayout = Path.Combine(instanceDir, Path.Combine("config", Path.Combine("fancymenu", Path.Combine("customization", "watermelonia_title_screen.txt"))));
            string drippyOpts = Path.Combine(instanceDir, Path.Combine("config", Path.Combine("drippyloadingscreen", "options.txt")));
            return File.Exists(uiPack) && File.Exists(titleLayout) && File.Exists(drippyOpts);
        }

        private static void ExtractZipSafely(string zipPath, string destinationDir)
        {
            string fullRoot = Path.GetFullPath(destinationDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                              + Path.DirectorySeparatorChar;

            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                for (int i = 0; i < archive.Entries.Count; i++)
                {
                    ZipArchiveEntry entry = archive.Entries[i];
                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        continue;
                    }

                    string relPath = entry.FullName.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                    string targetPath = Path.GetFullPath(Path.Combine(fullRoot, relPath));
                    if (!targetPath.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string parentDir = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrEmpty(parentDir) && !Directory.Exists(parentDir))
                    {
                        Directory.CreateDirectory(parentDir);
                    }

                    string tmpEntry = targetPath + ".uitmp";
                    try
                    {
                        using (Stream input = entry.Open())
                        using (FileStream output = new FileStream(tmpEntry, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            byte[] buf = new byte[65536];
                            int n;
                            while ((n = input.Read(buf, 0, buf.Length)) > 0)
                            {
                                output.Write(buf, 0, n);
                            }
                        }
                        SettingsService.ReplaceFileAtomic(tmpEntry, targetPath);
                    }
                    catch
                    {
                        try { if (File.Exists(tmpEntry)) File.Delete(tmpEntry); } catch { }
                        throw;
                    }
                }
            }
        }

        private static void DownloadAssetWithFallback(ExtraAsset asset, string destPath)
        {
            string tmp = destPath + ".part";
            bool downloadedPinned = false;

            if (!string.IsNullOrEmpty(asset.DownloadUrl))
            {
                try
                {
                    DownloadFileToTemp(asset.DownloadUrl, tmp, 60000);
                    if (string.IsNullOrEmpty(asset.ExpectedSha1) ||
                        string.Equals(PackSyncService.ComputeSha1(tmp), asset.ExpectedSha1, StringComparison.OrdinalIgnoreCase))
                    {
                        downloadedPinned = true;
                    }
                }
                catch
                {
                    try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                }
            }

            if (!downloadedPinned && !string.IsNullOrEmpty(asset.ModrinthSlug))
            {
                string fallbackUrl = ResolveLatestModrinthFileUrl(asset.ModrinthSlug, asset.SubFolder != "shaderpacks");
                if (string.IsNullOrEmpty(fallbackUrl))
                {
                    throw new IOException("Could not resolve download URL for " + asset.FileName);
                }
                DownloadFileToTemp(fallbackUrl, tmp, 60000);
            }

            SettingsService.ReplaceFileAtomic(tmp, destPath);
        }

        private static string ResolveLatestModrinthFileUrl(string slug, bool filterGameVersion)
        {
            try
            {
                string api = filterGameVersion
                    ? "https://api.modrinth.com/v2/project/" + slug + "/version?game_versions=%5B%221.21.1%22%5D"
                    : "https://api.modrinth.com/v2/project/" + slug + "/version";

                HttpWebRequest areq = (HttpWebRequest)WebRequest.Create(api);
                areq.UserAgent = LauncherUserAgent;
                areq.Timeout = 12000;
                areq.ReadWriteTimeout = 12000;
                areq.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                using (WebResponse aresp = areq.GetResponse())
                using (StreamReader sr = new StreamReader(aresp.GetResponseStream(), Encoding.UTF8))
                {
                    string raw = sr.ReadToEnd();
                    int urlIdx = raw.IndexOf("\"url\":\"https://cdn.modrinth.com/", StringComparison.OrdinalIgnoreCase);
                    if (urlIdx >= 0)
                    {
                        int start = urlIdx + 7;
                        int end = raw.IndexOf('"', start);
                        if (end > start)
                        {
                            return raw.Substring(start, end - start);
                        }
                    }
                }
            }
            catch { }

            return "";
        }

        private static void DownloadFileToTemp(string url, string tmpPath, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = LauncherUserAgent;
            req.AllowAutoRedirect = true;
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (WebResponse resp = req.GetResponse())
            using (Stream input = resp.GetResponseStream())
            using (FileStream output = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] buf = new byte[65536];
                int n;
                while ((n = input.Read(buf, 0, buf.Length)) > 0)
                {
                    output.Write(buf, 0, n);
                }
            }
        }

        private static void ApplyDefaultOptionsAndResourcePacks(string instanceDir)
        {
            try
            {
                string optPath = Path.Combine(instanceDir, "options.txt");
                bool hasUiZip = File.Exists(Path.Combine(instanceDir, Path.Combine("resourcepacks", "Watermelonia-UI.zip")));
                bool hasFaithful = File.Exists(Path.Combine(instanceDir, Path.Combine("resourcepacks", "Faithful 32x - 1.21.1.zip")));

                List<string> defaultPacks = new List<string>();
                defaultPacks.Add("\"vanilla\"");
                defaultPacks.Add("\"mod_resources\"");
                if (hasFaithful)
                {
                    defaultPacks.Add("\"file/Faithful 32x - 1.21.1.zip\"");
                }
                if (hasUiZip)
                {
                    defaultPacks.Add("\"" + WatermeloniaUiPackEntry + "\"");
                }

                Dictionary<string, string> defaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                defaults["renderDistance"] = "12";
                defaults["simulationDistance"] = "8";
                defaults["maxFps"] = "144";
                defaults["autoJump"] = "false";
                defaults["guiScale"] = "2";
                defaults["darkMojangStudiosBackground"] = "true";
                defaults["soundCategory_music"] = "0.25";
                defaults["resourcePacks"] = "[" + string.Join(",", defaultPacks.ToArray()) + "]";

                List<string> lines = new List<string>();
                HashSet<string> present = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                bool changed = false;

                if (File.Exists(optPath))
                {
                    string[] existing = File.ReadAllLines(optPath, Encoding.UTF8);
                    for (int i = 0; i < existing.Length; i++)
                    {
                        string ln = existing[i];
                        int colon = ln.IndexOf(':');
                        if (colon > 0)
                        {
                            string key = ln.Substring(0, colon).Trim();
                            present.Add(key);

                            if (hasUiZip && string.Equals(key, "resourcePacks", StringComparison.OrdinalIgnoreCase))
                            {
                                string val = ln.Substring(colon + 1).Trim();
                                string updatedVal = EnsurePackInResourcePacksArray(val, WatermeloniaUiPackEntry);
                                if (!string.Equals(val, updatedVal, StringComparison.Ordinal))
                                {
                                    ln = "resourcePacks:" + updatedVal;
                                    changed = true;
                                }
                            }
                        }
                        lines.Add(ln);
                    }
                }

                foreach (KeyValuePair<string, string> kv in defaults)
                {
                    if (!present.Contains(kv.Key))
                    {
                        lines.Add(kv.Key + ":" + kv.Value);
                        changed = true;
                    }
                }

                if (changed)
                {
                    File.WriteAllLines(optPath, lines.ToArray(), Utf8NoBom);
                }
            }
            catch { }
        }

        private static string EnsurePackInResourcePacksArray(string rawArray, string packEntry)
        {
            if (string.IsNullOrEmpty(rawArray))
            {
                return "[\"vanilla\",\"mod_resources\",\"" + packEntry + "\"]";
            }
            if (rawArray.IndexOf(packEntry, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return rawArray;
            }
            int closeBracket = rawArray.LastIndexOf(']');
            if (closeBracket <= 0)
            {
                return "[\"vanilla\",\"mod_resources\",\"" + packEntry + "\"]";
            }

            string inner = rawArray.Substring(0, closeBracket).TrimEnd();
            if (inner.EndsWith("[", StringComparison.Ordinal))
            {
                return inner + "\"vanilla\",\"mod_resources\",\"" + packEntry + "\"]";
            }
            return inner + ",\"" + packEntry + "\"]";
        }

        private static void ApplyDefaultIrisIfMissing(string instanceDir)
        {
            try
            {
                string cfgDir = Path.Combine(instanceDir, "config");
                Directory.CreateDirectory(cfgDir);
                string irisPath = Path.Combine(cfgDir, "iris.properties");
                if (File.Exists(irisPath)) return;

                string shaderPath = Path.Combine(instanceDir, Path.Combine("shaderpacks", DefaultShaderFileName));
                if (!File.Exists(shaderPath)) return;

                string body = "enableShaders=true\nshaderPack=" + DefaultShaderFileName + "\n";
                WriteTextAtomicNoBom(irisPath, body);
            }
            catch { }
        }

        public class ShaderChoice
        {
            public string Label { get; set; }
            public string FileName { get; set; }
            public bool EnableShaders { get; set; }

            public override string ToString()
            {
                return Label;
            }
        }

        public static List<ShaderChoice> ListAvailableShaderChoices(string instanceDir)
        {
            List<ShaderChoice> list = new List<ShaderChoice>();
            list.Add(new ShaderChoice { Label = "Shaders Off (Max FPS)", FileName = "", EnableShaders = false });

            Dictionary<string, string> friendlyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            friendlyNames["ComplementaryReimagined_r5.10.1.zip"] = "Complementary Reimagined (Recommended)";
            friendlyNames["ComplementaryUnbound_r5.10.1.zip"] = "Complementary Unbound";
            friendlyNames["BSL_v10.1.10.zip"] = "BSL Shaders";
            friendlyNames["MakeUp-UltraFast-9.6c.zip"] = "MakeUp - Ultra Fast (Low-End GPU)";
            friendlyNames["Solas Shader V3.10.zip"] = "Solas Shader (Atmospheric)";

            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] orderedDefaults = new string[]
            {
                "ComplementaryReimagined_r5.10.1.zip",
                "ComplementaryUnbound_r5.10.1.zip",
                "BSL_v10.1.10.zip",
                "MakeUp-UltraFast-9.6c.zip",
                "Solas Shader V3.10.zip"
            };

            for (int i = 0; i < orderedDefaults.Length; i++)
            {
                string fn = orderedDefaults[i];
                seen.Add(fn);
                list.Add(new ShaderChoice
                {
                    Label = friendlyNames[fn],
                    FileName = fn,
                    EnableShaders = true
                });
            }

            try
            {
                if (!string.IsNullOrEmpty(instanceDir))
                {
                    string shDir = Path.Combine(instanceDir, "shaderpacks");
                    if (Directory.Exists(shDir))
                    {
                        string[] zips = Directory.GetFiles(shDir, "*.zip");
                        Array.Sort(zips, StringComparer.OrdinalIgnoreCase);
                        for (int i = 0; i < zips.Length; i++)
                        {
                            string fn = Path.GetFileName(zips[i]);
                            if (!string.IsNullOrEmpty(fn) && !seen.Contains(fn))
                            {
                                seen.Add(fn);
                                list.Add(new ShaderChoice
                                {
                                    Label = Path.GetFileNameWithoutExtension(fn),
                                    FileName = fn,
                                    EnableShaders = true
                                });
                            }
                        }
                    }
                }
            }
            catch { }

            return list;
        }

        public static void ReadActiveIrisShader(string instanceDir, out bool enabled, out string shaderFile)
        {
            enabled = true;
            shaderFile = DefaultShaderFileName;
            try
            {
                if (string.IsNullOrEmpty(instanceDir)) return;
                string irisPath = Path.Combine(Path.Combine(instanceDir, "config"), "iris.properties");
                if (!File.Exists(irisPath)) return;

                string[] lines = File.ReadAllLines(irisPath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string ln = lines[i].Trim();
                    if (ln.StartsWith("#") || ln.Length == 0) continue;
                    int eq = ln.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = ln.Substring(0, eq).Trim();
                    string v = ln.Substring(eq + 1).Trim();
                    if (string.Equals(k, "enableShaders", StringComparison.OrdinalIgnoreCase))
                    {
                        enabled = string.Equals(v, "true", StringComparison.OrdinalIgnoreCase);
                    }
                    else if (string.Equals(k, "shaderPack", StringComparison.OrdinalIgnoreCase))
                    {
                        shaderFile = v;
                    }
                }
            }
            catch { }
        }

        public static void WriteActiveIrisShader(string instanceDir, bool enableShaders, string shaderFileName)
        {
            if (string.IsNullOrEmpty(instanceDir)) return;
            string cfgDir = Path.Combine(instanceDir, "config");
            Directory.CreateDirectory(cfgDir);
            string irisPath = Path.Combine(cfgDir, "iris.properties");

            List<string> outLines = new List<string>();
            bool wroteEnable = false;
            bool wrotePack = false;

            if (File.Exists(irisPath))
            {
                string[] existing = File.ReadAllLines(irisPath, Encoding.UTF8);
                for (int i = 0; i < existing.Length; i++)
                {
                    string ln = existing[i];
                    string trimmed = ln.Trim();
                    if (!trimmed.StartsWith("#"))
                    {
                        int eq = trimmed.IndexOf('=');
                        if (eq > 0)
                        {
                            string k = trimmed.Substring(0, eq).Trim();
                            if (string.Equals(k, "enableShaders", StringComparison.OrdinalIgnoreCase))
                            {
                                outLines.Add("enableShaders=" + (enableShaders ? "true" : "false"));
                                wroteEnable = true;
                                continue;
                            }
                            if (string.Equals(k, "shaderPack", StringComparison.OrdinalIgnoreCase))
                            {
                                if (!string.IsNullOrEmpty(shaderFileName))
                                {
                                    outLines.Add("shaderPack=" + shaderFileName);
                                }
                                else
                                {
                                    outLines.Add(ln);
                                }
                                wrotePack = true;
                                continue;
                            }
                        }
                    }
                    outLines.Add(ln);
                }
            }

            if (!wroteEnable)
            {
                outLines.Add("enableShaders=" + (enableShaders ? "true" : "false"));
            }
            if (!wrotePack && !string.IsNullOrEmpty(shaderFileName))
            {
                outLines.Add("shaderPack=" + shaderFileName);
            }

            WriteTextAtomicNoBom(irisPath, string.Join("\n", outLines.ToArray()) + "\n");
        }

        private static void WriteTextAtomicNoBom(string destPath, string content)
        {
            string tmp = destPath + ".tmp";
            try
            {
                File.WriteAllText(tmp, content, Utf8NoBom);
                SettingsService.ReplaceFileAtomic(tmp, destPath);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }
        }
    }
}

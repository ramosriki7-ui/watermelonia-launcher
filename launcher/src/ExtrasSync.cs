using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class ExtrasSync
    {
        private class ExtraAsset
        {
            public string SubFolder;
            public string FileName;
            public string DownloadUrl;
            public string Label;
        }

        private static readonly ExtraAsset[] DefaultAssets = new ExtraAsset[]
        {
            new ExtraAsset
            {
                SubFolder = "shaderpacks",
                FileName = "ComplementaryReimagined_r5.10.1.zip",
                DownloadUrl = "https://cdn.modrinth.com/data/HVnmMxH1/versions/9v8z5X5a/ComplementaryReimagined_r5.10.1.zip",
                Label = "Complementary Reimagined shader"
            },
            new ExtraAsset
            {
                SubFolder = "resourcepacks",
                FileName = "Faithful 32x - 1.21.1.zip",
                DownloadUrl = "https://cdn.modrinth.com/data/w0TnApE3/versions/bM7dP3rV/Faithful%2032x%20-%201.21.1.zip",
                Label = "Faithful 32x resource pack"
            }
        };

        public static void SyncRecommendedPacksAndDefaults(string instanceDir, Action<string> onStatus)
        {
            if (string.IsNullOrEmpty(instanceDir)) return;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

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
                        continue;
                    }
                    if (onStatus != null) onStatus("Downloading " + a.Label + "...");
                    DownloadModrinthFallback(a, dest);
                }
                catch
                {
                    // Non-fatal: never block launch if an optional pack download fails.
                }
            }

            ApplyDefaultOptionsIfMissing(instanceDir);
            ApplyDefaultIrisIfMissing(instanceDir);
        }

        private static void DownloadModrinthFallback(ExtraAsset asset, string destPath)
        {
            string url = asset.DownloadUrl;
            try
            {
                // Query Modrinth API for the live canonical URL in case a pinned version URL rotates.
                string slug = asset.SubFolder == "shaderpacks" ? "complementary-reimagined" : "faithful-32x";
                string api = asset.SubFolder == "shaderpacks"
                    ? "https://api.modrinth.com/v2/project/" + slug + "/version"
                    : "https://api.modrinth.com/v2/project/" + slug + "/version?game_versions=%5B%221.21.1%22%5D";

                HttpWebRequest areq = (HttpWebRequest)WebRequest.Create(api);
                areq.UserAgent = "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION;
                areq.Timeout = 12000;
                using (WebResponse aresp = areq.GetResponse())
                using (StreamReader sr = new StreamReader(aresp.GetResponseStream(), Encoding.UTF8))
                {
                    string raw = sr.ReadToEnd();
                    int urlIdx = raw.IndexOf("\"url\":\"https://cdn.modrinth.com/", StringComparison.OrdinalIgnoreCase);
                    if (urlIdx >= 0)
                    {
                        int start = urlIdx + 7;
                        int end = raw.IndexOf('"', start);
                        if (end > start) url = raw.Substring(start, end - start);
                    }
                }
            }
            catch { }

            string tmp = destPath + ".part";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION;
            req.AllowAutoRedirect = true;
            req.Timeout = 60000;
            req.ReadWriteTimeout = 60000;
            using (WebResponse resp = req.GetResponse())
            using (Stream input = resp.GetResponseStream())
            using (FileStream output = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] buf = new byte[65536];
                int n;
                while ((n = input.Read(buf, 0, buf.Length)) > 0) output.Write(buf, 0, n);
            }
            SettingsService.ReplaceFileAtomic(tmp, destPath);
        }

        private static void ApplyDefaultOptionsIfMissing(string instanceDir)
        {
            try
            {
                string optPath = Path.Combine(instanceDir, "options.txt");
                Dictionary<string, string> defaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                defaults["renderDistance"] = "12";
                defaults["simulationDistance"] = "8";
                defaults["maxFps"] = "144";
                defaults["autoJump"] = "false";
                defaults["guiScale"] = "2";
                defaults["soundCategory_music"] = "0.25";
                defaults["resourcePacks"] = "[\"vanilla\",\"mod_resources\",\"file/Faithful 32x - 1.21.1.zip\"]";

                List<string> lines = new List<string>();
                HashSet<string> present = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (File.Exists(optPath))
                {
                    string[] existing = File.ReadAllLines(optPath, Encoding.UTF8);
                    for (int i = 0; i < existing.Length; i++)
                    {
                        string ln = existing[i];
                        lines.Add(ln);
                        int colon = ln.IndexOf(':');
                        if (colon > 0) present.Add(ln.Substring(0, colon).Trim());
                    }
                }

                bool added = false;
                foreach (KeyValuePair<string, string> kv in defaults)
                {
                    if (!present.Contains(kv.Key))
                    {
                        lines.Add(kv.Key + ":" + kv.Value);
                        added = true;
                    }
                }
                if (added)
                {
                    File.WriteAllLines(optPath, lines.ToArray(), new UTF8Encoding(false));
                }
            }
            catch { }
        }

        private static void ApplyDefaultIrisIfMissing(string instanceDir)
        {
            try
            {
                string cfgDir = Path.Combine(instanceDir, "config");
                Directory.CreateDirectory(cfgDir);
                string irisPath = Path.Combine(cfgDir, "iris.properties");
                if (File.Exists(irisPath)) return;
                string shaderPath = Path.Combine(instanceDir, "shaderpacks", "ComplementaryReimagined_r5.10.1.zip");
                if (!File.Exists(shaderPath)) return;
                string body = "enableShaders=true\nshaderPack=ComplementaryReimagined_r5.10.1.zip\n";
                File.WriteAllText(irisPath, body, new UTF8Encoding(false));
            }
            catch { }
        }
    }
}

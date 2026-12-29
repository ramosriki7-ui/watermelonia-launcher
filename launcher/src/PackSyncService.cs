using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class PackSyncService
    {
        public const string StateFileName = ".watermelonia-pack-state.json";
        private const string UserAgent = "WatermeloniaLauncher/1.0 (https://play.watermelonia.org)";

        public static string GetStateFilePath(string instanceDir)
        {
            return Path.Combine(ModService.GetSubFolder(instanceDir, "mods"), StateFileName);
        }

        public static PackSyncState LoadLocalState(string instanceDir)
        {
            PackSyncState state = new PackSyncState();
            try
            {
                string path = GetStateFilePath(instanceDir);
                if (!File.Exists(path))
                {
                    return state;
                }
                Dictionary<string, object> dict = JsonHelper.ParseObject(File.ReadAllText(path, Encoding.UTF8));
                if (dict == null)
                {
                    return state;
                }
                state.PackName = JsonHelper.GetString(dict, "packName", "");
                state.Version = JsonHelper.GetString(dict, "version", "");
                state.ManifestSource = JsonHelper.GetString(dict, "manifestSource", "");
                state.LastSyncedAt = JsonHelper.GetString(dict, "lastSyncedAt", "");

                object[] files = JsonHelper.GetArray(dict, "managedFiles");
                if (files != null)
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        if (files[i] != null)
                        {
                            string name = Path.GetFileName(Convert.ToString(files[i]));
                            if (!string.IsNullOrEmpty(name))
                            {
                                state.ManagedFiles.Add(name);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Return blank state if missing or unreadable.
            }
            return state;
        }

        public static void SaveLocalState(string instanceDir, PackSyncState state)
        {
            string modsDir = ModService.GetSubFolder(instanceDir, "mods");
            ModService.EnsureFolder(modsDir);
            string path = GetStateFilePath(instanceDir);

            Dictionary<string, object> dict = new Dictionary<string, object>();
            dict["packName"] = state.PackName == null ? "" : state.PackName;
            dict["version"] = state.Version == null ? "" : state.Version;
            dict["manifestSource"] = state.ManifestSource == null ? "" : state.ManifestSource;
            dict["lastSyncedAt"] = state.LastSyncedAt == null ? "" : state.LastSyncedAt;
            dict["managedFiles"] = state.ManagedFiles == null ? new string[0] : state.ManagedFiles.ToArray();

            string json = JsonHelper.SerializePretty(dict);
            string tmp = path + ".tmp";
            try
            {
                File.WriteAllText(tmp, json, new UTF8Encoding(false));
                SettingsService.ReplaceFileAtomic(tmp, path);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }
        }

        public static PackManifest LoadManifest(string source, out string resolvedSource, out bool usedLocalFallback, out string remoteError)
        {
            usedLocalFallback = false;
            remoteError = "";

#if ADMIN_EDITION
            resolvedSource = source == null ? "" : source.Trim();
            if (string.IsNullOrEmpty(resolvedSource))
            {
                resolvedSource = SettingsService.DefaultPackManifestUrl;
            }

            if (IsHttpUrl(resolvedSource))
            {
                try
                {
                    string json = FetchUrlText(resolvedSource, 12000);
                    return ParseManifestJson(json);
                }
                catch (Exception ex)
                {
                    remoteError = ex.Message;
                    string fallbackPath = SettingsService.DefaultPackManifestPath;
                    if (File.Exists(fallbackPath))
                    {
                        usedLocalFallback = true;
                        resolvedSource = fallbackPath;
                        string localJson = File.ReadAllText(fallbackPath, Encoding.UTF8);
                        return ParseManifestJson(localJson);
                    }
                    throw new IOException("Could not reach " + resolvedSource + " (" + ex.Message + ") and no local watermelonia-pack.json fallback exists.");
                }
            }

            string localPath = resolvedSource;
            if (!Path.IsPathRooted(localPath))
            {
                localPath = Path.Combine(SettingsService.BaseDir, localPath);
            }
            resolvedSource = localPath;
            if (!File.Exists(localPath))
            {
                throw new FileNotFoundException("Pack manifest file not found: " + localPath, localPath);
            }
            return ParseManifestJson(File.ReadAllText(localPath, Encoding.UTF8));
#else
            // Player Edition always loads from the official Watermelonia Pack manifest URL
            // (with automatic local watermelonia-pack.json fallback only if unreachable).
            resolvedSource = SettingsService.DefaultPackManifestUrl;
            try
            {
                string json = FetchUrlText(resolvedSource, 12000);
                return ParseManifestJson(json);
            }
            catch (Exception ex)
            {
                remoteError = ex.Message;
                string fallbackPath = SettingsService.DefaultPackManifestPath;
                if (File.Exists(fallbackPath))
                {
                    usedLocalFallback = true;
                    resolvedSource = fallbackPath;
                    string localJson = File.ReadAllText(fallbackPath, Encoding.UTF8);
                    return ParseManifestJson(localJson);
                }
                throw new IOException("Could not reach " + resolvedSource + " (" + ex.Message + ") and no local watermelonia-pack.json fallback exists.");
            }
#endif
        }

        public static PackManifest ParseManifestJson(string json)
        {
            Dictionary<string, object> dict = JsonHelper.ParseObject(json);
            if (dict == null)
            {
                throw new InvalidDataException("Pack manifest is not valid JSON.");
            }

            PackManifest manifest = new PackManifest();
            manifest.Name = JsonHelper.GetString(dict, "name", "Watermelonia Pack");
            manifest.Version = JsonHelper.GetString(dict, "version", "1.0.0");
            manifest.McVersion = JsonHelper.GetString(dict, "mcVersion", "1.21.1");
            manifest.Loader = JsonHelper.GetString(dict, "loader", "fabric");
            manifest.UpdatedAt = JsonHelper.GetString(dict, "updatedAt", "");

            object[] modsArr = JsonHelper.GetArray(dict, "mods");
            if (modsArr != null)
            {
                for (int i = 0; i < modsArr.Length; i++)
                {
                    Dictionary<string, object> md = modsArr[i] as Dictionary<string, object>;
                    if (md == null) continue;

                    string rawName = JsonHelper.GetString(md, "filename", "");
                    string safeName = string.IsNullOrEmpty(rawName) ? "" : Path.GetFileName(rawName);
                    if (string.IsNullOrEmpty(safeName)) continue;

                    PackManifestMod mod = new PackManifestMod();
                    mod.Slug = JsonHelper.GetString(md, "slug", "");
                    mod.Name = JsonHelper.GetString(md, "name", safeName);
                    mod.FileName = safeName;
                    mod.Url = JsonHelper.GetString(md, "url", "");
                    mod.Sha1 = JsonHelper.GetString(md, "sha1", "").Trim().ToLowerInvariant();
                    mod.Required = JsonHelper.GetBool(md, "required", true);
                    manifest.Mods.Add(mod);
                }
            }

            return manifest;
        }

        public static string EvaluateModStatus(string instanceDir, PackManifestMod mod)
        {
            string modsDir = ModService.GetSubFolder(instanceDir, "mods");
            string filePath = Path.Combine(modsDir, mod.FileName);
            string disabledPath = filePath + ".disabled";

            if (File.Exists(filePath))
            {
                if (!string.IsNullOrEmpty(mod.Sha1))
                {
                    string actual = ComputeSha1(filePath);
                    if (!string.Equals(actual, mod.Sha1, StringComparison.OrdinalIgnoreCase))
                    {
                        return "Outdated";
                    }
                }
                return "Installed";
            }

            if (File.Exists(disabledPath))
            {
                return "Disabled";
            }

            if (string.IsNullOrEmpty(mod.Url))
            {
                return "No URL";
            }

            return "Missing";
        }

        public static PackSyncReport SyncPack(string source, string instanceDir, Action<string> onProgress)
        {
            string resolvedSource;
            bool usedFallback;
            string remoteErr;
            PackManifest manifest = LoadManifest(source, out resolvedSource, out usedFallback, out remoteErr);

            PackSyncReport report = new PackSyncReport();
            report.ManifestName = manifest.Name;
            report.ManifestVersion = manifest.Version;
            if (usedFallback)
            {
                report.Actions.Add("Remote URL unreachable (" + remoteErr + "); synced from local fallback: " + resolvedSource);
            }

            string modsDir = ModService.GetSubFolder(instanceDir, "mods");
            ModService.EnsureFolder(modsDir);

            PackSyncState previousState = LoadLocalState(instanceDir);
            HashSet<string> newManaged = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < manifest.Mods.Count; i++)
            {
                PackManifestMod mod = manifest.Mods[i];
                string safeName = Path.GetFileName(mod.FileName);
                if (string.IsNullOrEmpty(safeName)) continue;

                newManaged.Add(safeName);
                string destPath = Path.Combine(modsDir, safeName);
                string disabledPath = destPath + ".disabled";

                bool existed = File.Exists(destPath);
                if (existed)
                {
                    if (string.IsNullOrEmpty(mod.Sha1))
                    {
                        report.Skipped++;
                        continue;
                    }
                    string existingSha1 = ComputeSha1(destPath);
                    if (string.Equals(existingSha1, mod.Sha1, StringComparison.OrdinalIgnoreCase))
                    {
                        report.Skipped++;
                        continue;
                    }
                }
                else if (File.Exists(disabledPath) && mod.Required)
                {
                    if (string.IsNullOrEmpty(mod.Sha1) ||
                        string.Equals(ComputeSha1(disabledPath), mod.Sha1, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Move(disabledPath, destPath);
                        report.Actions.Add("Re-enabled required mod: " + safeName);
                        report.Updated++;
                        continue;
                    }
                }

                if (string.IsNullOrEmpty(mod.Url))
                {
                    report.Errors.Add(safeName + ": missing download URL in manifest.");
                    continue;
                }

                if (onProgress != null)
                {
                    onProgress(string.Format("Downloading ({0}/{1}): {2}", i + 1, manifest.Mods.Count, mod.Name));
                }

                try
                {
                    DownloadWithVerify(mod.Url, destPath, mod.Sha1);
                    if (File.Exists(disabledPath))
                    {
                        File.Delete(disabledPath);
                    }
                    if (existed)
                    {
                        report.Updated++;
                        report.Actions.Add("Updated: " + safeName);
                    }
                    else
                    {
                        report.Downloaded++;
                        report.Actions.Add("Installed: " + safeName);
                    }
                }
                catch (Exception ex)
                {
                    report.Errors.Add(safeName + ": " + ex.Message);
                }
            }

            // Disable only mods that were previously managed by the pack and removed from the manifest.
            for (int i = 0; i < previousState.ManagedFiles.Count; i++)
            {
                string oldFile = Path.GetFileName(previousState.ManagedFiles[i]);
                if (string.IsNullOrEmpty(oldFile) || newManaged.Contains(oldFile))
                {
                    continue;
                }
                string oldPath = Path.Combine(modsDir, oldFile);
                if (File.Exists(oldPath))
                {
                    try
                    {
                        string targetDisabled = oldPath + ".disabled";
                        if (File.Exists(targetDisabled))
                        {
                            File.Delete(targetDisabled);
                        }
                        File.Move(oldPath, targetDisabled);
                        report.Disabled++;
                        report.Actions.Add("Disabled removed pack mod: " + oldFile);
                    }
                    catch (Exception ex)
                    {
                        report.Errors.Add("Could not disable removed pack mod " + oldFile + ": " + ex.Message);
                    }
                }
            }

            PackSyncState updatedState = new PackSyncState();
            updatedState.PackName = manifest.Name;
            updatedState.Version = manifest.Version;
            updatedState.ManifestSource = resolvedSource;
            updatedState.LastSyncedAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            foreach (string fn in newManaged)
            {
                updatedState.ManagedFiles.Add(fn);
            }
            updatedState.ManagedFiles.Sort(StringComparer.OrdinalIgnoreCase);
            SaveLocalState(instanceDir, updatedState);

            return report;
        }

#if ADMIN_EDITION
        public static PackManifest ExportCurrentMods(
            string instanceDir,
            string packName,
            string version,
            string mcVersion,
            string loader,
            string baseDownloadUrl,
            string outputPath,
            bool lookupModrinthUrls,
            Action<string> onProgress)
        {
            Dictionary<string, PackManifestMod> priorBySha1 = new Dictionary<string, PackManifestMod>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (File.Exists(outputPath))
                {
                    PackManifest prior = ParseManifestJson(File.ReadAllText(outputPath, Encoding.UTF8));
                    for (int i = 0; i < prior.Mods.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(prior.Mods[i].Sha1) && !string.IsNullOrEmpty(prior.Mods[i].Url))
                        {
                            priorBySha1[prior.Mods[i].Sha1] = prior.Mods[i];
                        }
                    }
                }
            }
            catch
            {
                // Ignore unreadable existing manifest.
            }

            List<ModFileItem> installed = ModService.ListMods(instanceDir);
            PackManifest manifest = new PackManifest();
            manifest.Name = string.IsNullOrEmpty(packName) ? "Watermelonia Pack" : packName.Trim();
            manifest.Version = string.IsNullOrEmpty(version) ? "1.0.0" : version.Trim();
            manifest.McVersion = string.IsNullOrEmpty(mcVersion) ? "1.21.1" : mcVersion.Trim();
            manifest.Loader = string.IsNullOrEmpty(loader) ? "fabric" : loader.Trim().ToLowerInvariant();
            manifest.UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

            string cleanBaseUrl = baseDownloadUrl == null ? "" : baseDownloadUrl.Trim().TrimEnd('/');

            for (int i = 0; i < installed.Count; i++)
            {
                ModFileItem item = installed[i];
                if (!item.Enabled)
                {
                    continue;
                }

                if (onProgress != null)
                {
                    onProgress(string.Format("Hashing ({0}/{1}): {2}", i + 1, installed.Count, item.FileName));
                }

                string sha1 = ComputeSha1(item.FilePath);
                PackManifestMod entry = new PackManifestMod();
                entry.Name = item.DisplayName;
                entry.FileName = item.FileName;
                entry.Sha1 = sha1;
                entry.Slug = Slugify(item.DisplayName);
                entry.Required = true;

                if (priorBySha1.ContainsKey(sha1))
                {
                    PackManifestMod prev = priorBySha1[sha1];
                    entry.Url = prev.Url;
                    if (!string.IsNullOrEmpty(prev.Slug)) entry.Slug = prev.Slug;
                    entry.Required = prev.Required;
                }
                else if (lookupModrinthUrls)
                {
                    if (onProgress != null)
                    {
                        onProgress(string.Format("Resolving Modrinth URL: {0}", item.DisplayName));
                    }
                    Dictionary<string, string> mr = ModrinthClient.LookupVersionFileBySha1(sha1);
                    if (mr != null)
                    {
                        if (mr.ContainsKey("url") && !string.IsNullOrEmpty(mr["url"]))
                        {
                            entry.Url = mr["url"];
                        }
                        if (mr.ContainsKey("slug") && !string.IsNullOrEmpty(mr["slug"]))
                        {
                            entry.Slug = mr["slug"];
                        }
                        if (mr.ContainsKey("title") && !string.IsNullOrEmpty(mr["title"]))
                        {
                            entry.Name = mr["title"];
                        }
                    }
                }

                if (string.IsNullOrEmpty(entry.Url) && !string.IsNullOrEmpty(cleanBaseUrl))
                {
                    entry.Url = cleanBaseUrl + "/" + Uri.EscapeDataString(entry.FileName);
                }

                manifest.Mods.Add(entry);
            }

            Dictionary<string, object> root = new Dictionary<string, object>();
            root["name"] = manifest.Name;
            root["version"] = manifest.Version;
            root["mcVersion"] = manifest.McVersion;
            root["loader"] = manifest.Loader;
            root["updatedAt"] = manifest.UpdatedAt;

            List<object> modList = new List<object>();
            for (int i = 0; i < manifest.Mods.Count; i++)
            {
                PackManifestMod m = manifest.Mods[i];
                Dictionary<string, object> md = new Dictionary<string, object>();
                md["slug"] = m.Slug;
                md["name"] = m.Name;
                md["filename"] = m.FileName;
                md["url"] = m.Url;
                md["sha1"] = m.Sha1;
                md["required"] = m.Required;
                modList.Add(md);
            }
            root["mods"] = modList.ToArray();

            string outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            string json = JsonHelper.SerializePretty(root);
            string tmp = outputPath + ".tmp";
            try
            {
                File.WriteAllText(tmp, json, new UTF8Encoding(false));
                SettingsService.ReplaceFileAtomic(tmp, outputPath);
            }
            catch
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
                throw;
            }

            return manifest;
        }
#endif

        public static string ComputeSha1(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hash = sha1.ComputeHash(fs);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

#if ADMIN_EDITION
        private static bool IsHttpUrl(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }
            return source.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                   source.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
        }
#endif

        private static string FetchUrlText(string url, int timeoutMs)
        {
            ModrinthClient.EnsureTls12();
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = UserAgent;
            req.Accept = "application/json";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                return ModrinthClient.ReadResponseTextBounded(resp, JsonHelper.MaxJsonLengthBytes);
            }
        }

        private static void DownloadWithVerify(string url, string destPath, string expectedSha1)
        {
            ModrinthClient.EnsureTls12();
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("Unsupported download URL scheme.");
            }

            string partPath = destPath + ".part";
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
                req.Method = "GET";
                req.UserAgent = UserAgent;
                req.Timeout = 30000;
                req.ReadWriteTimeout = 30000;
                req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream input = resp.GetResponseStream())
                using (FileStream output = new FileStream(partPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[16384];
                    int read;
                    while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        output.Write(buffer, 0, read);
                    }
                }

                if (!string.IsNullOrEmpty(expectedSha1))
                {
                    string actual = ComputeSha1(partPath);
                    if (!string.Equals(actual, expectedSha1, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException("SHA-1 checksum mismatch (expected " + expectedSha1.Substring(0, Math.Min(8, expectedSha1.Length)) + "...).");
                    }
                }

                SettingsService.ReplaceFileAtomic(partPath, destPath);
            }
            catch
            {
                try { if (File.Exists(partPath)) File.Delete(partPath); } catch { }
                throw;
            }
        }

#if ADMIN_EDITION
        private static string Slugify(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "mod";
            }
            StringBuilder sb = new StringBuilder();
            bool lastDash = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = char.ToLowerInvariant(text[i]);
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    sb.Append(c);
                    lastDash = false;
                }
                else if (!lastDash && sb.Length > 0)
                {
                    sb.Append('-');
                    lastDash = true;
                }
            }
            string s = sb.ToString().Trim('-');
            return string.IsNullOrEmpty(s) ? "mod" : s;
        }
#endif
    }
}

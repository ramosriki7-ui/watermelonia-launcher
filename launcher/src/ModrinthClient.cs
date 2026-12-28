using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class ModrinthClient
    {
        private const string ApiBase = "https://api.modrinth.com/v2";
        private const string UserAgent = "WatermeloniaLauncher/1.0 (https://play.watermelonia.org)";

        public static void EnsureTls12()
        {
            try
            {
                // TLS 1.2 (3072) + TLS 1.3 (12288)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)12288;
            }
            catch
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            }
        }

        public static List<ModrinthProject> Search(string query, string projectType, string loader, string mcVersion, int limit)
        {
            return Search(query, projectType, loader, mcVersion, limit, "downloads");
        }

        public static List<ModrinthProject> Search(string query, string projectType, string loader, string mcVersion, int limit, string sortIndex)
        {
            EnsureTls12();

            List<string> facetGroups = new List<string>();
            facetGroups.Add(string.Format("[\"project_type:{0}\"]", EscapeJsonFacet(projectType)));

            if (string.Equals(projectType, "mod", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrEmpty(loader) &&
                !string.Equals(loader, "any", StringComparison.OrdinalIgnoreCase))
            {
                facetGroups.Add(string.Format("[\"categories:{0}\"]", EscapeJsonFacet(loader.ToLowerInvariant())));
            }

            if (!string.IsNullOrEmpty(mcVersion) &&
                !string.Equals(mcVersion.Trim(), "any", StringComparison.OrdinalIgnoreCase))
            {
                facetGroups.Add(string.Format("[\"versions:{0}\"]", EscapeJsonFacet(mcVersion.Trim())));
            }

            string cleanQuery = query == null ? "" : query.Trim();
            string effectiveIndex = string.IsNullOrEmpty(sortIndex)
                ? (string.IsNullOrEmpty(cleanQuery) ? "downloads" : "relevance")
                : sortIndex;

            string facets = "[" + string.Join(",", facetGroups.ToArray()) + "]";
            string url = string.Format(
                "{0}/search?query={1}&limit={2}&index={3}&facets={4}",
                ApiBase,
                Uri.EscapeDataString(cleanQuery),
                limit,
                Uri.EscapeDataString(effectiveIndex),
                Uri.EscapeDataString(facets));

            string json = HttpGetString(url, 15000);
            Dictionary<string, object> root = JsonHelper.ParseObject(json);
            object[] hits = JsonHelper.GetArray(root, "hits");
            List<ModrinthProject> projects = new List<ModrinthProject>();

            if (hits == null)
            {
                return projects;
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Dictionary<string, object> hit = hits[i] as Dictionary<string, object>;
                if (hit == null)
                {
                    continue;
                }

                ModrinthProject p = new ModrinthProject();
                p.ProjectId = JsonHelper.GetString(hit, "project_id", "");
                p.Slug = JsonHelper.GetString(hit, "slug", "");
                p.Title = JsonHelper.GetString(hit, "title", p.Slug);
                p.Author = JsonHelper.GetString(hit, "author", "");
                p.Description = JsonHelper.GetString(hit, "description", "");
                p.ProjectType = JsonHelper.GetString(hit, "project_type", projectType);
                p.Downloads = JsonHelper.GetInt(hit, "downloads", 0);
                p.IconUrl = JsonHelper.GetString(hit, "icon_url", "");

                object[] cats = JsonHelper.GetArray(hit, "categories");
                if (cats != null)
                {
                    for (int c = 0; c < cats.Length; c++)
                    {
                        if (cats[c] != null)
                        {
                            p.Categories.Add(Convert.ToString(cats[c]));
                        }
                    }
                }

                projects.Add(p);
            }

            return projects;
        }

        public static List<ModrinthVersion> GetProjectVersions(string projectId, string projectType, string loader, string mcVersion)
        {
            EnsureTls12();

            List<string> queryParams = new List<string>();
            if (string.Equals(projectType, "mod", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrEmpty(loader) &&
                !string.Equals(loader, "any", StringComparison.OrdinalIgnoreCase))
            {
                string loadersJson = string.Format("[\"{0}\"]", EscapeJsonFacet(loader.ToLowerInvariant()));
                queryParams.Add("loaders=" + Uri.EscapeDataString(loadersJson));
            }

            if (!string.IsNullOrEmpty(mcVersion) &&
                !string.Equals(mcVersion.Trim(), "any", StringComparison.OrdinalIgnoreCase))
            {
                string versJson = string.Format("[\"{0}\"]", EscapeJsonFacet(mcVersion.Trim()));
                queryParams.Add("game_versions=" + Uri.EscapeDataString(versJson));
            }

            string url = string.Format("{0}/project/{1}/version", ApiBase, Uri.EscapeDataString(projectId));
            if (queryParams.Count > 0)
            {
                url += "?" + string.Join("&", queryParams.ToArray());
            }

            string json = HttpGetString(url, 15000);
            object parsed = JsonHelper.ParseAny(json);
            object[] arr = parsed as object[];
            if (arr == null)
            {
                System.Collections.ArrayList al = parsed as System.Collections.ArrayList;
                if (al != null)
                {
                    arr = al.ToArray();
                }
            }

            List<ModrinthVersion> versions = new List<ModrinthVersion>();
            if (arr == null)
            {
                return versions;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Dictionary<string, object> vd = arr[i] as Dictionary<string, object>;
                if (vd == null)
                {
                    continue;
                }

                ModrinthVersion mv = new ModrinthVersion();
                mv.VersionId = JsonHelper.GetString(vd, "id", "");
                mv.Name = JsonHelper.GetString(vd, "name", "");
                mv.VersionNumber = JsonHelper.GetString(vd, "version_number", "");
                mv.VersionType = JsonHelper.GetString(vd, "version_type", "release");

                object[] lArr = JsonHelper.GetArray(vd, "loaders");
                if (lArr != null)
                {
                    for (int j = 0; j < lArr.Length; j++)
                    {
                        if (lArr[j] != null) mv.Loaders.Add(Convert.ToString(lArr[j]));
                    }
                }

                object[] gArr = JsonHelper.GetArray(vd, "game_versions");
                if (gArr != null)
                {
                    for (int j = 0; j < gArr.Length; j++)
                    {
                        if (gArr[j] != null) mv.GameVersions.Add(Convert.ToString(gArr[j]));
                    }
                }

                object[] fArr = JsonHelper.GetArray(vd, "files");
                if (fArr != null)
                {
                    for (int j = 0; j < fArr.Length; j++)
                    {
                        Dictionary<string, object> fd = fArr[j] as Dictionary<string, object>;
                        if (fd == null)
                        {
                            continue;
                        }
                        ModrinthFile mf = new ModrinthFile();
                        mf.Url = JsonHelper.GetString(fd, "url", "");
                        mf.FileName = JsonHelper.GetString(fd, "filename", "");
                        mf.Primary = JsonHelper.GetBool(fd, "primary", false);
                        mf.SizeBytes = JsonHelper.GetLong(fd, "size", 0);
                        Dictionary<string, object> hashes = JsonHelper.GetDict(fd, "hashes");
                        mf.Sha1 = JsonHelper.GetString(hashes, "sha1", "").Trim().ToLowerInvariant();
                        mv.Files.Add(mf);
                    }
                }

                versions.Add(mv);
            }

            return versions;
        }

        public static ModrinthFile SelectPrimaryFile(List<ModrinthVersion> versions)
        {
            if (versions == null || versions.Count == 0)
            {
                return null;
            }

            // Prefer release versions over beta/alpha
            ModrinthVersion chosen = versions[0];
            for (int i = 0; i < versions.Count; i++)
            {
                if (string.Equals(versions[i].VersionType, "release", StringComparison.OrdinalIgnoreCase) &&
                    versions[i].Files.Count > 0)
                {
                    chosen = versions[i];
                    break;
                }
            }

            for (int i = 0; i < chosen.Files.Count; i++)
            {
                if (chosen.Files[i].Primary && !string.IsNullOrEmpty(chosen.Files[i].Url))
                {
                    return chosen.Files[i];
                }
            }

            if (chosen.Files.Count > 0 && !string.IsNullOrEmpty(chosen.Files[0].Url))
            {
                return chosen.Files[0];
            }

            return null;
        }

        public static string DownloadFile(ModrinthFile file, string targetDir, Action<long, long> onProgress)
        {
            EnsureTls12();
            if (file == null || string.IsNullOrEmpty(file.Url))
            {
                throw new ArgumentException("Download file URL is empty.");
            }

            Uri uri;
            if (!Uri.TryCreate(file.Url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("Unsupported download URL scheme.");
            }

            string safeName = Path.GetFileName(string.IsNullOrEmpty(file.FileName) ? uri.LocalPath : file.FileName);
            if (string.IsNullOrEmpty(safeName))
            {
                throw new InvalidOperationException("Invalid download filename.");
            }

            ModService.EnsureFolder(targetDir);
            string destPath = Path.Combine(targetDir, safeName);
            string tempPath = destPath + ".part";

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
                using (FileStream output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    long total = resp.ContentLength > 0 ? resp.ContentLength : file.SizeBytes;
                    byte[] buffer = new byte[16384];
                    long received = 0;
                    int read;
                    while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        output.Write(buffer, 0, read);
                        received += read;
                        if (onProgress != null)
                        {
                            onProgress(received, total);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(file.Sha1))
                {
                    string actualSha1 = PackSyncService.ComputeSha1(tempPath);
                    if (!string.Equals(actualSha1, file.Sha1, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException("SHA-1 checksum mismatch for " + safeName + " (expected " + file.Sha1.Substring(0, Math.Min(8, file.Sha1.Length)) + "...).");
                    }
                }

                SettingsService.ReplaceFileAtomic(tempPath, destPath);
                return destPath;
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }

#if ADMIN_EDITION
        public static Dictionary<string, string> LookupVersionFileBySha1(string sha1)
        {
            EnsureTls12();
            if (string.IsNullOrEmpty(sha1))
            {
                return null;
            }
            string url = string.Format("{0}/version_file/{1}?algorithm=sha1", ApiBase, Uri.EscapeDataString(sha1.ToLowerInvariant()));
            try
            {
                string json = HttpGetString(url, 8000);
                Dictionary<string, object> vd = JsonHelper.ParseObject(json);
                if (vd == null) return null;

                Dictionary<string, string> result = new Dictionary<string, string>();
                string projectId = JsonHelper.GetString(vd, "project_id", "");
                result["project_id"] = projectId;

                object[] files = JsonHelper.GetArray(vd, "files");
                if (files != null && files.Length > 0)
                {
                    Dictionary<string, object> chosen = files[0] as Dictionary<string, object>;
                    for (int i = 0; i < files.Length; i++)
                    {
                        Dictionary<string, object> fd = files[i] as Dictionary<string, object>;
                        if (fd != null && JsonHelper.GetBool(fd, "primary", false))
                        {
                            chosen = fd;
                            break;
                        }
                    }
                    if (chosen != null)
                    {
                        result["url"] = JsonHelper.GetString(chosen, "url", "");
                        result["filename"] = JsonHelper.GetString(chosen, "filename", "");
                    }
                }

                if (!string.IsNullOrEmpty(projectId))
                {
                    try
                    {
                        string projJson = HttpGetString(string.Format("{0}/project/{1}", ApiBase, Uri.EscapeDataString(projectId)), 8000);
                        Dictionary<string, object> pd = JsonHelper.ParseObject(projJson);
                        if (pd != null)
                        {
                            result["slug"] = JsonHelper.GetString(pd, "slug", "");
                            result["title"] = JsonHelper.GetString(pd, "title", "");
                        }
                    }
                    catch
                    {
                        // Optional project lookup; keep URL even if slug/title fetch fails.
                    }
                }
                return result;
            }
            catch
            {
                return null;
            }
        }
#endif

        public static string ReadResponseTextBounded(HttpWebResponse resp, int maxBytes)
        {
            if (resp.ContentLength > maxBytes)
            {
                throw new InvalidDataException("Response exceeds maximum allowed size.");
            }
            using (Stream stream = resp.GetResponseStream())
            using (MemoryStream ms = new MemoryStream())
            {
                byte[] buffer = new byte[16384];
                long total = 0;
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    total += read;
                    if (total > maxBytes)
                    {
                        throw new InvalidDataException("Response exceeds maximum allowed size.");
                    }
                    ms.Write(buffer, 0, read);
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static string HttpGetString(string url, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = UserAgent;
            req.Accept = "application/json";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                return ReadResponseTextBounded(resp, JsonHelper.MaxJsonLengthBytes);
            }
        }

        private static string EscapeJsonFacet(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            return value.Replace("\\", "").Replace("\"", "").Replace("[", "").Replace("]", "");
        }
    }
}

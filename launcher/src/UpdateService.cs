using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class UpdateService
    {
        private const string UserAgent = "WatermeloniaLauncher/1.2 (https://play.watermelonia.org)";
        private const int MaxManifestBytes = 1024 * 1024;
        private const long MaxBinaryBytes = 100L * 1024L * 1024L;

        public static int CompareVersions(string left, string right)
        {
            Version vl = ParseSemanticVersion(left);
            Version vr = ParseSemanticVersion(right);
            return vl.CompareTo(vr);
        }

        public static Version ParseSemanticVersion(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return new Version(0, 0, 0);
            }
            string s = raw.Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(1).Trim();
            }
            int dash = s.IndexOf('-');
            if (dash >= 0)
            {
                s = s.Substring(0, dash);
            }
            int plus = s.IndexOf('+');
            if (plus >= 0)
            {
                s = s.Substring(0, plus);
            }

            string[] parts = s.Split('.');
            int major = 0;
            int minor = 0;
            int build = 0;
            if (parts.Length > 0) int.TryParse(parts[0], out major);
            if (parts.Length > 1) int.TryParse(parts[1], out minor);
            if (parts.Length > 2) int.TryParse(parts[2], out build);
            if (major < 0) major = 0;
            if (minor < 0) minor = 0;
            if (build < 0) build = 0;
            return new Version(major, minor, build);
        }

        public static LauncherUpdateInfo CheckForUpdate(string currentVersion, string updateUrl)
        {
            if (string.IsNullOrEmpty(updateUrl))
            {
                return null;
            }

            ModrinthClient.EnsureTls12();
            Uri uri;
            if (!Uri.TryCreate(updateUrl, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return null;
            }

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
            req.Method = "GET";
            req.UserAgent = UserAgent;
            req.Accept = "application/json";
            req.Timeout = 8000;
            req.ReadWriteTimeout = 8000;
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            string json;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                json = ModrinthClient.ReadResponseTextBounded(resp, MaxManifestBytes);
            }

            LauncherUpdateInfo info = ParseUpdateJson(json);
            if (info == null)
            {
                return null;
            }

            if (CompareVersions(info.Version, currentVersion) > 0)
            {
                return info;
            }
            return null;
        }

        public static LauncherUpdateInfo ParseUpdateJson(string json)
        {
            Dictionary<string, object> dict = JsonHelper.ParseObject(json);
            if (dict == null)
            {
                return null;
            }

            string version = JsonHelper.GetString(dict, "version", "").Trim();
            string url = JsonHelper.GetString(dict, "url", "").Trim();
            string sha1 = JsonHelper.GetString(dict, "sha1", "").Trim().ToLowerInvariant();
            string notes = JsonHelper.GetString(dict, "notes", "").Trim();

            if (string.IsNullOrEmpty(version) || string.IsNullOrEmpty(url))
            {
                return null;
            }

            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return null;
            }

            if (!IsValidSha1Hex(sha1))
            {
                return null;
            }

            LauncherUpdateInfo info = new LauncherUpdateInfo();
            info.Version = version;
            info.Url = url;
            info.Sha1 = sha1;
            info.Notes = notes;
            return info;
        }

        public static string DownloadUpdate(LauncherUpdateInfo info, string currentExePath, Action<long, long> onProgress)
        {
            if (info == null || string.IsNullOrEmpty(info.Url))
            {
                throw new ArgumentException("Update metadata is missing download URL.");
            }
            if (!IsValidSha1Hex(info.Sha1))
            {
                throw new InvalidDataException("Update metadata is missing a valid SHA-1 checksum.");
            }

            Uri uri;
            if (!Uri.TryCreate(info.Url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("Unsupported update URL scheme.");
            }

            ModrinthClient.EnsureTls12();
            string updatePath = currentExePath + ".update.exe";

            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
                req.Method = "GET";
                req.UserAgent = UserAgent;
                req.Timeout = 30000;
                req.ReadWriteTimeout = 30000;
                req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if (resp.ContentLength > MaxBinaryBytes)
                    {
                        throw new InvalidDataException("Update package exceeds maximum allowed size.");
                    }

                    long total = resp.ContentLength > 0 ? resp.ContentLength : 0;
                    using (Stream input = resp.GetResponseStream())
                    using (FileStream output = new FileStream(updatePath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        byte[] buffer = new byte[16384];
                        long received = 0;
                        int read;
                        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            received += read;
                            if (received > MaxBinaryBytes)
                            {
                                throw new InvalidDataException("Update package exceeds maximum allowed size.");
                            }
                            output.Write(buffer, 0, read);
                            if (onProgress != null)
                            {
                                onProgress(received, total);
                            }
                        }
                    }
                }

                string actualSha1 = PackSyncService.ComputeSha1(updatePath);
                if (!string.Equals(actualSha1, info.Sha1, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("Update SHA-1 verification failed (expected " + info.Sha1.Substring(0, 8) + "...).");
                }

                return updatePath;
            }
            catch
            {
                try { if (File.Exists(updatePath)) File.Delete(updatePath); } catch { }
                throw;
            }
        }

        public static void ApplyUpdateAndRelaunch(string currentExePath, string updateExePath, int currentPid)
        {
            if (string.IsNullOrEmpty(currentExePath) || string.IsNullOrEmpty(updateExePath))
            {
                throw new ArgumentException("Executable paths cannot be empty.");
            }
            if (!File.Exists(updateExePath))
            {
                throw new FileNotFoundException("Downloaded update file was not found.", updateExePath);
            }
            if (currentExePath.Contains("\"") || currentExePath.Contains("%") ||
                updateExePath.Contains("\"") || updateExePath.Contains("%"))
            {
                throw new InvalidOperationException("Executable path contains unsupported characters for self-update script.");
            }

            string scriptPath = Path.Combine(
                Path.GetTempPath(),
                "watermelonia-update-" + Guid.NewGuid().ToString("N") + ".cmd");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("setlocal");
            sb.AppendLine("set \"PID=" + currentPid.ToString() + "\"");
            sb.AppendLine("set \"SRC=" + updateExePath + "\"");
            sb.AppendLine("set \"DST=" + currentExePath + "\"");
            sb.AppendLine("set /a TRIES=0");
            sb.AppendLine(":waitloop");
            sb.AppendLine("tasklist /FI \"PID eq %PID%\" 2>NUL | findstr /R /C:\" %PID% \" >NUL");
            sb.AppendLine("if %ERRORLEVEL%==0 (");
            sb.AppendLine("    set /a TRIES+=1");
            sb.AppendLine("    if %TRIES% GEQ 60 goto apply");
            sb.AppendLine("    ping 127.0.0.1 -n 2 >NUL");
            sb.AppendLine("    goto waitloop");
            sb.AppendLine(")");
            sb.AppendLine(":apply");
            sb.AppendLine("set /a MVTRIES=0");
            sb.AppendLine(":moveloop");
            sb.AppendLine("move /Y \"%SRC%\" \"%DST%\" >NUL 2>&1");
            sb.AppendLine("if errorlevel 1 (");
            sb.AppendLine("    set /a MVTRIES+=1");
            sb.AppendLine("    if %MVTRIES% GEQ 20 goto fail");
            sb.AppendLine("    ping 127.0.0.1 -n 2 >NUL");
            sb.AppendLine("    goto moveloop");
            sb.AppendLine(")");
            sb.AppendLine("start \"\" \"%DST%\"");
            sb.AppendLine("del \"%~f0\" >NUL 2>&1");
            sb.AppendLine("exit /b 0");
            sb.AppendLine(":fail");
            sb.AppendLine("del \"%~f0\" >NUL 2>&1");
            sb.AppendLine("exit /b 1");

            File.WriteAllText(scriptPath, sb.ToString(), new UTF8Encoding(false));

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.Arguments = "/c \"" + scriptPath + "\"";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(psi);
        }

        private static bool IsValidSha1Hex(string sha1)
        {
            if (string.IsNullOrEmpty(sha1) || sha1.Length != 40)
            {
                return false;
            }
            for (int i = 0; i < sha1.Length; i++)
            {
                char c = sha1[i];
                bool isHex = (c >= '0' && c <= '9') ||
                             (c >= 'a' && c <= 'f') ||
                             (c >= 'A' && c <= 'F');
                if (!isHex) return false;
            }
            return true;
        }
    }
}

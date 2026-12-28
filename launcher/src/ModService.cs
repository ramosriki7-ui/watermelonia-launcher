using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace WatermeloniaLauncher
{
    public static class ModService
    {
        public static string GetSubFolder(string instanceDir, string subfolderName)
        {
            if (string.IsNullOrEmpty(instanceDir))
            {
                instanceDir = SettingsService.GetDefaultMinecraftDir();
            }
            return Path.Combine(instanceDir, subfolderName);
        }

        public static string EnsureFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        public static List<ModFileItem> ListMods(string instanceDir)
        {
            List<ModFileItem> items = new List<ModFileItem>();
            string modsDir = GetSubFolder(instanceDir, "mods");

            try
            {
                if (!Directory.Exists(modsDir))
                {
                    return items;
                }

                string[] files = Directory.GetFiles(modsDir);
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < files.Length; i++)
                {
                    string filePath = files[i];
                    string name = Path.GetFileName(filePath);
                    bool enabled;
                    if (name.EndsWith(".jar", StringComparison.OrdinalIgnoreCase))
                    {
                        enabled = true;
                    }
                    else if (name.EndsWith(".jar.disabled", StringComparison.OrdinalIgnoreCase))
                    {
                        enabled = false;
                    }
                    else
                    {
                        continue;
                    }

                    try
                    {
                        FileInfo info = new FileInfo(filePath);
                        ModFileItem item = new ModFileItem();
                        item.FilePath = filePath;
                        item.FileName = name;
                        item.DisplayName = StripExtension(name);
                        item.Enabled = enabled;
                        item.SizeBytes = info.Length;
                        item.LastModified = info.LastWriteTime;

                        TryPopulateModMetadata(item);
                        items.Add(item);
                    }
                    catch
                    {
                        // Skip files that vanish or become unreadable mid-enumeration.
                        continue;
                    }
                }
            }
            catch
            {
                // Keep UI responsive if folder is inaccessible.
            }

            return items;
        }

        public static string ToggleMod(ModFileItem item)
        {
            if (item == null || string.IsNullOrEmpty(item.FilePath))
            {
                throw new ArgumentException("Invalid mod item.");
            }

            string newPath;
            if (item.Enabled)
            {
                newPath = item.FilePath + ".disabled";
            }
            else
            {
                if (item.FilePath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
                {
                    newPath = item.FilePath.Substring(0, item.FilePath.Length - ".disabled".Length);
                }
                else
                {
                    newPath = item.FilePath;
                }
            }

            if (string.Equals(item.FilePath, newPath, StringComparison.OrdinalIgnoreCase))
            {
                return newPath;
            }

            if (File.Exists(newPath))
            {
                throw new IOException("A file with the target name already exists: " + Path.GetFileName(newPath));
            }

            File.Move(item.FilePath, newPath);
            return newPath;
        }

        public static void DeleteMod(ModFileItem item)
        {
            if (item != null && File.Exists(item.FilePath))
            {
                File.Delete(item.FilePath);
            }
        }

        public static string AddLocalFile(string sourcePath, string targetDir, bool allowOverwrite)
        {
            EnsureFolder(targetDir);
            string fileName = Path.GetFileName(sourcePath);
            string destPath = Path.Combine(targetDir, fileName);
            File.Copy(sourcePath, destPath, allowOverwrite);
            return destPath;
        }

        public static List<PackFileItem> ListPacks(string instanceDir, string subfolderName)
        {
            List<PackFileItem> items = new List<PackFileItem>();
            string dir = GetSubFolder(instanceDir, subfolderName);

            try
            {
                if (!Directory.Exists(dir))
                {
                    return items;
                }

                string[] subdirs = Directory.GetDirectories(dir);
                Array.Sort(subdirs, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < subdirs.Length; i++)
                {
                    DirectoryInfo di = new DirectoryInfo(subdirs[i]);
                    PackFileItem p = new PackFileItem();
                    p.FullPath = subdirs[i];
                    p.Name = di.Name;
                    p.IsDirectory = true;
                    p.SizeBytes = 0;
                    p.LastModified = di.LastWriteTime;
                    items.Add(p);
                }

                string[] files = Directory.GetFiles(dir);
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < files.Length; i++)
                {
                    string file = files[i];
                    string name = Path.GetFileName(file);
                    if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    FileInfo fi = new FileInfo(file);
                    PackFileItem p = new PackFileItem();
                    p.FullPath = file;
                    p.Name = name;
                    p.IsDirectory = false;
                    p.SizeBytes = fi.Length;
                    p.LastModified = fi.LastWriteTime;
                    items.Add(p);
                }
            }
            catch
            {
                // Ignore inaccessible directory cleanly.
            }

            return items;
        }

        public static void DeletePack(PackFileItem item)
        {
            if (item == null || string.IsNullOrEmpty(item.FullPath))
            {
                return;
            }
            if (item.IsDirectory)
            {
                if (Directory.Exists(item.FullPath))
                {
                    Directory.Delete(item.FullPath, true);
                }
            }
            else
            {
                if (File.Exists(item.FullPath))
                {
                    File.Delete(item.FullPath);
                }
            }
        }

        public static int CountSafe(string instanceDir, string subfolderName, bool isMods)
        {
            try
            {
                if (isMods)
                {
                    return ListMods(instanceDir).Count;
                }
                return ListPacks(instanceDir, subfolderName).Count;
            }
            catch
            {
                return 0;
            }
        }

        private static string StripExtension(string fileName)
        {
            if (fileName.EndsWith(".jar.disabled", StringComparison.OrdinalIgnoreCase))
            {
                return fileName.Substring(0, fileName.Length - ".jar.disabled".Length);
            }
            if (fileName.EndsWith(".jar", StringComparison.OrdinalIgnoreCase))
            {
                return fileName.Substring(0, fileName.Length - ".jar".Length);
            }
            return fileName;
        }

        private static void TryPopulateModMetadata(ModFileItem item)
        {
            try
            {
                using (FileStream fs = new FileStream(item.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry fabric = archive.GetEntry("fabric.mod.json");
                    if (fabric != null)
                    {
                        using (StreamReader sr = new StreamReader(fabric.Open(), Encoding.UTF8))
                        {
                            Dictionary<string, object> dict = JsonHelper.ParseObject(sr.ReadToEnd());
                            if (dict != null)
                            {
                                string modName = JsonHelper.GetString(dict, "name", "");
                                string version = JsonHelper.GetString(dict, "version", "");
                                if (!string.IsNullOrEmpty(modName)) item.DisplayName = modName;
                                if (!string.IsNullOrEmpty(version)) item.ModVersion = version;
                                item.ModLoaderHint = "Fabric";
                                return;
                            }
                        }
                    }

                    ZipArchiveEntry quilt = archive.GetEntry("quilt.mod.json");
                    if (quilt != null)
                    {
                        using (StreamReader sr = new StreamReader(quilt.Open(), Encoding.UTF8))
                        {
                            Dictionary<string, object> dict = JsonHelper.ParseObject(sr.ReadToEnd());
                            Dictionary<string, object> loader = JsonHelper.GetDict(dict, "quilt_loader");
                            Dictionary<string, object> meta = JsonHelper.GetDict(loader, "metadata");
                            if (meta != null)
                            {
                                string modName = JsonHelper.GetString(meta, "name", "");
                                string version = JsonHelper.GetString(loader, "version", "");
                                if (!string.IsNullOrEmpty(modName)) item.DisplayName = modName;
                                if (!string.IsNullOrEmpty(version)) item.ModVersion = version;
                                item.ModLoaderHint = "Quilt";
                                return;
                            }
                        }
                    }

                    ZipArchiveEntry neoforge = archive.GetEntry("META-INF/neoforge.mods.toml");
                    if (neoforge != null)
                    {
                        using (StreamReader sr = new StreamReader(neoforge.Open(), Encoding.UTF8))
                        {
                            ParseTomlMetadata(sr.ReadToEnd(), "NeoForge", item);
                            return;
                        }
                    }

                    ZipArchiveEntry forge = archive.GetEntry("META-INF/mods.toml");
                    if (forge != null)
                    {
                        using (StreamReader sr = new StreamReader(forge.Open(), Encoding.UTF8))
                        {
                            ParseTomlMetadata(sr.ReadToEnd(), "Forge", item);
                        }
                    }
                }
            }
            catch
            {
                // Keep filename fallback if jar metadata isn't standard or readable.
            }
        }

        private static void ParseTomlMetadata(string toml, string loaderHint, ModFileItem item)
        {
            item.ModLoaderHint = loaderHint;
            Match nameMatch = Regex.Match(toml, "(?m)^\\s*displayName\\s*=\\s*\"([^\"]+)\"");
            if (nameMatch.Success)
            {
                item.DisplayName = nameMatch.Groups[1].Value.Trim();
            }
            Match verMatch = Regex.Match(toml, "(?m)^\\s*version\\s*=\\s*\"([^\"]+)\"");
            if (verMatch.Success)
            {
                string ver = verMatch.Groups[1].Value.Trim();
                if (!ver.Contains("${"))
                {
                    item.ModVersion = ver;
                }
            }
        }
    }
}

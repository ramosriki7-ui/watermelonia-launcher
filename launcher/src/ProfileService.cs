using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace WatermeloniaLauncher
{
    public static class ProfileService
    {
        public static List<ProfileEntry> LoadProfiles()
        {
            List<ProfileEntry> list = new List<ProfileEntry>();
            string defaultMcDir = SettingsService.GetDefaultMinecraftDir();
            string profilesJsonPath = Path.Combine(defaultMcDir, "launcher_profiles.json");

            try
            {
                if (File.Exists(profilesJsonPath))
                {
                    string raw = File.ReadAllText(profilesJsonPath, Encoding.UTF8);
                    Dictionary<string, object> root = JsonHelper.ParseObject(raw);
                    Dictionary<string, object> profiles = JsonHelper.GetDict(root, "profiles");
                    if (profiles != null)
                    {
                        foreach (KeyValuePair<string, object> kv in profiles)
                        {
                            Dictionary<string, object> pDict = kv.Value as Dictionary<string, object>;
                            if (pDict == null)
                            {
                                continue;
                            }

                            ProfileEntry entry = new ProfileEntry();
                            entry.Key = "official:" + kv.Key;
                            string type = JsonHelper.GetString(pDict, "type", "");
                            string name = JsonHelper.GetString(pDict, "name", "");
                            if (string.IsNullOrEmpty(name))
                            {
                                if (type == "latest-release") name = "Latest Release";
                                else if (type == "latest-snapshot") name = "Latest Snapshot";
                                else name = kv.Key;
                            }
                            entry.Name = name;
                            entry.Source = "Official";
                            entry.VersionId = JsonHelper.GetString(pDict, "lastVersionId", "");
                            entry.JavaArgs = JsonHelper.GetString(pDict, "javaArgs", "");
                            string gameDir = JsonHelper.GetString(pDict, "gameDir", "");
                            entry.GameDir = string.IsNullOrEmpty(gameDir) ? defaultMcDir : gameDir;
                            entry.IsOfficialProfile = true;
                            entry.ProfilesJsonPath = profilesJsonPath;
                            list.Add(entry);
                        }
                    }
                }
            }
            catch
            {
                // Ignore inaccessible or malformed launcher_profiles.json cleanly.
            }

            try
            {
                string instancesDir = SettingsService.InstancesDir;
                if (Directory.Exists(instancesDir))
                {
                    string[] subdirs = Directory.GetDirectories(instancesDir);
                    Array.Sort(subdirs, StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < subdirs.Length; i++)
                    {
                        string folder = subdirs[i];
                        string folderName = Path.GetFileName(folder);
                        ProfileEntry entry = new ProfileEntry();
                        entry.Key = "instance:" + folderName;
                        entry.Name = folderName;
                        entry.Source = "Instance";
                        entry.GameDir = folder;
                        entry.VersionId = "";
                        entry.JavaArgs = "";
                        entry.IsOfficialProfile = false;
                        list.Add(entry);
                    }
                }
            }
            catch
            {
                // Ignore unreadable instances folder.
            }

            if (list.Count == 0)
            {
                ProfileEntry fallback = new ProfileEntry();
                fallback.Key = "default:minecraft";
                fallback.Name = "Default .minecraft";
                fallback.Source = "Default";
                fallback.GameDir = defaultMcDir;
                fallback.IsOfficialProfile = false;
                list.Add(fallback);
            }

            return list;
        }

        public static string BuildMemoryArgs(int ramGb, string baseFlags)
        {
            int maxGb = Math.Max(2, Math.Min(16, ramGb));
            int minGb = Math.Min(maxGb, Math.Max(2, maxGb / 2));

            string cleanedFlags = StripMemoryFlags(baseFlags);
            if (string.IsNullOrEmpty(cleanedFlags))
            {
                cleanedFlags = SettingsService.RecommendedG1GcFlags;
            }

            return string.Format("-Xms{0}G -Xmx{1}G {2}", minGb, maxGb, cleanedFlags).Trim();
        }

        public static string StripMemoryFlags(string javaArgs)
        {
            if (string.IsNullOrEmpty(javaArgs))
            {
                return "";
            }
            string result = Regex.Replace(javaArgs, @"(?i)(?<=^|\s)-Xm[sx]\d+[kmgKMG]?(?=\s|$)", " ");
            result = Regex.Replace(result, @"\s+", " ");
            return result.Trim();
        }

        public static string ApplyRamToOfficialProfile(ProfileEntry profile, int ramGb, string jvmFlags, out string backupPath)
        {
            backupPath = "";
            if (profile == null || !profile.IsOfficialProfile || string.IsNullOrEmpty(profile.ProfilesJsonPath))
            {
                throw new InvalidOperationException("Select an official launcher profile from launcher_profiles.json to update its JVM memory flags.");
            }

            if (!File.Exists(profile.ProfilesJsonPath))
            {
                throw new FileNotFoundException("launcher_profiles.json was not found.", profile.ProfilesJsonPath);
            }

            string rawKey = profile.Key.StartsWith("official:") ? profile.Key.Substring("official:".Length) : profile.Key;
            string raw = File.ReadAllText(profile.ProfilesJsonPath, Encoding.UTF8);
            Dictionary<string, object> root = JsonHelper.ParseObject(raw);
            if (root == null)
            {
                throw new InvalidOperationException("Could not parse launcher_profiles.json.");
            }

            Dictionary<string, object> profiles = JsonHelper.GetDict(root, "profiles");
            if (profiles == null || !profiles.ContainsKey(rawKey))
            {
                throw new InvalidOperationException("The selected profile no longer exists in launcher_profiles.json.");
            }

            Dictionary<string, object> target = profiles[rawKey] as Dictionary<string, object>;
            if (target == null)
            {
                throw new InvalidOperationException("Selected profile entry is invalid.");
            }

            backupPath = profile.ProfilesJsonPath + ".bak";
            File.Copy(profile.ProfilesJsonPath, backupPath, true);

            string existingArgs = JsonHelper.GetString(target, "javaArgs", "");
            string flagsToUse = string.IsNullOrEmpty(jvmFlags) ? StripMemoryFlags(existingArgs) : jvmFlags;
            string newArgs = BuildMemoryArgs(ramGb, flagsToUse);
            target["javaArgs"] = newArgs;

            string updatedJson = JsonHelper.SerializePretty(root);
            string tempPath = profile.ProfilesJsonPath + ".watermelonia.tmp";
            try
            {
                File.WriteAllText(tempPath, updatedJson, new UTF8Encoding(false));
                SettingsService.ReplaceFileAtomic(tempPath, profile.ProfilesJsonPath);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }

            profile.JavaArgs = newArgs;
            return newArgs;
        }
    }
}

using System;
using System.Collections.Generic;

namespace WatermeloniaLauncher
{
    public class LauncherSettings
    {
        public string ServerHost { get; set; }
        public int ServerPort { get; set; }
        public string MinecraftExePath { get; set; }
        public string ActiveInstanceDir { get; set; }
        public string SelectedProfileKey { get; set; }
        public int RamGb { get; set; }
        public string JvmFlags { get; set; }
        public string DefaultLoader { get; set; }
        public string DefaultMcVersion { get; set; }
        public string PackManifestUrl { get; set; }
        public bool AutoSyncPack { get; set; }

        // v1.3.0 UI Customization & Telemetry preferences
        public string ThemePreset { get; set; }          // emerald | crimson | alpine | brass | graphite
        public string CustomAccentHex { get; set; }      // optional #RRGGBB override
        public string BackdropMode { get; set; }         // spawn | tower | alpine | none | custom
        public int BackdropOpacity { get; set; }         // 0..65 (percent)
        public string CustomBackdropPath { get; set; }   // user-selected image path
        public int UiScalePercent { get; set; }          // 90 | 100 | 110
        public bool CompactSidebar { get; set; }         // true = 68px icon rail
        public string LaunchBehavior { get; set; }       // keep | minimize | close
        public bool AutoPingServer { get; set; }         // periodic 20s telemetry refresh

        public LauncherSettings()
        {
            ServerHost = "play.watermelonia.org";
            ServerPort = 25565;
            MinecraftExePath = SettingsService.DetectDefaultMinecraftExe();
            ActiveInstanceDir = SettingsService.GetDefaultMinecraftDir();
            SelectedProfileKey = "";
            RamGb = 12;
            JvmFlags = SettingsService.RecommendedG1GcFlags;
            DefaultLoader = "neoforge";
            DefaultMcVersion = "1.21.1";
            PackManifestUrl = SettingsService.DefaultPackManifestUrl;
            AutoSyncPack = true;

            ThemePreset = "emerald";
            CustomAccentHex = "";
            BackdropMode = "spawn";
            BackdropOpacity = 34;
            CustomBackdropPath = "";
            UiScalePercent = 100;
            CompactSidebar = false;
            LaunchBehavior = "keep";
            AutoPingServer = true;
        }
    }

    public class ProfileEntry
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string Source { get; set; }
        public string GameDir { get; set; }
        public string VersionId { get; set; }
        public string JavaArgs { get; set; }
        public bool IsOfficialProfile { get; set; }
        public string ProfilesJsonPath { get; set; }

        public ProfileEntry()
        {
            Key = "";
            Name = "Default";
            Source = "Default";
            GameDir = "";
            VersionId = "";
            JavaArgs = "";
            IsOfficialProfile = false;
            ProfilesJsonPath = "";
        }

        public string DisplayLabel
        {
            get
            {
                if (!string.IsNullOrEmpty(VersionId))
                {
                    return string.Format("[{0}] {1} ({2})", Source, Name, VersionId);
                }
                return string.Format("[{0}] {1}", Source, Name);
            }
        }

        public override string ToString()
        {
            return DisplayLabel;
        }
    }

    public class MotdSegment
    {
        public string Text { get; set; }
        public string ColorHex { get; set; }
        public bool Bold { get; set; }
        public bool Italic { get; set; }

        public MotdSegment()
        {
            Text = "";
            ColorHex = "#EEF4F6";
            Bold = false;
            Italic = false;
        }
    }

    public class ServerPingResult
    {
        public bool Online { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public int PlayersOnline { get; set; }
        public int PlayersMax { get; set; }
        public int LatencyMs { get; set; }
        public string VersionName { get; set; }
        public string PlainMotd { get; set; }
        public List<MotdSegment> MotdSegments { get; set; }
        public List<string> SamplePlayers { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime CheckedAt { get; set; }

        public ServerPingResult()
        {
            Host = "";
            VersionName = "";
            PlainMotd = "";
            MotdSegments = new List<MotdSegment>();
            SamplePlayers = new List<string>();
            ErrorMessage = "";
            CheckedAt = DateTime.Now;
        }
    }

    public class LiveMapPlayer
    {
        public string Uuid { get; set; }
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Yaw { get; set; }
        public bool Foreign { get; set; }

        public LiveMapPlayer()
        {
            Uuid = "";
            Name = "Player";
        }

        public bool IsCompanion
        {
            get
            {
                return string.Equals(Name, "MelonOps", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(Name, "Sprocket", StringComparison.OrdinalIgnoreCase);
            }
        }

        public string RoleBadge
        {
            get
            {
                if (string.Equals(Name, "MelonOps", StringComparison.OrdinalIgnoreCase)) return "HANGAR AI";
                if (string.Equals(Name, "Sprocket", StringComparison.OrdinalIgnoreCase)) return "ESCORT AI";
                return "PLAYER";
            }
        }

        public string ZoneName
        {
            get { return WorldMapService.ClassifySpawnZone(X, Y, Z); }
        }

        public string CoordsLabel
        {
            get { return string.Format("{0:0}, {1:0}, {2:0}", Math.Round(X), Math.Round(Y), Math.Round(Z)); }
        }
    }

    public class SpawnLandmark
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Badge { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public int CameraDistance { get; set; }

        public SpawnLandmark(string id, string title, string subtitle, string badge, int x, int y, int z, int dist)
        {
            Id = id;
            Title = title;
            Subtitle = subtitle;
            Badge = badge;
            X = x;
            Y = y;
            Z = z;
            CameraDistance = dist;
        }
    }

    public class ModFileItem
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string DisplayName { get; set; }
        public string ModVersion { get; set; }
        public string ModLoaderHint { get; set; }
        public bool Enabled { get; set; }
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }

        public ModFileItem()
        {
            FilePath = "";
            FileName = "";
            DisplayName = "";
            ModVersion = "";
            ModLoaderHint = "";
            Enabled = true;
        }

        public string SizeText
        {
            get { return FormatSize(SizeBytes); }
        }

        public static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024L)
            {
                return string.Format("{0:0.0} MB", bytes / (1024.0 * 1024.0));
            }
            if (bytes >= 1024L)
            {
                return string.Format("{0:0.0} KB", bytes / 1024.0);
            }
            return string.Format("{0} B", bytes);
        }
    }

    public class PackFileItem
    {
        public string FullPath { get; set; }
        public string Name { get; set; }
        public bool IsDirectory { get; set; }
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }

        public PackFileItem()
        {
            FullPath = "";
            Name = "";
        }

        public string KindText
        {
            get { return IsDirectory ? "Folder" : "ZIP"; }
        }

        public string SizeText
        {
            get { return IsDirectory ? "Folder" : ModFileItem.FormatSize(SizeBytes); }
        }
    }

    public class ModrinthProject
    {
        public string ProjectId { get; set; }
        public string Slug { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public string ProjectType { get; set; }
        public int Downloads { get; set; }
        public string IconUrl { get; set; }
        public List<string> Categories { get; set; }

        public ModrinthProject()
        {
            ProjectId = "";
            Slug = "";
            Title = "";
            Author = "";
            Description = "";
            ProjectType = "mod";
            IconUrl = "";
            Categories = new List<string>();
        }

        public string DownloadsText
        {
            get
            {
                if (Downloads >= 1000000)
                {
                    return string.Format("{0:0.0}M downloads", Downloads / 1000000.0);
                }
                if (Downloads >= 1000)
                {
                    return string.Format("{0:0.0}K downloads", Downloads / 1000.0);
                }
                return string.Format("{0} downloads", Downloads);
            }
        }
    }

    public class ModrinthVersion
    {
        public string VersionId { get; set; }
        public string Name { get; set; }
        public string VersionNumber { get; set; }
        public string VersionType { get; set; }
        public List<string> Loaders { get; set; }
        public List<string> GameVersions { get; set; }
        public List<ModrinthFile> Files { get; set; }

        public ModrinthVersion()
        {
            VersionId = "";
            Name = "";
            VersionNumber = "";
            VersionType = "";
            Loaders = new List<string>();
            GameVersions = new List<string>();
            Files = new List<ModrinthFile>();
        }
    }

    public class ModrinthFile
    {
        public string Url { get; set; }
        public string FileName { get; set; }
        public bool Primary { get; set; }
        public long SizeBytes { get; set; }
        public string Sha1 { get; set; }

        public ModrinthFile()
        {
            Url = "";
            FileName = "";
            Sha1 = "";
        }
    }

    public class PackManifest
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string McVersion { get; set; }
        public string Loader { get; set; }
        public string UpdatedAt { get; set; }
        public List<PackManifestMod> Mods { get; set; }

        public PackManifest()
        {
            Name = "Watermelonia Pack";
            Version = "4.0.0";
            McVersion = "1.21.1";
            Loader = "neoforge";
            UpdatedAt = "";
            Mods = new List<PackManifestMod>();
        }
    }

    public class PackManifestMod
    {
        public string Slug { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public string Sha1 { get; set; }
        public bool Required { get; set; }

        public PackManifestMod()
        {
            Slug = "";
            Name = "";
            FileName = "";
            Url = "";
            Sha1 = "";
            Required = true;
        }
    }

    public class PackSyncState
    {
        public string PackName { get; set; }
        public string Version { get; set; }
        public string ManifestSource { get; set; }
        public string LastSyncedAt { get; set; }
        public List<string> ManagedFiles { get; set; }

        public PackSyncState()
        {
            PackName = "";
            Version = "";
            ManifestSource = "";
            LastSyncedAt = "";
            ManagedFiles = new List<string>();
        }
    }

    public class PackSyncReport
    {
        public string ManifestName { get; set; }
        public string ManifestVersion { get; set; }
        public int Downloaded { get; set; }
        public int Updated { get; set; }
        public int Skipped { get; set; }
        public int Disabled { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Actions { get; set; }

        public PackSyncReport()
        {
            ManifestName = "";
            ManifestVersion = "";
            Errors = new List<string>();
            Actions = new List<string>();
        }
    }

    public class LauncherUpdateInfo
    {
        public string Version { get; set; }
        public string Url { get; set; }
        public string Sha1 { get; set; }
        public string Notes { get; set; }

        public LauncherUpdateInfo()
        {
            Version = "";
            Url = "";
            Sha1 = "";
            Notes = "";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WatermeloniaLauncher
{
    public class SpawnTileGrid
    {
        public const int GridSize = 1000;
        public const int MinWorldX = -498; // tile -1 starts at -500 + translate(2) = -498
        public const int MinWorldZ = -498;
        public uint[] Colors;     // 0xFFRRGGBB
        public short[] Heights;   // signed block Y
        public byte[] BlockLight; // 0..15
        public DateTime FetchedAtUtc;

        public SpawnTileGrid()
        {
            Colors = new uint[GridSize * GridSize];
            Heights = new short[GridSize * GridSize];
            BlockLight = new byte[GridSize * GridSize];
            FetchedAtUtc = DateTime.UtcNow;
        }

        public bool TrySample(int worldX, int worldZ, out uint argb, out short heightY, out byte light)
        {
            int gx = worldX - MinWorldX;
            int gz = worldZ - MinWorldZ;
            if (gx < 0 || gx >= GridSize || gz < 0 || gz >= GridSize)
            {
                argb = 0xFF0E141B;
                heightY = 63;
                light = 0;
                return false;
            }
            int idx = gz * GridSize + gx;
            argb = Colors[idx];
            heightY = Heights[idx];
            light = BlockLight[idx];
            return true;
        }
    }

    public class RenderedWorldMap
    {
        public BitmapSource Bitmap;
        public int PixelWidth;
        public int PixelHeight;
        public Func<double, double, double, Point> ProjectWorldToNormalized;
    }

    public static class WorldMapService
    {
        public const string BlueMapBaseUrl = "https://watermelonia.org/map";
        public const string MonitorUrl = "https://watermelonia.org/monitor/";
        private const string LivePlayersUrl = "https://watermelonia.org/map/maps/world/live/players.json";

        private static readonly object CacheLock = new object();
        private static SpawnTileGrid _cachedGrid = null;

        public static List<SpawnLandmark> GetSpawnLandmarks()
        {
            List<SpawnLandmark> list = new List<SpawnLandmark>();
            list.Add(new SpawnLandmark("citadel", "Sovereign Citadel Tower", "Central command spire, Quest Codex hub & Sky-Docks", "CITADEL", 0, 134, 0, 145));
            list.Add(new SpawnLandmark("hangar", "SE Hangar · MelonOps", "Airship & vehicle dealership workbench", "DEALERSHIP", 19, 121, 33, 85));
            list.Add(new SpawnLandmark("courtyard", "Courtyard · Sprocket", "Rind-armored AI bodyguard patrol & Lootr vaults", "PATROL", -12, 121, 7, 90));
            list.Add(new SpawnLandmark("eastrunway", "East Runway Flagship", "CBC autocannon gunship & flight launch deck", "AVIATION", 66, 121, 0, 110));
            list.Add(new SpawnLandmark("northbridge", "Grand North Bridge", "River canyon crossing & coastal approach", "BRIDGE", 0, 121, -48, 120));
            list.Add(new SpawnLandmark("westhighway", "Western Highway", "7-wide arterial highway to industrial quarter", "ARTERIAL", -105, 121, 0, 150));
            return list;
        }

        public static string ClassifySpawnZone(double x, double y, double z)
        {
            if (x >= 6 && x <= 44 && z >= 16 && z <= 56) return "SE Hangar";
            if (Math.Abs(x) <= 26 && Math.Abs(z) <= 26)
            {
                if (y < 108) return "Under-Citadel Vaults";
                if (y >= 132) return "Citadel Control Spire";
                return "Sovereign Courtyard";
            }
            if (x > 26 && x <= 115 && Math.Abs(z) <= 24) return "East Runway";
            if (x < -26 && x >= -195 && Math.Abs(z) <= 24) return "Western Highway";
            if (Math.Abs(x) <= 24 && z < -26 && z >= -90) return "Grand North Bridge";
            if (z > 26 && z <= 95 && x >= -55 && x < 6) return "South Garrison & Range";
            if (Math.Abs(x) <= 240 && Math.Abs(z) <= 240) return "Alpine Perimeter";
            return "Frontier Wilderness";
        }

        public static List<LiveMapPlayer> FetchLivePlayers()
        {
            List<LiveMapPlayer> list = new List<LiveMapPlayer>();
            try
            {
                ModrinthClient.EnsureTls12();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(LivePlayersUrl);
                req.Method = "GET";
                req.UserAgent = "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION;
                req.Accept = "application/json";
                req.Timeout = 4500;
                req.ReadWriteTimeout = 4500;
                req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                string raw;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    raw = ModrinthClient.ReadResponseTextBounded(resp, 512 * 1024);
                }

                Dictionary<string, object> root = JsonHelper.ParseObject(raw);
                object[] arr = JsonHelper.GetArray(root, "players");
                if (arr != null)
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        Dictionary<string, object> pd = arr[i] as Dictionary<string, object>;
                        if (pd == null) continue;

                        LiveMapPlayer p = new LiveMapPlayer();
                        p.Uuid = JsonHelper.GetString(pd, "uuid", "");
                        p.Name = JsonHelper.GetString(pd, "name", "Player");
                        p.Foreign = JsonHelper.GetBool(pd, "foreign", false);

                        Dictionary<string, object> pos = JsonHelper.GetDict(pd, "position");
                        if (pos != null)
                        {
                            p.X = ParseDouble(pos, "x", 0.0);
                            p.Y = ParseDouble(pos, "y", 121.0);
                            p.Z = ParseDouble(pos, "z", 0.0);
                        }
                        Dictionary<string, object> rot = JsonHelper.GetDict(pd, "rotation");
                        if (rot != null)
                        {
                            p.Yaw = ParseDouble(rot, "yaw", 0.0);
                        }
                        list.Add(p);
                    }
                }
            }
            catch
            {
                // Return empty list if BlueMap live endpoint is unreachable.
            }

            // Sort human players first, then companions alphabetically
            list.Sort(delegate(LiveMapPlayer a, LiveMapPlayer b)
            {
                if (a.IsCompanion != b.IsCompanion)
                {
                    return a.IsCompanion ? 1 : -1;
                }
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            return list;
        }

        private static double ParseDouble(Dictionary<string, object> dict, string key, double fallback)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null) return fallback;
            try
            {
                return Convert.ToDouble(dict[key], CultureInfo.InvariantCulture);
            }
            catch
            {
                return fallback;
            }
        }

        public static SpawnTileGrid GetOrFetchSpawnGrid(bool forceRefresh)
        {
            lock (CacheLock)
            {
                if (!forceRefresh && _cachedGrid != null &&
                    (DateTime.UtcNow - _cachedGrid.FetchedAtUtc).TotalSeconds < 90)
                {
                    return _cachedGrid;
                }
            }

            ModrinthClient.EnsureTls12();
            SpawnTileGrid grid = new SpawnTileGrid();
            int loadedTiles = 0;

            for (int tz = -1; tz <= 0; tz++)
            {
                for (int tx = -1; tx <= 0; tx++)
                {
                    string url = string.Format("{0}/maps/world/tiles/1/x{1}/z{2}.png", BlueMapBaseUrl, tx, tz);
                    if (DownloadAndUnpackTile(url, grid, (tx + 1) * 500, (tz + 1) * 500))
                    {
                        loadedTiles++;
                    }
                }
            }

            if (loadedTiles == 0)
            {
                throw new IOException("Could not reach live 3D map tile server at watermelonia.org/map.");
            }

            grid.FetchedAtUtc = DateTime.UtcNow;
            lock (CacheLock)
            {
                _cachedGrid = grid;
            }
            return grid;
        }

        private static bool DownloadAndUnpackTile(string url, SpawnTileGrid grid, int destOffsetX, int destOffsetZ)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.UserAgent = "WatermeloniaLauncher/" + SettingsService.CURRENT_LAUNCHER_VERSION;
                req.Timeout = 10000;
                req.ReadWriteTimeout = 10000;

                byte[] rawBytes;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream s = resp.GetResponseStream())
                using (MemoryStream ms = new MemoryStream())
                {
                    byte[] buf = new byte[16384];
                    int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    {
                        ms.Write(buf, 0, n);
                    }
                    rawBytes = ms.ToArray();
                }

                using (MemoryStream imgStream = new MemoryStream(rawBytes))
                {
                    PngBitmapDecoder decoder = new PngBitmapDecoder(
                        imgStream,
                        BitmapCreateOptions.PreservePixelFormat,
                        BitmapCacheOption.OnLoad);

                    BitmapSource frame = decoder.Frames[0];
                    if (frame.Format != PixelFormats.Bgra32)
                    {
                        frame = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
                    }

                    int w = frame.PixelWidth;
                    int h = frame.PixelHeight;
                    if (w < 500 || h < 1001) return false;

                    int stride = w * 4;
                    byte[] pixels = new byte[stride * h];
                    frame.CopyPixels(pixels, stride, 0);

                    int metaRowOffset = 501;
                    for (int pz = 0; pz < 500; pz++)
                    {
                        int colorRowStart = pz * stride;
                        int metaRowStart = (metaRowOffset + pz) * stride;
                        int gz = destOffsetZ + pz;
                        int gridRow = gz * SpawnTileGrid.GridSize + destOffsetX;

                        for (int px = 0; px < 500; px++)
                        {
                            int cIdx = colorRowStart + px * 4;
                            byte cb = pixels[cIdx];
                            byte cg = pixels[cIdx + 1];
                            byte cr = pixels[cIdx + 2];
                            byte ca = pixels[cIdx + 3];

                            int mIdx = metaRowStart + px * 4;
                            byte mb = pixels[mIdx];
                            byte mg = pixels[mIdx + 1];
                            byte mr = pixels[mIdx + 2];

                            int gIdx = gridRow + px;
                            if (ca < 16)
                            {
                                grid.Colors[gIdx] = 0xFF0E141B;
                                grid.Heights[gIdx] = 62;
                                grid.BlockLight[gIdx] = 0;
                            }
                            else
                            {
                                grid.Colors[gIdx] = 0xFF000000u | ((uint)cr << 16) | ((uint)cg << 8) | cb;
                                short hy = (short)((mg << 8) | mb);
                                if (hy < -64 || hy > 320) hy = 63;
                                grid.Heights[gIdx] = hy;
                                grid.BlockLight[gIdx] = mr;
                            }
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static RenderedWorldMap Render2DTactical(SpawnTileGrid grid, int centerX, int centerZ, int radiusBlocks)
        {
            int outW = 680;
            int outH = 420;
            uint[] outBuf = new uint[outW * outH];

            double spanX = radiusBlocks * 2.0;
            double spanZ = spanX * ((double)outH / outW);
            double minX = centerX - spanX * 0.5;
            double minZ = centerZ - spanZ * 0.5;

            for (int py = 0; py < outH; py++)
            {
                int wz = (int)Math.Floor(minZ + ((py + 0.5) / outH) * spanZ);
                bool gridLineZ = ((wz & 63) == 0);
                int rowOff = py * outW;

                for (int px = 0; px < outW; px++)
                {
                    int wx = (int)Math.Floor(minX + ((px + 0.5) / outW) * spanX);
                    uint argb;
                    short h0;
                    byte light;
                    grid.TrySample(wx, wz, out argb, out h0, out light);

                    uint dummyC;
                    short hW;
                    short hN;
                    byte dummyL;
                    grid.TrySample(wx - 1, wz, out dummyC, out hW, out dummyL);
                    grid.TrySample(wx, wz - 1, out dummyC, out hN, out dummyL);

                    int slope = (h0 - hW) + (h0 - hN);
                    double shade = 1.0 + Math.Max(-0.30, Math.Min(0.28, slope * 0.045));
                    double warmGlow = (light > 3) ? (light * 0.012) : 0.0;

                    uint shaded = ShadeColor(argb, shade, warmGlow);
                    if (gridLineZ || ((wx & 63) == 0))
                    {
                        shaded = BlendOverlay(shaded, 0xFF1E2D3B, 0.22);
                    }
                    outBuf[rowOff + px] = shaded;
                }
            }

            WriteableBitmap wb = CreateFrozenBitmap(outW, outH, outBuf);
            RenderedWorldMap res = new RenderedWorldMap();
            res.Bitmap = wb;
            res.PixelWidth = outW;
            res.PixelHeight = outH;
            res.ProjectWorldToNormalized = delegate(double x, double y, double z)
            {
                double u = (x - minX) / spanX;
                double v = (z - minZ) / spanZ;
                return new Point(u, v);
            };
            return res;
        }

        public static RenderedWorldMap Render3DIsometric(
            SpawnTileGrid grid,
            int centerX,
            int centerZ,
            int radiusBlocks,
            int rotationQuarterTurns)
        {
            int outW = 680;
            int outH = 420;
            uint[] outBuf = new uint[outW * outH];

            // Subtle twilight atmospheric gradient background
            for (int py = 0; py < outH; py++)
            {
                double t = (double)py / outH;
                byte br = (byte)(10 + t * 8);
                byte bg = (byte)(15 + t * 11);
                byte bb = (byte)(22 + t * 14);
                uint sky = 0xFF000000u | ((uint)br << 16) | ((uint)bg << 8) | bb;
                int ro = py * outW;
                for (int px = 0; px < outW; px++)
                {
                    outBuf[ro + px] = sky;
                }
            }

            int rot = ((rotationQuarterTurns % 4) + 4) % 4;
            int R = Math.Max(50, Math.Min(210, radiusBlocks));
            double cellPx = (outW * 0.47) / R;
            int halfW = Math.Max(1, (int)Math.Ceiling(cellPx));
            double yScale = cellPx * 0.72;
            double baseY = 92.0;
            double cxScreen = outW * 0.5;
            double cyScreen = outH * 0.53;

            for (int rx = -R; rx <= R; rx++)
            {
                for (int rz = -R; rz <= R; rz++)
                {
                    int wx, wz;
                    MapRotatedToWorld(rx, rz, rot, centerX, centerZ, out wx, out wz);

                    uint colTop;
                    short h0;
                    byte light;
                    if (!grid.TrySample(wx, wz, out colTop, out h0, out light))
                    {
                        continue;
                    }

                    // Neighbor heights in rotated screen-front directions (+rx and +rz) for vertical wall extrusion
                    int wxFrontR, wzFrontR, wxFrontL, wzFrontL, wxBack, wzBack;
                    MapRotatedToWorld(rx + 1, rz, rot, centerX, centerZ, out wxFrontR, out wzFrontR);
                    MapRotatedToWorld(rx, rz + 1, rot, centerX, centerZ, out wxFrontL, out wzFrontL);
                    MapRotatedToWorld(rx - 1, rz - 1, rot, centerX, centerZ, out wxBack, out wzBack);

                    uint dc;
                    byte dl;
                    short hFrontR, hFrontL, hBack;
                    grid.TrySample(wxFrontR, wzFrontR, out dc, out hFrontR, out dl);
                    grid.TrySample(wxFrontL, wzFrontL, out dc, out hFrontL, out dl);
                    grid.TrySample(wxBack, wzBack, out dc, out hBack, out dl);

                    double sx = cxScreen + (rx - rz) * cellPx;
                    double syTop = cyScreen + (rx + rz) * (cellPx * 0.5) - (h0 - baseY) * yScale;

                    int x0 = (int)Math.Round(sx - halfW);
                    int xMid = (int)Math.Round(sx);
                    int x1 = (int)Math.Round(sx + halfW);
                    if (x1 < 0 || x0 >= outW) continue;

                    int yTopPx = (int)Math.Round(syTop);
                    int capH = Math.Max(1, (int)Math.Ceiling(cellPx * 0.95));

                    double slopeShade = 1.0 + Math.Max(-0.24, Math.Min(0.24, (h0 - hBack) * 0.04));
                    double warmGlow = (light > 3) ? (light * 0.015) : 0.0;
                    uint topShaded = ShadeColor(colTop, slopeShade, warmGlow);

                    // For tall structural Citadel / Bridge / Runway drops (drop >= 7 blocks at Y >= 98),
                    // use dark polished-deepslate structural wall material instead of extruding white snow caps!
                    uint wallBaseL = (h0 >= 98 && (h0 - hFrontL) >= 7) ? 0xFF4A505A : colTop;
                    uint wallBaseR = (h0 >= 98 && (h0 - hFrontR) >= 7) ? 0xFF4A505A : colTop;
                    if (rx == R || rz == R)
                    {
                        if (h0 >= 98)
                        {
                            wallBaseL = 0xFF4A505A;
                            wallBaseR = 0xFF4A505A;
                        }
                    }

                    // Draw extruded front-left wall (+rz)
                    short minLeft = Math.Max((short)56, hFrontL);
                    if (rx == R || rz == R) minLeft = 56;
                    if (h0 > minLeft)
                    {
                        int yBotL = (int)Math.Round(cyScreen + (rx + rz) * (cellPx * 0.5) - (minLeft - baseY) * yScale) + capH;
                        uint leftShaded = ShadeColor(wallBaseL, 0.72, warmGlow * 0.45);
                        FillRectClipped(outBuf, outW, outH, x0, yTopPx + capH, Math.Max(x0 + 1, xMid), yBotL, leftShaded);
                    }

                    // Draw extruded front-right wall (+rx)
                    short minRight = Math.Max((short)56, hFrontR);
                    if (rx == R || rz == R) minRight = 56;
                    if (h0 > minRight)
                    {
                        int yBotR = (int)Math.Round(cyScreen + (rx + rz) * (cellPx * 0.5) - (minRight - baseY) * yScale) + capH;
                        uint rightShaded = ShadeColor(wallBaseR, 0.52, warmGlow * 0.35);
                        FillRectClipped(outBuf, outW, outH, xMid, yTopPx + capH, Math.Max(xMid + 1, x1), yBotR, rightShaded);
                    }

                    // Draw top block surface cap
                    FillRectClipped(outBuf, outW, outH, x0, yTopPx, Math.Max(x0 + 1, x1), yTopPx + capH, topShaded);
                }
            }

            WriteableBitmap wb = CreateFrozenBitmap(outW, outH, outBuf);
            RenderedWorldMap res = new RenderedWorldMap();
            res.Bitmap = wb;
            res.PixelWidth = outW;
            res.PixelHeight = outH;
            res.ProjectWorldToNormalized = delegate(double x, double y, double z)
            {
                double dx = x - centerX;
                double dz = z - centerZ;
                double rx, rz;
                MapWorldDeltaToRotated(dx, dz, rot, out rx, out rz);
                double sx = cxScreen + (rx - rz) * cellPx;
                double sy = cyScreen + (rx + rz) * (cellPx * 0.5) - (y - baseY) * yScale;
                return new Point(sx / outW, sy / outH);
            };
            return res;
        }

        private static void MapRotatedToWorld(int rx, int rz, int rot, int centerX, int centerZ, out int wx, out int wz)
        {
            int dx, dz;
            if (rot == 0) { dx = rx; dz = rz; }
            else if (rot == 1) { dx = -rz; dz = rx; }
            else if (rot == 2) { dx = -rx; dz = -rz; }
            else { dx = rz; dz = -rx; }
            wx = centerX + dx;
            wz = centerZ + dz;
        }

        private static void MapWorldDeltaToRotated(double dx, double dz, int rot, out double rx, out double rz)
        {
            if (rot == 0) { rx = dx; rz = dz; }
            else if (rot == 1) { rx = dz; rz = -dx; }
            else if (rot == 2) { rx = -dx; rz = -dz; }
            else { rx = -dz; rz = dx; }
        }

        private static void FillRectClipped(uint[] buf, int w, int h, int x0, int y0, int x1, int y1, uint color)
        {
            if (x0 < 0) x0 = 0;
            if (y0 < 0) y0 = 0;
            if (x1 > w) x1 = w;
            if (y1 > h) y1 = h;
            if (x0 >= x1 || y0 >= y1) return;

            for (int y = y0; y < y1; y++)
            {
                int row = y * w;
                for (int x = x0; x < x1; x++)
                {
                    buf[row + x] = color;
                }
            }
        }

        private static uint ShadeColor(uint argb, double factor, double warmAdd)
        {
            int r = (int)(((argb >> 16) & 0xFF) * factor + warmAdd * 235.0);
            int g = (int)(((argb >> 8) & 0xFF) * factor + warmAdd * 175.0);
            int b = (int)((argb & 0xFF) * factor + warmAdd * 75.0);
            if (r < 0) r = 0; else if (r > 255) r = 255;
            if (g < 0) g = 0; else if (g > 255) g = 255;
            if (b < 0) b = 0; else if (b > 255) b = 255;
            return 0xFF000000u | ((uint)r << 16) | ((uint)g << 8) | (uint)b;
        }

        private static uint BlendOverlay(uint baseArgb, uint overArgb, double alpha)
        {
            int br = (int)((baseArgb >> 16) & 0xFF);
            int bg = (int)((baseArgb >> 8) & 0xFF);
            int bb = (int)(baseArgb & 0xFF);

            int or = (int)((overArgb >> 16) & 0xFF);
            int og = (int)((overArgb >> 8) & 0xFF);
            int ob = (int)(overArgb & 0xFF);

            int r = (int)(br * (1.0 - alpha) + or * alpha);
            int g = (int)(bg * (1.0 - alpha) + og * alpha);
            int b = (int)(bb * (1.0 - alpha) + ob * alpha);
            return 0xFF000000u | ((uint)r << 16) | ((uint)g << 8) | (uint)b;
        }

        private static WriteableBitmap CreateFrozenBitmap(int w, int h, uint[] pixels)
        {
            WriteableBitmap wb = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new Int32Rect(0, 0, w, h), pixels, w * 4, 0);
            wb.Freeze();
            return wb;
        }

        public static string BuildBlueMapDeepLink(int x, int y, int z, int distance, bool flatView)
        {
            string mode = flatView ? "flat" : "perspective";
            string pitch = flatView ? "-1.57" : "-0.58";
            string yaw = flatView ? "0" : "0.55";
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0}/#world:{1}:{2}:{3}:{4}:{5}:{6}:0:0:{7}",
                BlueMapBaseUrl, x, y, z, Math.Max(30, distance), pitch, yaw, mode);
        }

        public static void OpenAppWindowOrBrowser(string url)
        {
            string[] appBrowsers = new string[]
            {
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe"
            };

            for (int i = 0; i < appBrowsers.Length; i++)
            {
                try
                {
                    if (File.Exists(appBrowsers[i]))
                    {
                        ProcessStartInfo psi = new ProcessStartInfo();
                        psi.FileName = appBrowsers[i];
                        psi.Arguments = "--app=\"" + url + "\" --window-size=1280,820";
                        psi.UseShellExecute = true;
                        Process.Start(psi);
                        return;
                    }
                }
                catch { }
            }

            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}

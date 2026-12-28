using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace WatermeloniaLauncher
{
    public static class IconCache
    {
        private const string UserAgent = "WatermeloniaLauncher/1.0 (https://play.watermelonia.org)";
        private const int MaxIconBytes = 2 * 1024 * 1024;
        private const int MaxCacheEntries = 256;
        private static readonly TimeSpan FailureRetryTtl = TimeSpan.FromMinutes(5);
        private static readonly object SyncLock = new object();
        private static readonly Dictionary<string, BitmapImage> Cache = new Dictionary<string, BitmapImage>(StringComparer.OrdinalIgnoreCase);
        private static readonly Queue<string> CacheOrder = new Queue<string>();
        private static readonly Dictionary<string, DateTime> FailedUrls = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> InFlight = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static bool TryGetCached(string url, out BitmapImage image)
        {
            image = null;
            if (string.IsNullOrEmpty(url))
            {
                return false;
            }
            lock (SyncLock)
            {
                if (Cache.ContainsKey(url))
                {
                    image = Cache[url];
                    return image != null;
                }
            }
            return false;
        }

        public static void LoadAsync(string url, Action<BitmapImage> onLoaded)
        {
            if (string.IsNullOrEmpty(url) || onLoaded == null)
            {
                return;
            }

            // Skip obvious WebP URLs only if decode fails — still try once because Windows 10/11 WIC often decodes WebP.
            lock (SyncLock)
            {
                if (Cache.ContainsKey(url))
                {
                    BitmapImage cached = Cache[url];
                    if (cached != null) onLoaded(cached);
                    return;
                }
                DateTime failedAt;
                if (FailedUrls.TryGetValue(url, out failedAt))
                {
                    if ((DateTime.UtcNow - failedAt) < FailureRetryTtl)
                    {
                        return;
                    }
                    FailedUrls.Remove(url);
                }
                if (InFlight.Contains(url))
                {
                    return;
                }
                InFlight.Add(url);
            }

            Task.Run(delegate
            {
                BitmapImage decoded = null;
                try
                {
                    ModrinthClient.EnsureTls12();
                    Uri uri;
                    if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    {
                        throw new InvalidOperationException("Unsupported icon URL scheme.");
                    }

                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(uri);
                    req.Method = "GET";
                    req.UserAgent = UserAgent;
                    req.Timeout = 10000;
                    req.ReadWriteTimeout = 10000;

                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (Stream stream = resp.GetResponseStream())
                    using (MemoryStream ms = new MemoryStream())
                    {
                        byte[] buf = new byte[8192];
                        int total = 0;
                        int read;
                        while ((read = stream.Read(buf, 0, buf.Length)) > 0)
                        {
                            total += read;
                            if (total > MaxIconBytes)
                            {
                                throw new InvalidDataException("Icon exceeds maximum allowed size.");
                            }
                            ms.Write(buf, 0, read);
                        }

                        byte[] raw = ms.ToArray();
                        using (MemoryStream imgStream = new MemoryStream(raw))
                        {
                            BitmapImage bmp = new BitmapImage();
                            bmp.BeginInit();
                            bmp.CacheOption = BitmapCacheOption.OnLoad;
                            bmp.DecodePixelWidth = 80;
                            bmp.StreamSource = imgStream;
                            bmp.EndInit();
                            bmp.Freeze();
                            decoded = bmp;
                        }
                    }
                }
                catch
                {
                    decoded = null;
                }

                lock (SyncLock)
                {
                    InFlight.Remove(url);
                    if (decoded != null)
                    {
                        FailedUrls.Remove(url);
                        if (!Cache.ContainsKey(url))
                        {
                            CacheOrder.Enqueue(url);
                        }
                        Cache[url] = decoded;
                        while (Cache.Count > MaxCacheEntries && CacheOrder.Count > 0)
                        {
                            string oldest = CacheOrder.Dequeue();
                            Cache.Remove(oldest);
                        }
                    }
                    else
                    {
                        FailedUrls[url] = DateTime.UtcNow;
                    }
                }

                if (decoded != null)
                {
                    onLoaded(decoded);
                }
            });
        }
    }
}

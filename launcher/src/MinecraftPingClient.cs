using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace WatermeloniaLauncher
{
    public static class MinecraftPingClient
    {
        private static readonly Dictionary<char, string> LegacyColors = new Dictionary<char, string>
        {
            { '0', "#3B4A42" }, // black shifted slightly visible on dark card
            { '1', "#3B6FD4" },
            { '2', "#2E9E56" },
            { '3', "#28A3A3" },
            { '4', "#C94444" },
            { '5', "#A64DC9" },
            { '6', "#F2A93B" },
            { '7', "#B5C9BE" },
            { '8', "#70887C" },
            { '9', "#5C8AFF" },
            { 'a', "#55FF7F" },
            { 'b', "#55F2FF" },
            { 'c', "#FF6475" },
            { 'd', "#FF73E6" },
            { 'e', "#FFE866" },
            { 'f', "#ECF7F1" }
        };

        private static readonly Dictionary<string, string> NamedColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "black", "#3B4A42" },
            { "dark_blue", "#3B6FD4" },
            { "dark_green", "#2E9E56" },
            { "dark_aqua", "#28A3A3" },
            { "dark_red", "#C94444" },
            { "dark_purple", "#A64DC9" },
            { "gold", "#F2A93B" },
            { "gray", "#B5C9BE" },
            { "dark_gray", "#70887C" },
            { "blue", "#5C8AFF" },
            { "green", "#55FF7F" },
            { "aqua", "#55F2FF" },
            { "red", "#FF6475" },
            { "light_purple", "#FF73E6" },
            { "yellow", "#FFE866" },
            { "white", "#ECF7F1" }
        };

        public static ServerPingResult Ping(string host, int port, int timeoutMs)
        {
            ServerPingResult result = new ServerPingResult();
            result.Host = host;
            result.Port = port;
            result.CheckedAt = DateTime.Now;

            if (string.IsNullOrEmpty(host))
            {
                result.ErrorMessage = "Server host is empty.";
                return result;
            }

            if (port < 1 || port > 65535)
            {
                port = 25565;
                result.Port = port;
            }

            TcpClient client = null;
            try
            {
                client = new TcpClient();
                client.ReceiveTimeout = timeoutMs;
                client.SendTimeout = timeoutMs;
                client.NoDelay = true;

                Stopwatch connectTimer = Stopwatch.StartNew();
                IAsyncResult ar = client.BeginConnect(host, port, null, null);
                bool connected = ar.AsyncWaitHandle.WaitOne(timeoutMs);
                if (!connected || !client.Connected)
                {
                    result.ErrorMessage = "Connection timed out.";
                    return result;
                }
                client.EndConnect(ar);
                connectTimer.Stop();

                NetworkStream stream = client.GetStream();
                stream.ReadTimeout = timeoutMs;
                stream.WriteTimeout = timeoutMs;

                // Build Handshake Packet (ID 0x00, Next State = 1 for Status)
                byte[] handshakeData;
                using (MemoryStream ms = new MemoryStream())
                {
                    WriteVarInt(ms, 0x00);
                    WriteVarInt(ms, 769); // modern protocol; servers reply with their version info
                    WriteString(ms, host);
                    WriteUInt16BigEndian(ms, (ushort)port);
                    WriteVarInt(ms, 1);
                    handshakeData = ms.ToArray();
                }

                WritePacket(stream, handshakeData);

                // Status Request Packet (ID 0x00, empty payload)
                WritePacket(stream, new byte[] { 0x00 });

                // Read Status Response Packet
                int responseLength = ReadVarInt(stream);
                if (responseLength <= 0 || responseLength > 2 * 1024 * 1024)
                {
                    result.ErrorMessage = "Invalid status response length.";
                    return result;
                }

                int packetId = ReadVarInt(stream);
                if (packetId != 0x00)
                {
                    result.ErrorMessage = string.Format("Unexpected status packet ID: {0}", packetId);
                    return result;
                }

                string json = ReadString(stream);
                Dictionary<string, object> root = JsonHelper.ParseObject(json);
                if (root == null)
                {
                    result.ErrorMessage = "Malformed server status JSON.";
                    return result;
                }

                Dictionary<string, object> versionDict = JsonHelper.GetDict(root, "version");
                if (versionDict != null)
                {
                    result.VersionName = StripFormattingCodes(JsonHelper.GetString(versionDict, "name", ""));
                }

                Dictionary<string, object> playersDict = JsonHelper.GetDict(root, "players");
                if (playersDict != null)
                {
                    int rawOnline = JsonHelper.GetInt(playersDict, "online", 0);
                    int aiCount = 0;
                    result.PlayersMax = JsonHelper.GetInt(playersDict, "max", 0);
                    object[] sampleArr = JsonHelper.GetArray(playersDict, "sample");
                    if (sampleArr != null)
                    {
                        for (int s = 0; s < sampleArr.Length; s++)
                        {
                            Dictionary<string, object> pEntry = sampleArr[s] as Dictionary<string, object>;
                            if (pEntry != null)
                            {
                                string pName = StripFormattingCodes(JsonHelper.GetString(pEntry, "name", "")).Trim();
                                if (string.IsNullOrEmpty(pName)) continue;
                                if (IsAiPlayer(pName))
                                {
                                    aiCount++;
                                    continue;
                                }
                                result.SamplePlayers.Add(pName);
                            }
                        }
                    }
                    result.PlayersOnline = Math.Max(0, rawOnline - aiCount);
                }

                if (root.ContainsKey("description"))
                {
                    result.MotdSegments = ParseDescription(root["description"]);
                    result.PlainMotd = BuildPlainMotd(result.MotdSegments);
                }

                // Measure real Ping/Pong RTT
                int rttMs = (int)Math.Max(1, connectTimer.ElapsedMilliseconds);
                try
                {
                    long payload = DateTime.UtcNow.Ticks;
                    byte[] pingPacket;
                    using (MemoryStream pms = new MemoryStream())
                    {
                        WriteVarInt(pms, 0x01);
                        WriteInt64BigEndian(pms, payload);
                        pingPacket = pms.ToArray();
                    }

                    Stopwatch rttTimer = Stopwatch.StartNew();
                    WritePacket(stream, pingPacket);
                    int pongLen = ReadVarInt(stream);
                    if (pongLen >= 9)
                    {
                        int pongId = ReadVarInt(stream);
                        if (pongId == 0x01)
                        {
                            ReadExact(stream, 8);
                            rttTimer.Stop();
                            rttMs = (int)Math.Max(1, rttTimer.ElapsedMilliseconds);
                        }
                    }
                }
                catch
                {
                    // Fallback to TCP connect timing if server closes before Pong.
                }

                result.LatencyMs = rttMs;
                result.Online = true;
                return result;
            }
            catch (SocketException ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return result;
            }
            finally
            {
                if (client != null)
                {
                    try { client.Close(); } catch { }
                }
            }
        }

        public static List<MotdSegment> ParseDescription(object description)
        {
            List<MotdSegment> segments = new List<MotdSegment>();
            if (description == null)
            {
                return segments;
            }

            AppendComponent(description, "#ECF7F1", false, false, segments);
            return segments;
        }

        private static void AppendComponent(object node, string parentColor, bool parentBold, bool parentItalic, List<MotdSegment> output)
        {
            if (node == null)
            {
                return;
            }

            string textStr = node as string;
            if (textStr != null)
            {
                ParseLegacyText(textStr, parentColor, parentBold, parentItalic, output);
                return;
            }

            Dictionary<string, object> dict = node as Dictionary<string, object>;
            if (dict == null)
            {
                return;
            }

            string color = parentColor;
            string rawColor = JsonHelper.GetString(dict, "color", "");
            if (!string.IsNullOrEmpty(rawColor))
            {
                color = ResolveColorHex(rawColor, parentColor);
            }

            bool bold = dict.ContainsKey("bold") ? JsonHelper.GetBool(dict, "bold", parentBold) : parentBold;
            bool italic = dict.ContainsKey("italic") ? JsonHelper.GetBool(dict, "italic", parentItalic) : parentItalic;

            string text = JsonHelper.GetString(dict, "text", "");
            if (!string.IsNullOrEmpty(text))
            {
                ParseLegacyText(text, color, bold, italic, output);
            }

            object[] extra = JsonHelper.GetArray(dict, "extra");
            if (extra != null)
            {
                for (int i = 0; i < extra.Length; i++)
                {
                    AppendComponent(extra[i], color, bold, italic, output);
                }
            }
        }

        private static void ParseLegacyText(string text, string startColor, bool startBold, bool startItalic, List<MotdSegment> output)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            string color = startColor;
            bool bold = startBold;
            bool italic = startItalic;
            StringBuilder buffer = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\u00A7' && i + 1 < text.Length)
                {
                    if (buffer.Length > 0)
                    {
                        AddSegment(output, buffer.ToString(), color, bold, italic);
                        buffer.Length = 0;
                    }

                    char code = char.ToLowerInvariant(text[i + 1]);
                    if (code == 'x' && i + 13 < text.Length)
                    {
                        // Hex sequence §x§R§R§G§G§B§B
                        StringBuilder hex = new StringBuilder("#");
                        bool validHex = true;
                        for (int h = 0; h < 6; h++)
                        {
                            if (text[i + 2 + h * 2] != '\u00A7')
                            {
                                validHex = false;
                                break;
                            }
                            hex.Append(text[i + 3 + h * 2]);
                        }
                        if (validHex)
                        {
                            color = hex.ToString();
                            i += 13;
                            continue;
                        }
                    }

                    if (LegacyColors.ContainsKey(code))
                    {
                        color = LegacyColors[code];
                        bold = false;
                        italic = false;
                    }
                    else if (code == 'l')
                    {
                        bold = true;
                    }
                    else if (code == 'o')
                    {
                        italic = true;
                    }
                    else if (code == 'r')
                    {
                        color = "#ECF7F1";
                        bold = false;
                        italic = false;
                    }
                    i++;
                    continue;
                }

                if (c != '\r')
                {
                    buffer.Append(c);
                }
            }

            if (buffer.Length > 0)
            {
                AddSegment(output, buffer.ToString(), color, bold, italic);
            }
        }

        private static void AddSegment(List<MotdSegment> list, string text, string color, bool bold, bool italic)
        {
            MotdSegment seg = new MotdSegment();
            seg.Text = text;
            seg.ColorHex = color;
            seg.Bold = bold;
            seg.Italic = italic;
            list.Add(seg);
        }

        private static string ResolveColorHex(string rawColor, string fallback)
        {
            if (rawColor.StartsWith("#") && rawColor.Length == 7)
            {
                return rawColor;
            }
            if (NamedColors.ContainsKey(rawColor))
            {
                return NamedColors[rawColor];
            }
            return fallback;
        }

        public static string StripFormattingCodes(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "";
            }
            StringBuilder sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == '\u00A7' && i + 1 < input.Length)
                {
                    i++;
                    continue;
                }
                sb.Append(input[i]);
            }
            return sb.ToString();
        }

        private static string BuildPlainMotd(List<MotdSegment> segments)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < segments.Count; i++)
            {
                sb.Append(segments[i].Text);
            }
            return sb.ToString().Trim();
        }

        private static void WritePacket(Stream stream, byte[] payload)
        {
            byte[] header;
            using (MemoryStream ms = new MemoryStream())
            {
                WriteVarInt(ms, payload.Length);
                header = ms.ToArray();
            }
            stream.Write(header, 0, header.Length);
            stream.Write(payload, 0, payload.Length);
            stream.Flush();
        }

        private static void WriteVarInt(Stream stream, int value)
        {
            uint uval = (uint)value;
            while (true)
            {
                if ((uval & ~0x7Fu) == 0)
                {
                    stream.WriteByte((byte)uval);
                    return;
                }
                stream.WriteByte((byte)((uval & 0x7Fu) | 0x80u));
                uval >>= 7;
            }
        }

        private static int ReadVarInt(Stream stream)
        {
            int numRead = 0;
            int result = 0;
            while (true)
            {
                int read = stream.ReadByte();
                if (read < 0)
                {
                    throw new EndOfStreamException("Server closed connection while reading VarInt.");
                }
                int value = read & 0x7F;
                result |= (value << (7 * numRead));
                numRead++;
                if (numRead > 5)
                {
                    throw new InvalidDataException("VarInt is too big.");
                }
                if ((read & 0x80) == 0)
                {
                    break;
                }
            }
            return result;
        }

        private static void WriteString(Stream stream, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            WriteVarInt(stream, bytes.Length);
            stream.Write(bytes, 0, bytes.Length);
        }

        private static string ReadString(Stream stream)
        {
            int len = ReadVarInt(stream);
            if (len < 0 || len > 2 * 1024 * 1024)
            {
                throw new InvalidDataException("Invalid string length from server.");
            }
            byte[] bytes = ReadExact(stream, len);
            return Encoding.UTF8.GetString(bytes);
        }

        private static byte[] ReadExact(Stream stream, int count)
        {
            byte[] buffer = new byte[count];
            int offset = 0;
            while (offset < count)
            {
                int read = stream.Read(buffer, offset, count - offset);
                if (read <= 0)
                {
                    throw new EndOfStreamException("Unexpected end of stream from server.");
                }
                offset += read;
            }
            return buffer;
        }

        private static void WriteUInt16BigEndian(Stream stream, ushort value)
        {
            stream.WriteByte((byte)((value >> 8) & 0xFF));
            stream.WriteByte((byte)(value & 0xFF));
        }

        private static void WriteInt64BigEndian(Stream stream, long value)
        {
            for (int i = 7; i >= 0; i--)
            {
                stream.WriteByte((byte)((value >> (i * 8)) & 0xFF));
            }
        }

        private static bool IsAiPlayer(string name)
        {
            return string.Equals(name, "Sprocket", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "MelonOps", StringComparison.OrdinalIgnoreCase);
        }    }
}

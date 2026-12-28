using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.Script.Serialization;

namespace WatermeloniaLauncher
{
    public static class JsonHelper
    {
        public const int MaxJsonLengthBytes = 16 * 1024 * 1024;

        public static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = MaxJsonLengthBytes;
            serializer.RecursionLimit = 200;
            return serializer;
        }

        public static Dictionary<string, object> ParseObject(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            JavaScriptSerializer serializer = CreateSerializer();
            return serializer.DeserializeObject(json) as Dictionary<string, object>;
        }

        public static object ParseAny(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            JavaScriptSerializer serializer = CreateSerializer();
            return serializer.DeserializeObject(json);
        }

        public static string SerializePretty(object obj)
        {
            JavaScriptSerializer serializer = CreateSerializer();
            string compact = serializer.Serialize(obj);
            return FormatJson(compact);
        }

        public static Dictionary<string, object> GetDict(Dictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.ContainsKey(key))
            {
                return null;
            }
            return dict[key] as Dictionary<string, object>;
        }

        public static object[] GetArray(Dictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.ContainsKey(key))
            {
                return null;
            }
            object val = dict[key];
            object[] arr = val as object[];
            if (arr != null)
            {
                return arr;
            }
            ArrayList list = val as ArrayList;
            if (list != null)
            {
                return list.ToArray();
            }
            return null;
        }

        public static string GetString(Dictionary<string, object> dict, string key, string fallback)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null)
            {
                return fallback;
            }
            return Convert.ToString(dict[key], CultureInfo.InvariantCulture);
        }

        public static int GetInt(Dictionary<string, object> dict, string key, int fallback)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null)
            {
                return fallback;
            }
            try
            {
                return Convert.ToInt32(dict[key]);
            }
            catch
            {
                return fallback;
            }
        }

        public static long GetLong(Dictionary<string, object> dict, string key, long fallback)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null)
            {
                return fallback;
            }
            try
            {
                return Convert.ToInt64(dict[key]);
            }
            catch
            {
                return fallback;
            }
        }

        public static bool GetBool(Dictionary<string, object> dict, string key, bool fallback)
        {
            if (dict == null || !dict.ContainsKey(key) || dict[key] == null)
            {
                return fallback;
            }
            try
            {
                return Convert.ToBoolean(dict[key]);
            }
            catch
            {
                return fallback;
            }
        }

        public static string FormatJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return "";
            }

            long doubled = (long)json.Length * 2L;
            int initialCapacity = (int)Math.Min(doubled, 4L * 1024L * 1024L);
            StringBuilder sb = new StringBuilder(initialCapacity);
            bool inQuotes = false;
            bool escaped = false;
            int indent = 0;

            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];

                if (escaped)
                {
                    sb.Append(ch);
                    escaped = false;
                    continue;
                }

                if (ch == '\\' && inQuotes)
                {
                    sb.Append(ch);
                    escaped = true;
                    continue;
                }

                if (ch == '"')
                {
                    sb.Append(ch);
                    inQuotes = !inQuotes;
                    continue;
                }

                if (inQuotes)
                {
                    sb.Append(ch);
                    continue;
                }

                if (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n')
                {
                    continue;
                }

                if (ch == '{' || ch == '[')
                {
                    sb.Append(ch);
                    int next = PeekNonWhitespace(json, i + 1);
                    if ((ch == '{' && next == '}') || (ch == '[' && next == ']'))
                    {
                        sb.Append(ch == '{' ? '}' : ']');
                        while (i + 1 < json.Length && json[i + 1] != '}' && json[i + 1] != ']')
                        {
                            i++;
                        }
                        i++;
                        continue;
                    }
                    indent++;
                    sb.AppendLine();
                    AppendIndent(sb, indent);
                }
                else if (ch == '}' || ch == ']')
                {
                    indent = Math.Max(0, indent - 1);
                    sb.AppendLine();
                    AppendIndent(sb, indent);
                    sb.Append(ch);
                }
                else if (ch == ',')
                {
                    sb.Append(ch);
                    sb.AppendLine();
                    AppendIndent(sb, indent);
                }
                else if (ch == ':')
                {
                    sb.Append(": ");
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        private static int PeekNonWhitespace(string json, int start)
        {
            for (int i = start; i < json.Length; i++)
            {
                char c = json[i];
                if (c != ' ' && c != '\t' && c != '\r' && c != '\n')
                {
                    return c;
                }
            }
            return -1;
        }

        private static void AppendIndent(StringBuilder sb, int level)
        {
            for (int i = 0; i < level; i++)
            {
                sb.Append("  ");
            }
        }
    }
}

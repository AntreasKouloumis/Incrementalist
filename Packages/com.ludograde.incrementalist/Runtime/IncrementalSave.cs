using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace LudoGrade.Incrementalist
{
    /// <summary>How many of one tool, upgrade or automator the player owns.</summary>
    [Serializable]
    public sealed class OwnedCount
    {
        public string Id = string.Empty;
        public int Count;
    }

    /// <summary>Everything a chore game needs to resume: progress, currency, what is owned and when it was saved.</summary>
    [Serializable]
    public sealed class IncrementalSave
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public long SavedAtUnixSeconds;
        public double DoneUnits;
        public double Currency;
        public List<OwnedCount> Owned = new();

        public int CountOf(string id)
        {
            foreach (OwnedCount owned in Owned)
                if (owned.Id == id)
                    return owned.Count;

            return 0;
        }

        public void SetCount(string id, int count)
        {
            foreach (OwnedCount owned in Owned)
            {
                if (owned.Id != id)
                    continue;

                owned.Count = count;
                return;
            }

            Owned.Add(new OwnedCount { Id = id, Count = count });
        }

        /// <summary>
        /// Units earned while the game was closed. A clock that moved backwards earns nothing, so changing the device
        /// time cannot be used to skip ahead or to lose progress.
        /// </summary>
        public double OfflineUnits(long nowUnixSeconds, double unitsPerSecond, double maxSeconds = 8 * 3600, double efficiency = 0.5) =>
            OfflineProgress.Units(unitsPerSecond, Math.Max(0, nowUnixSeconds - SavedAtUnixSeconds), maxSeconds, efficiency);
    }

    /// <summary>Plain JSON for saves, readable and diffable, with no engine dependency so it is unit tested.</summary>
    public static class SaveCodec
    {
        public static string ToJson(IncrementalSave save)
        {
            StringBuilder json = new();
            json.Append("{\"version\":").Append(save.Version.ToString(CultureInfo.InvariantCulture));
            json.Append(",\"savedAt\":").Append(save.SavedAtUnixSeconds.ToString(CultureInfo.InvariantCulture));
            json.Append(",\"done\":").Append(Number(save.DoneUnits));
            json.Append(",\"currency\":").Append(Number(save.Currency));
            json.Append(",\"owned\":[");

            for (int i = 0; i < save.Owned.Count; i++)
            {
                if (i > 0)
                    json.Append(',');

                json.Append("{\"id\":").Append(Quote(save.Owned[i].Id));
                json.Append(",\"count\":").Append(save.Owned[i].Count.ToString(CultureInfo.InvariantCulture)).Append('}');
            }

            return json.Append("]}").ToString();
        }

        /// <summary>Reads a save. Returns false for broken or newer-version files, so the caller can keep a backup.</summary>
        public static bool TryFromJson(string json, out IncrementalSave save)
        {
            save = null;
            try
            {
                int index = 0;
                if (!(new JsonReader(json).ReadValue(ref index) is Dictionary<string, object> root))
                    return false;

                IncrementalSave loaded = new()
                {
                    Version = (int)Get(root, "version", 1.0),
                    SavedAtUnixSeconds = (long)Get(root, "savedAt", 0.0),
                    DoneUnits = Get(root, "done", 0.0),
                    Currency = Get(root, "currency", 0.0),
                };

                if (loaded.Version > IncrementalSave.CurrentVersion || double.IsNaN(loaded.DoneUnits) || double.IsNaN(loaded.Currency))
                    return false;

                if (root.TryGetValue("owned", out object ownedValue) && ownedValue is List<object> owned)
                {
                    foreach (object entry in owned)
                    {
                        if (entry is not Dictionary<string, object> item || !item.TryGetValue("id", out object id) || id is not string idText)
                            return false;

                        loaded.Owned.Add(new OwnedCount { Id = idText, Count = (int)Get(item, "count", 0.0) });
                    }
                }

                save = loaded;
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static double Get(Dictionary<string, object> map, string key, double fallback) =>
            map.TryGetValue(key, out object value) && value is double number ? number : fallback;

        private static string Number(double value) => value.ToString("R", CultureInfo.InvariantCulture);

        private static string Quote(string value)
        {
            StringBuilder quoted = new("\"");
            foreach (char c in value ?? string.Empty)
            {
                if (c == '"' || c == '\\')
                    quoted.Append('\\').Append(c);
                else if (c < ' ')
                    quoted.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                else
                    quoted.Append(c);
            }

            return quoted.Append('"').ToString();
        }

        /// <summary>A small reader for the subset of JSON the codec writes: objects, arrays, strings, numbers, true, false, null.</summary>
        private readonly struct JsonReader
        {
            private readonly string _text;

            public JsonReader(string text) => _text = text ?? string.Empty;

            public object ReadValue(ref int i)
            {
                SkipSpace(ref i);
                if (i >= _text.Length)
                    throw new FormatException("Unexpected end of JSON.");

                char c = _text[i];
                if (c == '{')
                    return ReadObject(ref i);
                if (c == '[')
                    return ReadArray(ref i);
                if (c == '"')
                    return ReadString(ref i);
                if (Match(ref i, "true"))
                    return true;
                if (Match(ref i, "false"))
                    return false;
                if (Match(ref i, "null"))
                    return null;

                return ReadNumber(ref i);
            }

            private Dictionary<string, object> ReadObject(ref int i)
            {
                Dictionary<string, object> map = new();
                i++;
                SkipSpace(ref i);
                if (Peek(i) == '}')
                {
                    i++;
                    return map;
                }

                while (true)
                {
                    SkipSpace(ref i);
                    string key = ReadString(ref i);
                    SkipSpace(ref i);
                    Expect(ref i, ':');
                    map[key] = ReadValue(ref i);
                    SkipSpace(ref i);
                    if (Peek(i) == ',')
                    {
                        i++;
                        continue;
                    }

                    Expect(ref i, '}');
                    return map;
                }
            }

            private List<object> ReadArray(ref int i)
            {
                List<object> list = new();
                i++;
                SkipSpace(ref i);
                if (Peek(i) == ']')
                {
                    i++;
                    return list;
                }

                while (true)
                {
                    list.Add(ReadValue(ref i));
                    SkipSpace(ref i);
                    if (Peek(i) == ',')
                    {
                        i++;
                        continue;
                    }

                    Expect(ref i, ']');
                    return list;
                }
            }

            private string ReadString(ref int i)
            {
                Expect(ref i, '"');
                StringBuilder text = new();
                while (i < _text.Length)
                {
                    char c = _text[i++];
                    if (c == '"')
                        return text.ToString();

                    if (c != '\\')
                    {
                        text.Append(c);
                        continue;
                    }

                    if (i >= _text.Length)
                        break;

                    char escape = _text[i++];
                    switch (escape)
                    {
                        case 'n': text.Append('\n'); break;
                        case 't': text.Append('\t'); break;
                        case 'r': text.Append('\r'); break;
                        case 'b': text.Append('\b'); break;
                        case 'f': text.Append('\f'); break;
                        case 'u':
                            if (i + 4 > _text.Length)
                                throw new FormatException("Bad unicode escape.");
                            text.Append((char)int.Parse(_text.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            i += 4;
                            break;
                        default: text.Append(escape); break;
                    }
                }

                throw new FormatException("Unterminated string.");
            }

            private double ReadNumber(ref int i)
            {
                int start = i;
                while (i < _text.Length && "+-0123456789.eE".IndexOf(_text[i]) >= 0)
                    i++;

                if (i == start)
                    throw new FormatException($"Unexpected character at {start}.");

                return double.Parse(_text.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture);
            }

            private bool Match(ref int i, string word)
            {
                if (string.CompareOrdinal(_text, i, word, 0, word.Length) != 0)
                    return false;

                i += word.Length;
                return true;
            }

            private char Peek(int i) => i < _text.Length ? _text[i] : '\0';

            private void Expect(ref int i, char c)
            {
                if (Peek(i) != c)
                    throw new FormatException($"Expected '{c}' at {i}.");

                i++;
            }

            private void SkipSpace(ref int i)
            {
                while (i < _text.Length && char.IsWhiteSpace(_text[i]))
                    i++;
            }
        }
    }

    /// <summary>
    /// Writes saves so a crash or power loss mid-write never leaves a broken file: the new save goes to a temporary file
    /// first, the previous good save is kept as .bak, and loading falls back to the backup.
    /// </summary>
    public static class SaveFile
    {
        public static void Write(string path, IncrementalSave save)
        {
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string temp = path + ".tmp";
            File.WriteAllText(temp, SaveCodec.ToJson(save));

            string backup = path + ".bak";
            if (File.Exists(path))
            {
                if (File.Exists(backup))
                    File.Delete(backup);
                File.Move(path, backup);
            }

            File.Move(temp, path);
        }

        public static bool TryRead(string path, out IncrementalSave save)
        {
            if (TryReadOne(path, out save))
                return true;

            return TryReadOne(path + ".bak", out save);
        }

        private static bool TryReadOne(string path, out IncrementalSave save)
        {
            save = null;
            return File.Exists(path) && SaveCodec.TryFromJson(File.ReadAllText(path), out save);
        }
    }
}

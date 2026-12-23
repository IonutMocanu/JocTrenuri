using System;
using System.Collections.Generic;
using System.Globalization;

namespace Tren.Core.Track
{
    public enum SegmentType
    {
        Straight,
        Curve
    }

    /// <summary>Un segment de linie: lungime, limită de viteză, tip și pantă.</summary>
    public sealed class TrackSegment
    {
        public double LengthMeters { get; }
        public double SpeedLimitKmh { get; }
        public SegmentType Type { get; }
        /// <summary>Pantă în procente; pozitiv = urcare în sensul de mers.</summary>
        public double GradePercent { get; }
        /// <summary>Distanța de la începutul liniei până la începutul segmentului.</summary>
        public double StartMeters { get; }
        public double EndMeters => StartMeters + LengthMeters;

        public TrackSegment(double lengthMeters, double speedLimitKmh, SegmentType type, double gradePercent, double startMeters)
        {
            LengthMeters = lengthMeters;
            SpeedLimitKmh = speedLimitKmh;
            Type = type;
            GradePercent = gradePercent;
            StartMeters = startMeters;
        }
    }

    /// <summary>Eroare clară pentru o linie descrisă greșit în JSON.</summary>
    public sealed class TrackFormatException : Exception
    {
        public TrackFormatException(string message) : base(message) { }
    }

    /// <summary>Linia de cale ferată: o listă ordonată de segmente.</summary>
    public sealed class TrackLayout
    {
        private readonly TrackSegment[] _segments;

        public string Name { get; }
        public IReadOnlyList<TrackSegment> Segments => _segments;
        public double TotalLengthMeters { get; }

        public TrackLayout(string name, IEnumerable<(double lengthMeters, double speedLimitKmh, SegmentType type, double gradePercent)> segments)
        {
            if (segments == null) throw new ArgumentNullException(nameof(segments));
            var list = new List<TrackSegment>();
            double start = 0;
            foreach (var s in segments)
            {
                if (!(s.lengthMeters > 0)) throw new ArgumentException($"Segmentul {list.Count}: lungimea trebuie să fie > 0.");
                if (!(s.speedLimitKmh > 0)) throw new ArgumentException($"Segmentul {list.Count}: limita de viteză trebuie să fie > 0.");
                list.Add(new TrackSegment(s.lengthMeters, s.speedLimitKmh, s.type, s.gradePercent, start));
                start += s.lengthMeters;
            }
            if (list.Count == 0) throw new ArgumentException("Linia trebuie să aibă cel puțin un segment.");
            Name = name ?? "";
            _segments = list.ToArray();
            TotalLengthMeters = start;
        }

        /// <summary>Indexul segmentului la distanța dată. Capătul final aparține ultimului segment.</summary>
        public int GetSegmentIndexAt(double distanceMeters)
        {
            if (double.IsNaN(distanceMeters) || distanceMeters < 0 || distanceMeters > TotalLengthMeters)
                throw new ArgumentOutOfRangeException(nameof(distanceMeters), distanceMeters,
                    $"Distanța trebuie să fie între 0 și {TotalLengthMeters} m.");

            int lo = 0, hi = _segments.Length - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (_segments[mid].StartMeters <= distanceMeters) lo = mid; else hi = mid - 1;
            }
            return lo;
        }

        public TrackSegment GetSegmentAt(double distanceMeters) => _segments[GetSegmentIndexAt(distanceMeters)];

        /// <summary>
        /// Format: { "name": "...", "segments": [ { "lengthMeters": 800, "speedLimitKmh": 100,
        /// "type": "straight" | "curve", "gradePercent": 0 }, ... ] }. "gradePercent" e opțional (implicit 0).
        /// </summary>
        public static TrackLayout FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new TrackFormatException("JSON-ul liniei este gol.");

            object root;
            try { root = MiniJson.Parse(json); }
            catch (FormatException e) { throw new TrackFormatException("JSON invalid: " + e.Message); }

            if (!(root is Dictionary<string, object> obj))
                throw new TrackFormatException("Rădăcina JSON trebuie să fie un obiect.");

            string name = obj.TryGetValue("name", out var n) && n is string ns ? ns : "";

            if (!obj.TryGetValue("segments", out var segsRaw) || !(segsRaw is List<object> segs))
                throw new TrackFormatException("Lipsește lista \"segments\".");
            if (segs.Count == 0)
                throw new TrackFormatException("Lista \"segments\" este goală.");

            var parsed = new List<(double, double, SegmentType, double)>();
            for (int i = 0; i < segs.Count; i++)
            {
                if (!(segs[i] is Dictionary<string, object> seg))
                    throw new TrackFormatException($"segments[{i}] trebuie să fie un obiect.");

                double length = RequireNumber(seg, "lengthMeters", i);
                double speed = RequireNumber(seg, "speedLimitKmh", i);
                double grade = seg.ContainsKey("gradePercent") ? RequireNumber(seg, "gradePercent", i) : 0;

                if (!seg.TryGetValue("type", out var t) || !(t is string ts))
                    throw new TrackFormatException($"segments[{i}]: lipsește \"type\" (\"straight\" sau \"curve\").");
                SegmentType type;
                switch (ts.ToLowerInvariant())
                {
                    case "straight": type = SegmentType.Straight; break;
                    case "curve": type = SegmentType.Curve; break;
                    default: throw new TrackFormatException($"segments[{i}]: tip necunoscut \"{ts}\" (folosește \"straight\" sau \"curve\").");
                }

                if (!(length > 0)) throw new TrackFormatException($"segments[{i}]: \"lengthMeters\" trebuie să fie > 0.");
                if (!(speed > 0)) throw new TrackFormatException($"segments[{i}]: \"speedLimitKmh\" trebuie să fie > 0.");

                parsed.Add((length, speed, type, grade));
            }

            return new TrackLayout(name, parsed);
        }

        private static double RequireNumber(Dictionary<string, object> seg, string key, int index)
        {
            if (!seg.TryGetValue(key, out var v))
                throw new TrackFormatException($"segments[{index}]: lipsește \"{key}\".");
            if (!(v is double d))
                throw new TrackFormatException($"segments[{index}]: \"{key}\" trebuie să fie număr.");
            return d;
        }
    }

    /// <summary>Parser JSON minimal (Core nu are dependențe externe). Numere → double.</summary>
    internal static class MiniJson
    {
        public static object Parse(string json)
        {
            int pos = 0;
            object value = ParseValue(json, ref pos);
            SkipWs(json, ref pos);
            if (pos != json.Length) throw Error("caracter neașteptat", json, pos);
            return value;
        }

        private static object ParseValue(string s, ref int p)
        {
            SkipWs(s, ref p);
            if (p >= s.Length) throw Error("sfârșit neașteptat", s, p);
            char c = s[p];
            if (c == '{') return ParseObject(s, ref p);
            if (c == '[') return ParseArray(s, ref p);
            if (c == '"') return ParseString(s, ref p);
            if (c == '-' || (c >= '0' && c <= '9')) return ParseNumber(s, ref p);
            if (Match(s, ref p, "true")) return true;
            if (Match(s, ref p, "false")) return false;
            if (Match(s, ref p, "null")) return null;
            throw Error($"valoare neașteptată '{c}'", s, p);
        }

        private static Dictionary<string, object> ParseObject(string s, ref int p)
        {
            var result = new Dictionary<string, object>();
            p++; // {
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == '}') { p++; return result; }
            while (true)
            {
                SkipWs(s, ref p);
                if (p >= s.Length || s[p] != '"') throw Error("se aștepta o cheie între ghilimele", s, p);
                string key = ParseString(s, ref p);
                SkipWs(s, ref p);
                if (p >= s.Length || s[p] != ':') throw Error("se aștepta ':'", s, p);
                p++;
                result[key] = ParseValue(s, ref p);
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == ',') { p++; continue; }
                if (p < s.Length && s[p] == '}') { p++; return result; }
                throw Error("se aștepta ',' sau '}'", s, p);
            }
        }

        private static List<object> ParseArray(string s, ref int p)
        {
            var result = new List<object>();
            p++; // [
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == ']') { p++; return result; }
            while (true)
            {
                result.Add(ParseValue(s, ref p));
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == ',') { p++; continue; }
                if (p < s.Length && s[p] == ']') { p++; return result; }
                throw Error("se aștepta ',' sau ']'", s, p);
            }
        }

        private static string ParseString(string s, ref int p)
        {
            var sb = new System.Text.StringBuilder();
            p++; // "
            while (p < s.Length)
            {
                char c = s[p++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (p >= s.Length) break;
                char e = s[p++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (p + 4 > s.Length || !int.TryParse(s.Substring(p, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int code))
                            throw Error("secvență \\u invalidă", s, p);
                        sb.Append((char)code);
                        p += 4;
                        break;
                    default: throw Error($"escape invalid '\\{e}'", s, p - 1);
                }
            }
            throw Error("șir neterminat", s, p);
        }

        private static double ParseNumber(string s, ref int p)
        {
            int start = p;
            while (p < s.Length && "+-0123456789.eE".IndexOf(s[p]) >= 0) p++;
            string token = s.Substring(start, p - start);
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
                throw Error($"număr invalid '{token}'", s, start);
            return d;
        }

        private static bool Match(string s, ref int p, string word)
        {
            if (string.CompareOrdinal(s, p, word, 0, word.Length) != 0) return false;
            p += word.Length;
            return true;
        }

        private static void SkipWs(string s, ref int p)
        {
            while (p < s.Length && char.IsWhiteSpace(s[p])) p++;
        }

        private static FormatException Error(string what, string s, int p) =>
            new FormatException($"{what} la poziția {p}.");
    }
}

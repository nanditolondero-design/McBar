// McBar — Creado por Andrés Londero
// 1.9.84: letras sincronizadas desde LRCLIB (https://lrclib.net, gratis, sin clave).
// Pide la canción por título, artista y duración; si no la encuentra, busca por título y artista y toma la
// primera con letra sincronizada. Parsea el formato LRC ("[mm:ss.xx] texto") a líneas con su tiempo.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace McBar.Core
{
    public sealed record LyricLine(TimeSpan At, string Text);

    public static class Lyrics
    {
        private static readonly HttpClient Http = CreateClient();
        private static readonly Regex Stamp = new Regex(@"\[(\d{1,3}):(\d{2})(?:[.:](\d{1,3}))?\]", RegexOptions.Compiled);

        private static HttpClient CreateClient()
        {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
            c.DefaultRequestHeaders.UserAgent.ParseAdd("McBar/1.9.84");
            return c;
        }

        /// <summary>Devuelve las líneas sincronizadas, o una lista vacía si no hay letra con tiempos.</summary>
        public static async Task<List<LyricLine>> GetAsync(string title, string artist, TimeSpan duration)
        {
            if (string.IsNullOrWhiteSpace(title)) return new List<LyricLine>();
            try
            {
                string? lrc = await FetchExactAsync(title, artist, duration) ?? await FetchSearchAsync(title, artist);
                return Parse(lrc);
            }
            catch (Exception ex)
            {
                Log.Write("Letras: " + ex.Message);
                return new List<LyricLine>();
            }
        }

        private static async Task<string?> FetchExactAsync(string title, string artist, TimeSpan duration)
        {
            var url = "https://lrclib.net/api/get?track_name=" + Uri.EscapeDataString(title) +
                      "&artist_name=" + Uri.EscapeDataString(artist ?? "") +
                      (duration > TimeSpan.Zero ? "&duration=" + ((int)Math.Round(duration.TotalSeconds)).ToString(CultureInfo.InvariantCulture) : "");
            using var res = await Http.GetAsync(url);
            if (!res.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
            return doc.RootElement.TryGetProperty("syncedLyrics", out var el) && el.ValueKind == JsonValueKind.String ? el.GetString() : null;
        }

        private static async Task<string?> FetchSearchAsync(string title, string artist)
        {
            var url = "https://lrclib.net/api/search?track_name=" + Uri.EscapeDataString(title) +
                      "&artist_name=" + Uri.EscapeDataString(artist ?? "");
            using var res = await Http.GetAsync(url);
            if (!res.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return null;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.TryGetProperty("syncedLyrics", out var el) && el.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(el.GetString()))
                    return el.GetString();
            }
            return null;
        }

        /// <summary>Parsea LRC: una línea puede tener varios tiempos. Devuelve las líneas ordenadas por tiempo.</summary>
        public static List<LyricLine> Parse(string? lrc)
        {
            var result = new List<LyricLine>();
            if (string.IsNullOrWhiteSpace(lrc)) return result;
            foreach (var raw in lrc.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                var matches = Stamp.Matches(line);
                if (matches.Count == 0) continue;
                string text = Stamp.Replace(line, "").Trim();
                foreach (Match m in matches)
                {
                    int min = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                    int sec = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
                    int ms = 0;
                    if (m.Groups[3].Success)
                    {
                        string frac = m.Groups[3].Value.PadRight(3, '0').Substring(0, 3);
                        ms = int.Parse(frac, CultureInfo.InvariantCulture);
                    }
                    result.Add(new LyricLine(TimeSpan.FromMilliseconds(min * 60000 + sec * 1000 + ms), text));
                }
            }
            return result.OrderBy(l => l.At).ToList();
        }

        /// <summary>Índice de la última línea que ya empezó en esa posición, o -1 si todavía no empezó ninguna.</summary>
        public static int IndexAt(IReadOnlyList<LyricLine> lines, TimeSpan position)
        {
            int idx = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].At <= position) idx = i; else break;
            }
            return idx;
        }
    }
}

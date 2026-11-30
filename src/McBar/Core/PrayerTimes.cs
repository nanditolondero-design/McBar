// McBar — Creado por Andrés Londero
// 1.9.85: horarios de oración desde la API de Aladhan (https://aladhan.com, gratis, sin clave).
// Usa la misma ciudad y coordenadas que el clima (Preferencias → Ciudad). Solo trae datos; la pantalla va en una etapa aparte.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace McBar.Core
{
    public sealed record PrayerTime(string Name, TimeSpan At);

    public static class PrayerTimes
    {
        // Método 3: Muslim World League. Es una elección de McBar; se puede cambiar sin tocar el resto.
        public const int Method = 3;

        private static readonly HttpClient Http = CreateClient();
        private static readonly string[] Order = { "Fajr", "Sunrise", "Dhuhr", "Asr", "Maghrib", "Isha" };
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private static HttpClient CreateClient()
        {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
            c.DefaultRequestHeaders.UserAgent.ParseAdd("McBar/1.9.85");
            return c;
        }

        /// <summary>Horarios del día para las coordenadas dadas, o lista vacía si no se pudo consultar.</summary>
        public static async Task<List<PrayerTime>> GetAsync(double latitude, double longitude, DateTime date)
        {
            try
            {
                var url = "https://api.aladhan.com/v1/timings/" + date.ToString("dd-MM-yyyy", Inv) +
                          "?latitude=" + latitude.ToString(Inv) + "&longitude=" + longitude.ToString(Inv) +
                          "&method=" + Method.ToString(Inv);
                using var res = await Http.GetAsync(url);
                if (!res.IsSuccessStatusCode) return new List<PrayerTime>();
                return Parse(await res.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                Log.Write("Horarios de oración: " + ex.Message);
                return new List<PrayerTime>();
            }
        }

        /// <summary>Lee data.timings de la respuesta. Aladhan agrega la zona entre paréntesis ("05:12 (-03)"); se descarta.</summary>
        public static List<PrayerTime> Parse(string json)
        {
            var result = new List<PrayerTime>();
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object) return result;
            if (!data.TryGetProperty("timings", out var timings) || timings.ValueKind != JsonValueKind.Object) return result;
            foreach (var name in Order)
            {
                if (!timings.TryGetProperty(name, out var el) || el.ValueKind != JsonValueKind.String) continue;
                var raw = el.GetString() ?? "";
                int space = raw.IndexOf(' ');
                if (space > 0) raw = raw.Substring(0, space);
                if (TimeSpan.TryParseExact(raw, @"hh\:mm", Inv, out var at)) result.Add(new PrayerTime(name, at));
            }
            return result;
        }

        /// <summary>Próximo horario que todavía no pasó a esa hora del día, o null si ya pasaron todos.</summary>
        public static PrayerTime? Next(IReadOnlyList<PrayerTime> times, TimeSpan now)
            => times.FirstOrDefault(t => t.At > now);
    }
}

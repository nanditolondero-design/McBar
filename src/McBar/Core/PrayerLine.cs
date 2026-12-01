// McBar — Creado por Andrés Londero
// 1.9.94: texto corto del próximo horario de oración, para la píldora de la isla. Guarda los horarios del día
// y los vuelve a pedir a Aladhan al cambiar de día. Si la consulta falla, espera 5 minutos antes de reintentar.
using System;
using System.Collections.Generic;

namespace McBar.Core
{
    public static class PrayerLine
    {
        private static DateTime _day = DateTime.MinValue;
        private static List<PrayerTime> _times = new List<PrayerTime>();
        private static bool _loading;
        private static DateTime _retryAfter = DateTime.MinValue;

        /// <summary>Se dispara cuando llegan horarios nuevos (en el hilo de la interfaz).</summary>
        public static event Action? Loaded;

        /// <summary>Texto para la píldora, p. ej. "Dhuhr 13:30". Usa la ciudad y coordenadas del clima.</summary>
        public static string Text(DateTime now)
        {
            var s = SettingsStore.Current;
            if (s.WeatherLat == null || s.WeatherLon == null) return "Sin ubicación";
            if (_day.Date != now.Date && !_loading && now >= _retryAfter)
                Load(s.WeatherLat.Value, s.WeatherLon.Value, now.Date);
            if (_day.Date != now.Date) return "Sin datos";
            var next = PrayerTimes.Next(_times, now.TimeOfDay);
            return next == null ? "Fin del día" : next.Name + " " + next.At.ToString(@"hh\:mm");
        }

        private static async void Load(double lat, double lon, DateTime day)
        {
            _loading = true;
            var list = await PrayerTimes.GetAsync(lat, lon, day);
            _loading = false;
            if (list.Count == 0)
            {
                _retryAfter = DateTime.Now.AddMinutes(5);
                return;
            }
            _times = list;
            _day = day;
            Loaded?.Invoke();
        }
    }
}

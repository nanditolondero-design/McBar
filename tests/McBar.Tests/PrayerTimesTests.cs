// McBar — Creado por Andrés Londero
// Pruebas de horarios de oración (1.9.85): lectura de la respuesta de Aladhan y próximo horario.
using System;
using System.Linq;
using McBar.Core;
using Xunit;

namespace McBar.Tests
{
    public class PrayerTimesTests
    {
        private const string Sample = @"{""code"":200,""data"":{""timings"":{
            ""Fajr"":""05:12 (-03)"",""Sunrise"":""06:40 (-03)"",""Dhuhr"":""13:30 (-03)"",
            ""Asr"":""17:02 (-03)"",""Maghrib"":""20:18 (-03)"",""Isha"":""21:45 (-03)""}}}";

        [Fact]
        public void Parse_LeeLosHorariosSinLaZona()
        {
            var t = PrayerTimes.Parse(Sample);
            Assert.Equal(6, t.Count);
            Assert.Equal("Fajr", t[0].Name);
            Assert.Equal(new TimeSpan(5, 12, 0), t[0].At);
            Assert.Equal(new TimeSpan(21, 45, 0), t[5].At);
        }

        [Fact]
        public void Parse_RespuestaSinTimings_DevuelveVacio()
        {
            Assert.Empty(PrayerTimes.Parse(@"{""code"":400,""data"":null}"));
        }

        [Fact]
        public void Next_DevuelveElProximoHorarioOrdenado()
        {
            var t = PrayerTimes.Parse(Sample);
            Assert.Equal("Dhuhr", PrayerTimes.Next(t, new TimeSpan(9, 0, 0))!.Name);
            Assert.Equal("Isha", PrayerTimes.Next(t, new TimeSpan(21, 0, 0))!.Name);
            Assert.Null(PrayerTimes.Next(t, new TimeSpan(23, 0, 0)));
        }
    }
}

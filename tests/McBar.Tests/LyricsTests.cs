// McBar — Creado por Andrés Londero
// Pruebas de letras sincronizadas (1.9.84): parser LRC y línea activa según la posición.
using System;
using System.Linq;
using McBar.Core;
using Xunit;

namespace McBar.Tests
{
    public class LyricsTests
    {
        [Fact]
        public void Parse_LeeTiemposYTextoEnOrden()
        {
            var lines = Lyrics.Parse("[00:12.50] segunda\n[00:01.00] primera\n");
            Assert.Equal(2, lines.Count);
            Assert.Equal("primera", lines[0].Text);
            Assert.Equal(TimeSpan.FromSeconds(1), lines[0].At);
            Assert.Equal(TimeSpan.FromMilliseconds(12500), lines[1].At);
        }

        [Fact]
        public void Parse_UnaLineaConVariosTiempos_LaRepiteEnCadaTiempo()
        {
            var lines = Lyrics.Parse("[00:05.00][01:10.00] estribillo");
            Assert.Equal(2, lines.Count);
            Assert.All(lines, l => Assert.Equal("estribillo", l.Text));
            Assert.Equal(TimeSpan.FromSeconds(70), lines[1].At);
        }

        [Fact]
        public void Parse_IgnoraLineasSinTiempoYVacioDevuelveLista()
        {
            Assert.Empty(Lyrics.Parse(null));
            Assert.Empty(Lyrics.Parse("   "));
            Assert.Single(Lyrics.Parse("[ar:Artista]\n[00:03.00] solo esta"));
        }

        [Fact]
        public void IndexAt_DevuelveLaUltimaLineaYaIniciada()
        {
            var lines = Lyrics.Parse("[00:02.00] a\n[00:05.00] b\n[00:09.00] c");
            Assert.Equal(-1, Lyrics.IndexAt(lines, TimeSpan.FromSeconds(1)));
            Assert.Equal(0, Lyrics.IndexAt(lines, TimeSpan.FromSeconds(2)));
            Assert.Equal(1, Lyrics.IndexAt(lines, TimeSpan.FromSeconds(6)));
            Assert.Equal(2, Lyrics.IndexAt(lines, TimeSpan.FromSeconds(60)));
        }

        [Fact]
        public void Parse_FraccionDeTresCifras()
        {
            var lines = Lyrics.Parse("[00:01.250] x");
            Assert.Equal(TimeSpan.FromMilliseconds(1250), lines.Single().At);
        }
    }
}

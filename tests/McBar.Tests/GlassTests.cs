// McBar — Creado por Andrés Londero
// Pruebas del vidrio reactivo (1.9.87): luminosidad y decisión con histéresis.
using System;
using McBar.Core;
using Xunit;

namespace McBar.Tests
{
    public class GlassTests
    {
        private static byte[] Solid(byte b, byte g, byte r, int pixels)
        {
            var a = new byte[pixels * 4];
            for (int i = 0; i < pixels; i++) { a[i * 4] = b; a[i * 4 + 1] = g; a[i * 4 + 2] = r; a[i * 4 + 3] = 255; }
            return a;
        }

        [Fact]
        public void Luminance_NegroEsCeroYBlancoEsUno()
        {
            Assert.Equal(0, GlassAdaptation.Luminance(Solid(0, 0, 0, 64), 8, 8), 3);
            Assert.Equal(1, GlassAdaptation.Luminance(Solid(255, 255, 255, 64), 8, 8), 2);
        }

        [Fact]
        public void Luminance_VerdeBrillaMasQueAzul()
        {
            double azul = GlassAdaptation.Luminance(Solid(255, 0, 0, 64), 8, 8);
            double verde = GlassAdaptation.Luminance(Solid(0, 255, 0, 64), 8, 8);
            Assert.True(verde > azul);
        }

        [Fact]
        public void Luminance_DatosInvalidosDaCero()
        {
            Assert.Equal(0, GlassAdaptation.Luminance(null!, 8, 8));
            Assert.Equal(0, GlassAdaptation.Luminance(Solid(0, 0, 0, 4), 0, 0));
        }

        [Fact]
        public void Decide_HisteresisNoParpadea()
        {
            // Dentro de la banda intermedia se conserva el estado anterior.
            double medio = (GlassAdaptation.DarkBelow + GlassAdaptation.LightAbove) / 2;
            Assert.True(GlassAdaptation.Decide(true, medio));
            Assert.False(GlassAdaptation.Decide(false, medio));
        }

        [Fact]
        public void Decide_CambiaFueraDeLaBanda()
        {
            Assert.False(GlassAdaptation.Decide(true, 0.9));
            Assert.True(GlassAdaptation.Decide(false, 0.1));
        }
    }
}

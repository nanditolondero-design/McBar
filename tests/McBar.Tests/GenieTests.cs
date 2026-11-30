// McBar — Creado por Andrés Londero
// Pruebas del efecto genio (1.9.85): matemática pura de progreso, interpolación, opacidad y destino.
using System;
using McBar.Core;
using Xunit;

namespace McBar.Tests
{
    public class GenieTests
    {
        [Fact]
        public void Progress_VaDeCeroAUnoYSeSatura()
        {
            Assert.Equal(0, GenieMath.Progress(0));
            Assert.Equal(1, GenieMath.Progress(GenieMath.DurationMs / 2.0) * 2, 6);
            Assert.Equal(1, GenieMath.Progress(10_000));
            Assert.Equal(0, GenieMath.Progress(-5));
        }

        [Fact]
        public void EaseOut_LlegaAlFinalYVaRapidoAlPrincipio()
        {
            Assert.Equal(0, GenieMath.EaseOut(0), 6);
            Assert.Equal(1, GenieMath.EaseOut(1), 6);
            Assert.True(GenieMath.EaseOut(0.5) > 0.5);
        }

        [Fact]
        public void Lerp_EnCeroEsOrigenEnUnoEsDestino()
        {
            var from = new PixelRect(100, 100, 800, 600);
            var to = new PixelRect(900, 1000, 96, 48);
            Assert.Equal(from, GenieMath.Lerp(from, to, 0));
            Assert.Equal(to, GenieMath.Lerp(from, to, 1));
        }

        [Fact]
        public void Lerp_NuncaDaTamanioCeroONegativo()
        {
            var r = GenieMath.Lerp(new PixelRect(0, 0, 10, 10), new PixelRect(0, 0, 0, 0), 1);
            Assert.True(r.W >= 1 && r.H >= 1);
        }

        [Fact]
        public void Opacity_SeMantieneYDesapareceAlFinal()
        {
            Assert.Equal(255, GenieMath.Opacity(0));
            Assert.Equal(255, GenieMath.Opacity(0.5));
            Assert.Equal(0, GenieMath.Opacity(1));
            Assert.InRange(GenieMath.Opacity(0.8), 1, 254);
        }

        [Fact]
        public void TargetFor_CentroInferiorDelMonitor()
        {
            var t = GenieMath.TargetFor(0, 0, 1920, 1040);
            Assert.Equal(960 - GenieMath.TargetW / 2, t.X);
            Assert.Equal(1040 - GenieMath.TargetH - 40, t.Y);
            Assert.Equal(GenieMath.TargetW, t.W);
        }
    }
}

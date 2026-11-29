// McBar — Creado por Andrés Londero
// 1.9.60: ventanas maximizadas tapadas por la barra de arriba.
using McBar.Core;
using McBar.Native;
using Xunit;

namespace McBar.Tests
{
    public class Stage45Tests
    {
        [Fact]
        public void FitCovered_BajaLaQueQuedoDebajoDeLaBarra()
        {
            // monitor 1080 de alto, barra de 28 px, overhang 8: una maximizada con top = -8 queda tapada
            var win = new PxRect(-8, -8, 1928, 1040);
            var fit = MaximizedFit.FitCovered(win, 28, 1040, 8);
            Assert.NotNull(fit);
            Assert.Equal(20, fit!.Value.Top);
            Assert.Equal(1040, fit.Value.Bottom);
        }

        [Fact]
        public void FitCovered_NoTocaLaQueYaEstaBien()
        {
            var win = new PxRect(-8, 20, 1928, 1048);
            Assert.Null(MaximizedFit.FitCovered(win, 28, 1040, 8));
        }
    }
}

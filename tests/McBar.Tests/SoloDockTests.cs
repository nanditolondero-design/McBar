// McBar — Creado por Andrés Londero
// 1.9.103: pruebas del modo "Solo Dock" (sin barra ni isla arriba; el estado va dentro del Dock).
// Lo visual (que el estado quede bien alineado y que los clics respondan) se prueba a mano: ver docs/PRUEBAS.md, 1.9.103.
using McBar.Core;
using Xunit;

namespace McBar.Tests
{
    public class SoloDockTests
    {
        [Fact]
        public void SoloDock_EsDockOnlyYNoEsIsla()
        {
            var s = new AppSettings { TopBarMode = "dock" };
            Assert.True(s.IsDockOnly);
            Assert.False(s.IsIslandLike);
            Assert.False(s.IsDroplet);
        }

        [Fact]
        public void PorDefecto_NoEsSoloDock()
        {
            Assert.False(new AppSettings().IsDockOnly);
        }

        [Fact]
        public void Isla_NoEsSoloDock()
        {
            var s = new AppSettings { TopBarMode = "island" };
            Assert.False(s.IsDockOnly);
            Assert.True(s.IsIslandLike);
        }
    }
}

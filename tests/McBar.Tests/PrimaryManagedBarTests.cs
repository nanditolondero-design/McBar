// McBar — Creado por Andrés Londero
// Pruebas de la barra AppBar de ManagedShell (1.9.95, etapa 12). Lo que requiere Windows real (la reserva del
// borde superior) se prueba a mano: ver docs/PRUEBAS.md, sección 1.9.95.
using McBar.Core;
using McBar.MenuBar;
using Xunit;

namespace McBar.Tests
{
    public class PrimaryManagedBarTests
    {
        [Fact]
        public void Ajuste_PrimaryManagedBar_EstaEncendidoEnLaPruebaDe1_9_96()
        {
            // 1.9.96: encendido para la prueba. Volver a false antes de publicar (ver CHANGELOG).
            Assert.True(new AppSettings().PrimaryManagedBar);
        }

        [Fact]
        public void Owns_SinBarraActiva_NingunMonitorEsDelAppBar()
        {
            PrimaryManagedBar.Stop();
            Assert.False(PrimaryManagedBar.Owns(@"\\.\DISPLAY1"));
        }
    }
}

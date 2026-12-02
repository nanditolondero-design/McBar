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
        public void Ajuste_PrimaryManagedBar_EstaApagadoDesde1_9_102()
        {
            // 1.9.102: la barra del principal vuelve a la reserva manual; la opción de ManagedShell queda apagada.
            Assert.False(new AppSettings().PrimaryManagedBar);
        }

        [Fact]
        public void Migracion_1_9_102_ApagaPrimaryManagedBarQueQuedoEncendidoEnLaPrueba()
        {
            // Un settings.json de 1.9.96 a 1.9.101 tiene LookVersion 3 y PrimaryManagedBar = true (de la prueba).
            var s = new AppSettings { LookVersion = 3, PrimaryManagedBar = true };
            var migrado = SettingsStore.Migrate(s, save: false);
            Assert.False(migrado.PrimaryManagedBar);
            Assert.Equal(SettingsStore.CurrentLook, migrado.LookVersion);
        }

        [Fact]
        public void Owns_SinBarraActiva_NingunMonitorEsDelAppBar()
        {
            PrimaryManagedBar.Stop();
            Assert.False(PrimaryManagedBar.Owns(@"\\.\DISPLAY1"));
        }
    }
}

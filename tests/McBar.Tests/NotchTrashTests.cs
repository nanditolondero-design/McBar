// McBar — Creado por Andrés Londero
// Pruebas de 1.9.90: rotación de páginas del notch y detección de ventana arrastrada a la papelera.
using McBar.Core;
using McBar.Native;
using Xunit;

namespace McBar.Tests
{
    public class NotchTrashTests
    {
        [Fact]
        public void Notch_RotaEnElOrdenAhoraMusicaOracion()
        {
            Assert.Equal(NotchPage.Music, NotchPages.Next(NotchPage.Now));
            Assert.Equal(NotchPage.Prayer, NotchPages.Next(NotchPage.Music));
            Assert.Equal(NotchPage.Now, NotchPages.Next(NotchPage.Prayer));
        }

        [Fact]
        public void Papelera_UnClicSinMoverNoCuenta()
        {
            var a = new Win32.RECT { left = 100, top = 100, right = 500, bottom = 400 };
            Assert.False(WindowTrashWatcher.MovedEnough(a, a, 24));
        }

        [Fact]
        public void Papelera_MovimientoSuficienteCuenta()
        {
            var a = new Win32.RECT { left = 100, top = 100, right = 500, bottom = 400 };
            var b = new Win32.RECT { left = 300, top = 120, right = 700, bottom = 420 };
            Assert.True(WindowTrashWatcher.MovedEnough(a, b, 24));
        }

        [Fact]
        public void Papelera_PuntoDentroYFueraDelMargen()
        {
            var trash = new PixelRect(1000, 1000, 80, 80);
            Assert.True(WindowTrashWatcher.Hit(trash, 1040, 1040, 8));
            Assert.True(WindowTrashWatcher.Hit(trash, 995, 1040, 8));
            Assert.False(WindowTrashWatcher.Hit(trash, 900, 1040, 8));
        }
    }
}

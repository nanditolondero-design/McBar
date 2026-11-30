// McBar — Creado por Andrés Londero
// 1.9.87: sensor del vidrio reactivo (etapa 10). Cada cierto tiempo captura una zona de la pantalla
// (la que le indica quien lo usa, normalmente la franja justo debajo de la barra) y avisa cuando el fondo
// cambia de oscuro a claro o al revés. Todavía no está conectado a la apariencia: ver docs/ETAPAS.md.
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using McBar.Core;

namespace McBar.Native
{
    internal sealed class GlassSampler : IDisposable
    {
        private readonly Func<Win32.RECT?> _region;
        private readonly DispatcherTimer _timer;

        /// <summary>Estado actual: true si el fondo medido es oscuro. Empieza en oscuro (como el tema Vidrio).</summary>
        public bool DarkBackground { get; private set; } = true;

        /// <summary>Se dispara solo cuando cambia el estado (no en cada medición).</summary>
        public event Action<bool>? Changed;

        public GlassSampler(Func<Win32.RECT?> region, int intervalMs = 1500)
        {
            _region = region;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(intervalMs) };
            _timer.Tick += (_, _) => Sample();
        }

        public void Start() { Sample(); _timer.Start(); }

        public void Stop() => _timer.Stop();

        /// <summary>Mide una vez y actualiza el estado. Público para poder probarlo sin esperar el temporizador.</summary>
        public void Sample()
        {
            var r = _region();
            if (r == null) return;
            var rect = r.Value;
            int w = rect.right - rect.left, h = rect.bottom - rect.top;
            if (w <= 0 || h <= 0) return;
            var img = ScreenCapture.Region(rect.left, rect.top, w, h);
            if (img == null) return;
            double lum = Luminance(img);
            bool dark = GlassAdaptation.Decide(DarkBackground, lum);
            if (dark == DarkBackground) return;
            DarkBackground = dark;
            Changed?.Invoke(dark);
        }

        /// <summary>Luminosidad 0..1 de una imagen (la convierte a BGRA para leer los píxeles).</summary>
        public static double Luminance(BitmapSource img)
        {
            var conv = new FormatConvertedBitmap(img, PixelFormats.Bgra32, null, 0);
            int w = conv.PixelWidth, h = conv.PixelHeight;
            var px = new byte[w * h * 4];
            conv.CopyPixels(px, w * 4, 0);
            return GlassAdaptation.Luminance(px, w, h);
        }

        public void Dispose()
        {
            _timer.Stop();
            Changed = null;
        }
    }
}

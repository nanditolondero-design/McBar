// McBar — Creado por Andrés Londero
// 1.9.74: "modo gota" (primera versión). Una gota líquida descansa pegada a un borde de la pantalla (arriba o
// abajo). Cuando acercás el mouse al borde, la gota se estira/corre hacia el cursor (como un imán de agua) y
// crece; al tocarla, avisa (onTap) para que se abra la isla (arriba) o el Dock (abajo). Es una ventana sin bordes,
// transparente y topmost; por defecto deja pasar los clics (click-through) y solo se vuelve "tocable" cuando el
// cursor está sobre la gota.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using McBar.Core;

namespace McBar.Native
{
    internal sealed class DropletWindow : Window
    {
        private readonly MonitorInfo _mon;
        private readonly bool _top;
        private readonly Action _onTap;
        private readonly Ellipse _blob = new Ellipse();
        private readonly Canvas _canvas = new Canvas();
        private IntPtr _hwnd;
        private bool _clickThrough = true;

        private double _blobXpx;   // centro de la gota (píxeles de pantalla)
        private double _grow;      // 0 = en reposo, 1 = estirada hacia el cursor
        private const double RestDip = 9, MaxDip = 26, ReachPx = 170;

        public DropletWindow(MonitorInfo m, bool top, Action onTap)
        {
            _mon = m; _top = top; _onTap = onTap;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            Topmost = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0; Width = 1; Height = 1; // lo reubica PlaceStrip en píxeles al iniciar
            _blobXpx = m.Bounds.Left + m.Bounds.Width / 2.0;

            var accent = Application.Current.TryFindResource("Mc.Accent") is SolidColorBrush ab ? ab.Color : Color.FromRgb(0x0A, 0x84, 0xFF);
            var fill = new RadialGradientBrush
            {
                GradientOrigin = new Point(0.35, 0.3), Center = new Point(0.5, 0.45), RadiusX = 0.7, RadiusY = 0.7,
                GradientStops =
                {
                    new GradientStop(Lighten(accent, 0.35), 0),
                    new GradientStop(accent, 0.65),
                    new GradientStop(Darken(accent, 0.2), 1),
                }
            };
            _blob.Fill = fill;
            _blob.Effect = new DropShadowEffect { BlurRadius = 10, ShadowDepth = 0, Opacity = 0.45, Color = accent };
            _blob.Cursor = System.Windows.Input.Cursors.Hand;
            _blob.MouseLeftButtonDown += (_, _) => { try { _onTap(); } catch { } };
            _canvas.Children.Add(_blob);
            Content = _canvas;

            SourceInitialized += OnInit;
        }

        private void OnInit(object? s, EventArgs e)
        {
            _hwnd = new WindowInteropHelper(this).Handle;
            WindowOps.MakeToolNoActivate(this);
            SetClickThrough(true);
            PlaceStrip();
            CompositionTarget.Rendering += OnFrame;
        }

        private void PlaceStrip()
        {
            int h = (int)Math.Round(96 * _mon.Scale);
            int y = _top ? _mon.Bounds.Top : _mon.Bounds.Bottom - h;
            Win32.SetWindowPos(_hwnd, Win32.HWND_TOPMOST, _mon.Bounds.Left, y, _mon.Bounds.Width, h,
                Win32.SWP_NOACTIVATE);
        }

        private DateTime _last = DateTime.Now;
        private void OnFrame(object? s, EventArgs e)
        {
            double dt = Math.Min(0.05, (DateTime.Now - _last).TotalSeconds); _last = DateTime.Now;
            if (!Win32.GetCursorPos(out var p)) return;
            var b = _mon.Bounds;
            double distEdge = _top ? (p.y - b.Top) : (b.Bottom - p.y);
            bool inX = p.x >= b.Left && p.x < b.Right;
            bool near = inX && distEdge >= -4 && distEdge <= ReachPx;

            double targetX = near ? p.x : b.Left + b.Width / 2.0;
            _blobXpx += (targetX - _blobXpx) * Math.Min(1, dt * 12);          // seguir el cursor con retardo (imán)
            _grow += ((near ? 1.0 : 0.0) - _grow) * Math.Min(1, dt * 10);     // crecer/encoger suave

            double scale = _mon.Scale;
            double d = RestDip + (MaxDip - RestDip) * _grow;                  // diámetro en DIP
            double reach = 10 * _grow;                                        // se despega del borde hacia el cursor
            double leftDip = (_blobXpx - b.Left) / scale - d / 2;
            double topDip = _top ? reach : (96 - d - reach);
            _blob.Width = d; _blob.Height = d;
            Canvas.SetLeft(_blob, leftDip);
            Canvas.SetTop(_blob, topDip);

            // ¿el cursor está sobre la gota? → volverla tocable (si no, deja pasar los clics)
            double cxPx = _blobXpx, cyPx = _top ? (b.Top + (topDip + d / 2) * scale) : (b.Bottom - 96 * scale + (topDip + d / 2) * scale);
            double rPx = d * scale / 2 + 6;
            bool over = (p.x - cxPx) * (p.x - cxPx) + (p.y - cyPx) * (p.y - cyPx) <= rPx * rPx;
            SetClickThrough(!over);
        }

        private void SetClickThrough(bool on)
        {
            if (_clickThrough == on || _hwnd == IntPtr.Zero) return;
            _clickThrough = on;
            long ex = Win32.GetExStyle(_hwnd);
            ex = on ? (ex | Win32.WS_EX_TRANSPARENT) : (ex & ~Win32.WS_EX_TRANSPARENT);
            Win32.SetExStyle(_hwnd, ex);
        }

        public void Teardown()
        {
            CompositionTarget.Rendering -= OnFrame;
            try { Close(); } catch { }
        }

        private static Color Lighten(Color c, double f) =>
            Color.FromRgb((byte)(c.R + (255 - c.R) * f), (byte)(c.G + (255 - c.G) * f), (byte)(c.B + (255 - c.B) * f));
        private static Color Darken(Color c, double f) =>
            Color.FromRgb((byte)(c.R * (1 - f)), (byte)(c.G * (1 - f)), (byte)(c.B * (1 - f)));
    }
}

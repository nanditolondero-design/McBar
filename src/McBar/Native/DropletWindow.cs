// McBar — Creado por Andrés Londero
// 1.9.77: "estilo Gota". La isla (arriba) y el Dock (abajo) están escondidos. Al acercar el mouse a un borde se FORMA una gota
// de agua colgando de ese borde (arriba) o subiendo de él (abajo), que sigue al cursor. Al tocarla, la gota se ESTIRA y se
// convierte en la isla / el Dock, siempre pegada al borde (con empalmes cóncavos, como un menisco). Al alejar el mouse, el
// panel se esconde y la gota vuelve a absorberse en el borde.
// Es una ventana sin bordes, transparente y topmost sobre una franja del borde; deja pasar los clics salvo cuando el cursor
// está sobre la gota. Todo se dibuja con UNA geometría vectorial que se recalcula por cuadro (sin efectos de GPU).
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using McBar.Core;

namespace McBar.Native
{
    internal sealed class DropletWindow : Window
    {
        private readonly MonitorInfo _mon;
        private readonly bool _top;
        private readonly Window _panel;
        private readonly Func<PxRect?> _panelRect;
        private readonly Action _openPanel, _closePanel;

        private readonly Canvas _canvas = new Canvas();
        private readonly Path _body = new Path { StrokeThickness = 14, Stroke = Brushes.Transparent, Cursor = System.Windows.Input.Cursors.Hand };
        private readonly Path _shine = new Path { IsHitTestVisible = false };
        private readonly Path _filletL = new Path { IsHitTestVisible = false }, _filletR = new Path { IsHitTestVisible = false };
        private readonly LinearGradientBrush _fill = new LinearGradientBrush { StartPoint = new Point(0.3, 0), EndPoint = new Point(0.7, 1) };
        private readonly GradientStop _s0 = new GradientStop(), _s1 = new GradientStop { Offset = 1 };
        private readonly SolidColorBrush _filletBrush = new SolidColorBrush();
        private Color _accent, _dark = Color.FromRgb(0x1C, 0x1C, 0x1E);
        private IntPtr _hwnd;
        private bool _clickThrough = true;

        // estado animado
        private double _cx;            // centro de la gota (px de pantalla)
        private double _g;             // 0 = absorbida en el borde, 1 = gota completa
        private double _p, _pv;        // 0 = gota, 1 = panel abierto (con resorte)
        private bool _open;            // el panel está pedido/abierto
        private bool _panelShown;
        private DateTime _outSince = DateTime.MinValue;
        private DateTime _last = DateTime.Now;
        private int _frame;

        private const double WinDip = 150, MaxDropH = 36, BulbR = 12.5, NeckHalf = 3.4, ReachPx = 150, FilletDip = 14;
        private double PanelW => _top ? 300 : 300;
        private double PanelH => _top ? 44 : 64;
        // 1.9.78: tamaño real del panel (en DIP), medido cuando el panel está abierto; se suaviza para que no salte
        private double _pw, _ph;

        public DropletWindow(MonitorInfo m, bool top, Window panel, Func<PxRect?> panelRect, Action openPanel, Action closePanel)
        {
            _mon = m; _top = top; _panel = panel; _panelRect = panelRect; _openPanel = openPanel; _closePanel = closePanel;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            Topmost = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = 0; Top = 0; Width = 1; Height = 1;
            _cx = m.Bounds.Left + m.Bounds.Width / 2.0;
            _pw = PanelW; _ph = PanelH;

            _accent = Application.Current.TryFindResource("Mc.Accent") is SolidColorBrush ab ? ab.Color : Color.FromRgb(0x0A, 0x84, 0xFF);
            _fill.GradientStops.Add(_s0); _fill.GradientStops.Add(_s1);
            _body.Fill = _fill;
            _shine.Fill = new SolidColorBrush(Color.FromArgb(120, 255, 255, 255));
            _filletL.Fill = _filletBrush; _filletR.Fill = _filletBrush;
            _canvas.Children.Add(_filletL); _canvas.Children.Add(_filletR); _canvas.Children.Add(_body); _canvas.Children.Add(_shine);
            if (!top) { _canvas.RenderTransformOrigin = new Point(0.5, 0.5); _canvas.RenderTransform = new ScaleTransform(1, -1); } // abajo: espejo
            Content = _canvas;
            _body.MouseLeftButtonDown += (_, _) => Tap();
            SourceInitialized += OnInit;
        }

        private void OnInit(object? s, EventArgs e)
        {
            _hwnd = new WindowInteropHelper(this).Handle;
            WindowOps.MakeToolNoActivate(this);
            SetClickThrough(true);
            int h = (int)Math.Round(WinDip * _mon.Scale);
            int y = _top ? _mon.Bounds.Top : _mon.Bounds.Bottom - h;
            Win32.SetWindowPos(_hwnd, Win32.HWND_TOPMOST, _mon.Bounds.Left, y, _mon.Bounds.Width, h, Win32.SWP_NOACTIVATE);
            CompositionTarget.Rendering += OnFrame;
        }

        private void Tap()
        {
            if (_open) return;
            _open = true;
            _outSince = DateTime.MinValue;
        }

        private static double Lerp(double a, double b, double t) => a + (b - a) * t;
        private static double Smooth(double t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
        private static Color Mix(Color a, Color b, double t) =>
            Color.FromRgb((byte)Lerp(a.R, b.R, t), (byte)Lerp(a.G, b.G, t), (byte)Lerp(a.B, b.B, t));

        private void OnFrame(object? s, EventArgs e)
        {
            var now = DateTime.Now;
            double dt = Math.Min(0.05, (now - _last).TotalSeconds); _last = now;
            if (dt <= 0) return;
            if (!Win32.GetCursorPos(out var cur)) return;
            var b = _mon.Bounds;
            double sc = _mon.Scale;
            double distEdge = _top ? (cur.y - b.Top) : (b.Bottom - cur.y);
            bool inX = cur.x >= b.Left && cur.x < b.Right;
            bool near = inX && distEdge >= -4 && distEdge <= ReachPx;

            // reposo total: no gastar nada
            if (!_open && !near && _g < 0.005 && _p < 0.005)
            {
                if (_body.Visibility != Visibility.Collapsed) { _body.Visibility = Visibility.Collapsed; _shine.Visibility = Visibility.Collapsed; _filletL.Visibility = Visibility.Collapsed; _filletR.Visibility = Visibility.Collapsed; }
                SetClickThrough(true);
                return;
            }

            PxRect? pr = _panelShown ? _panelRect() : null;
            if (pr is PxRect mr && mr.Right - mr.Left > 0 && mr.Bottom - mr.Top > 0)
            {
                // 1.9.78: la gota toma el tamaño del panel real (isla o Dock), suavemente
                double tw = (mr.Right - mr.Left) / sc, th = (mr.Bottom - mr.Top) / sc;
                _pw += (tw - _pw) * Math.Min(1, dt * 12);
                _ph += (th - _ph) * Math.Min(1, dt * 12);
            }

            // ---- cuándo cerrar: el mouse salió de la gota y del panel durante un rato ----
            if (_open)
            {
                bool inside = false;
                if (pr is PxRect r) inside = cur.x >= r.Left - 24 && cur.x < r.Right + 24 && (_top ? cur.y < r.Bottom + 24 : cur.y >= r.Top - 24);
                else inside = near; // todavía formándose: mientras el mouse siga cerca del borde
                if (_p < 0.9 && !_panelShown) inside = inside || near;
                if (inside) _outSince = DateTime.MinValue;
                else if (_outSince == DateTime.MinValue) _outSince = now;
                else if ((now - _outSince).TotalMilliseconds > 450) CloseNow();
            }

            // ---- movimiento ----
            double targetCx = _open ? b.Left + b.Width / 2.0 : (near ? cur.x : _cx);
            _cx += (targetCx - _cx) * Math.Min(1, dt * (_open ? 9 : 13));
            double prox = near ? Math.Clamp(1 - distEdge / ReachPx, 0, 1) : 0;
            double gTarget = _open ? 1 : (near ? 0.3 + 0.7 * Smooth(prox * 1.4) : 0);
            _g += (gTarget - _g) * Math.Min(1, dt * (gTarget > _g ? 9 : 6));
            // resorte para abrir/cerrar (un poquito de rebote)
            double pTarget = _open ? 1 : 0;
            for (double t = dt; t > 0; t -= 0.008)
            {
                double step = Math.Min(0.008, t);
                _pv += (170 * (pTarget - _p) - 17 * _pv) * step;
                _p += _pv * step;
            }
            _p = Math.Clamp(_p, -0.02, 1.08);

            // al llegar a ~60 % se muestra el panel de verdad
            if (_open && !_panelShown && _p > 0.6)
            {
                _panelShown = true;
                try { _openPanel(); } catch (Exception ex) { Log.Write("Gota: " + ex.Message); }
            }
            if (_panelShown)
            {
                // la gota va por DEBAJO del panel real
                var ph = new WindowInteropHelper(_panel).Handle;
                if (ph != IntPtr.Zero && _frame % 15 == 0)
                    Win32.SetWindowPos(_hwnd, ph, 0, 0, 0, 0, Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE);
            }
            _frame++;

            Draw(pr, sc);

            // ¿el cursor está sobre la gota? entonces se vuelve tocable
            bool overBlob = false;
            if (!_open && _g > 0.25)
            {
                double dipH = MaxDropH * _g;
                double cy = _top ? b.Top + (dipH - BulbR * _g) * sc : b.Bottom - (dipH - BulbR * _g) * sc;
                double rr = (BulbR * _g + 8) * sc;
                overBlob = (cur.x - _cx) * (cur.x - _cx) + (cur.y - cy) * (cur.y - cy) <= rr * rr;
            }
            SetClickThrough(!overBlob);
        }

        private void CloseNow()
        {
            _open = false;
            _outSince = DateTime.MinValue;
            if (_panelShown) { _panelShown = false; try { _closePanel(); } catch (Exception ex) { Log.Write("Gota: " + ex.Message); } }
        }

        private void Draw(PxRect? pr, double sc)
        {
            double g = Math.Clamp(_g, 0, 1), q = Math.Clamp(_p, 0, 1.08);
            double cx = (_cx - _mon.Bounds.Left) / sc;              // centro en DIP de la ventana
            double Hd = Math.Max(1.5, MaxDropH * g), r = Math.Max(0.8, BulbR * g), n0 = Math.Max(0.5, NeckHalf * g), fd = 3 + 3 * g;
            double bw = Lerp(r, _pw / 2, q);
            double yb = Lerp(Hd, _ph, q);
            double cr = Math.Min(Lerp(r, 18, q), Math.Min(bw, yb / 2));
            double f = Lerp(fd, FilletDip, q);
            double n = Math.Min(bw, Lerp(n0, bw, Smooth(q)));
            double yMid = Math.Max(f + 1, yb - cr);

            var sg = new StreamGeometry();
            using (var c = sg.Open())
            {
                c.BeginFigure(new Point(cx - n - f, 0), true, true);
                c.QuadraticBezierTo(new Point(cx - n, 0), new Point(cx - n, f), true, true);
                c.BezierTo(new Point(cx - n, f + (yMid - f) * 0.45), new Point(cx - bw, yMid - (yMid - f) * 0.45), new Point(cx - bw, yMid), true, true);
                c.ArcTo(new Point(cx - bw + cr, yb), new Size(cr, cr), 0, false, SweepDirection.Counterclockwise, true, true);
                c.LineTo(new Point(cx + bw - cr, yb), true, true);
                c.ArcTo(new Point(cx + bw, yMid), new Size(cr, cr), 0, false, SweepDirection.Counterclockwise, true, true);
                c.BezierTo(new Point(cx + bw, yMid - (yMid - f) * 0.45), new Point(cx + n, f + (yMid - f) * 0.45), new Point(cx + n, f), true, true);
                c.QuadraticBezierTo(new Point(cx + n, 0), new Point(cx + n + f, 0), true, true);
            }
            sg.Freeze();
            _body.Data = sg;

            // color: agua (acento) → oscuro del panel
            double dk = Smooth(q);
            _s0.Color = Mix(Mix(_accent, Colors.White, 0.35), _dark, dk);
            _s1.Color = Mix(Mix(_accent, Colors.Black, 0.18), _dark, dk);
            _filletBrush.Color = _dark;

            // el cuerpo se desvanece cuando el panel real ya está (quedan solo los empalmes)
            double bodyAlpha = _panelShown ? 1 - Smooth((q - 0.75) / 0.25) : 1;
            _body.Opacity = bodyAlpha;
            _body.IsHitTestVisible = !_open;
            _body.Visibility = Visibility.Visible;

            // brillo del agua (solo mientras es gota)
            double shineA = (1 - Smooth(q * 2)) * g;
            if (shineA > 0.05)
            {
                double sx = cx - r * 0.35, sy = yb - r * 1.45, sw = r * 0.45, sh = r * 0.7;
                _shine.Data = new EllipseGeometry(new Point(sx, sy), sw, sh);
                _shine.Opacity = shineA; _shine.Visibility = Visibility.Visible;
            }
            else _shine.Visibility = Visibility.Collapsed;

            // empalmes cóncavos junto al panel real (menisco)
            if (_panelShown && pr is PxRect rc)
            {
                double xl = (rc.Left - _mon.Bounds.Left) / sc, xr = (rc.Right - _mon.Bounds.Left) / sc;
                double a = Smooth((q - 0.6) / 0.4);
                _filletL.Data = Fillet(xl, FilletDip, true); _filletR.Data = Fillet(xr, FilletDip, false);
                _filletL.Opacity = a; _filletR.Opacity = a;
                _filletL.Visibility = Visibility.Visible; _filletR.Visibility = Visibility.Visible;
            }
            else { _filletL.Visibility = Visibility.Collapsed; _filletR.Visibility = Visibility.Collapsed; }
        }

        private static Geometry Fillet(double x, double f, bool left)
        {
            var sg = new StreamGeometry();
            using (var c = sg.Open())
            {
                if (left)
                {
                    c.BeginFigure(new Point(x, 0), true, true);
                    c.LineTo(new Point(x - f, 0), true, false);
                    c.ArcTo(new Point(x, f), new Size(f, f), 0, false, SweepDirection.Clockwise, true, false);
                }
                else
                {
                    c.BeginFigure(new Point(x, 0), true, true);
                    c.LineTo(new Point(x + f, 0), true, false);
                    c.ArcTo(new Point(x, f), new Size(f, f), 0, false, SweepDirection.Counterclockwise, true, false);
                }
            }
            sg.Freeze();
            return sg;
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
            if (_panelShown) { try { _closePanel(); } catch { } }
            try { Close(); } catch { }
        }
    }
}

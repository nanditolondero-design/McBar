// McBar — Creado por Andrés Londero
// 1.9.90: ventana arrastrada a la papelera (etapa 8). Al soltar el botón izquierdo, si la ventana activa se movió
// durante el arrastre y el cursor quedó sobre la papelera del Dock, la ventana se minimiza dentro de ella con el
// efecto genio. Minimiza y no cierra: cerrar pierde trabajo sin aviso. Los escritorios y las barras no cuentan.
using System;
using System.Windows.Threading;
using McBar.Core;

namespace McBar.Native
{
    internal sealed class WindowTrashWatcher : IDisposable
    {
        private const int MoveThresholdPx = 24;
        private const int HitMarginPx = 8;
        private readonly Func<PixelRect?> _trash;
        private readonly DispatcherTimer _timer;
        private bool _held;
        private IntPtr _win;
        private Win32.RECT _startRect;

        public WindowTrashWatcher(Func<PixelRect?> trash, int intervalMs = 40)
        {
            _trash = trash;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(intervalMs) };
            _timer.Tick += (_, _) => Poll();
        }

        public void Start() => _timer.Start();

        public void Stop() => _timer.Stop();

        private void Poll()
        {
            bool held = (Win32.GetAsyncKeyState(Win32.VK_LBUTTON) & 0x8000) != 0;
            if (held && !_held)
            {
                // Al apretar: se recuerda la ventana activa y su posición.
                _win = Win32.GetForegroundWindow();
                if (_win == IntPtr.Zero || !Win32.GetWindowRect(_win, out _startRect)) _win = IntPtr.Zero;
            }
            else if (!held && _held && _win != IntPtr.Zero)
            {
                var win = _win;
                _win = IntPtr.Zero;
                TryAbsorb(win);
            }
            _held = held;
        }

        private void TryAbsorb(IntPtr win)
        {
            if (!Win32.IsWindow(win) || Win32.IsIconic(win) || Win32.IsZoomed(win)) return;
            string cls = WindowOps.GetClass(win);
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd") return;
            if (!Win32.GetWindowRect(win, out var now)) return;
            if (!MovedEnough(_startRect, now, MoveThresholdPx)) return;
            var trash = _trash();
            if (trash == null || !Win32.GetCursorPos(out var p)) return;
            if (!Hit(trash.Value, p.x, p.y, HitMarginPx)) return;
            Win32.ShowWindow(win, Win32.SW_MINIMIZE); // 1.9.96: sin efecto genio
        }

        /// <summary>Pura: ¿la ventana se movió al menos "min" píxeles (suma de desplazamientos en X e Y)? Se prueba.</summary>
        public static bool MovedEnough(Win32.RECT before, Win32.RECT after, int min)
            => Math.Abs(after.left - before.left) + Math.Abs(after.top - before.top) >= min;

        /// <summary>Pura: ¿el punto está dentro del rectángulo, con un margen? Se prueba.</summary>
        public static bool Hit(PixelRect r, int x, int y, int margin)
            => x >= r.X - margin && x <= r.X + r.W + margin && y >= r.Y - margin && y <= r.Y + r.H + margin;

        public void Dispose() => _timer.Stop();
    }
}

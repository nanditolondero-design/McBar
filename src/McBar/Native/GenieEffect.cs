// McBar — Creado por Andrés Londero
// 1.9.85: efecto genio (etapa 8). Al minimizar, una ventana superpuesta muestra la miniatura en vivo de DWM
// y se achica hacia el centro inferior del monitor; al terminar se minimiza la ventana real. Al restaurar, es al revés.
// DWMWA_TRANSITIONS_FORCEDISABLED apaga la animación nativa de Windows mientras dura el efecto, para que no se vean dos.
// La matemática está en Core/GenieMath.cs.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using McBar.Core;

namespace McBar.Native
{
    internal static class GenieEffect
    {
        private const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;
        private static readonly Dictionary<IntPtr, Win32.RECT> _lastRects = new Dictionary<IntPtr, Win32.RECT>();

        /// <summary>Activado por defecto. Si se apaga, minimizar y restaurar vuelven al comportamiento de siempre.</summary>
        public static bool Enabled { get; set; } = true;

        /// <summary>Minimiza con el efecto. "done" se llama al terminar (o enseguida si no hay efecto).</summary>
        public static void Minimize(IntPtr hwnd, Action? done = null, PixelRect? targetOverride = null)
        {
            if (hwnd == IntPtr.Zero) { done?.Invoke(); return; }
            if (!Enabled || Win32.IsIconic(hwnd) || !Win32.GetWindowRect(hwnd, out var r) || r.right <= r.left || r.bottom <= r.top)
            {
                Win32.ShowWindow(hwnd, Win32.SW_MINIMIZE);
                done?.Invoke();
                return;
            }
            _lastRects[hwnd] = r;
            PixelRect target;
            if (targetOverride.HasValue) target = targetOverride.Value;
            else
            {
                var mon = Monitors.FromWindow(hwnd);
                if (mon == null) { Win32.ShowWindow(hwnd, Win32.SW_MINIMIZE); done?.Invoke(); return; }
                var w = mon.Work;
                target = GenieMath.TargetFor(w.Left, w.Top, w.Right, w.Bottom);
            }
            var from = new PixelRect(r.left, r.top, r.right - r.left, r.bottom - r.top);
            Run(hwnd, from, target, () =>
            {
                Win32.ShowWindow(hwnd, Win32.SW_MINIMIZE);
                done?.Invoke();
            });
        }

        /// <summary>Restaura con el efecto desde el lugar donde quedó minimizada. Si no sabe dónde estaba, restaura sin efecto.</summary>
        public static void Restore(IntPtr hwnd, Action? done = null)
        {
            if (hwnd == IntPtr.Zero) { done?.Invoke(); return; }
            if (!Enabled || !Win32.IsIconic(hwnd) || !_lastRects.TryGetValue(hwnd, out var saved))
            {
                if (Win32.IsIconic(hwnd)) Win32.ShowWindow(hwnd, Win32.SW_RESTORE);
                done?.Invoke();
                return;
            }
            var mon = Monitors.FromWindow(hwnd);
            if (mon == null) { Win32.ShowWindow(hwnd, Win32.SW_RESTORE); done?.Invoke(); return; }
            var w = mon.Work;
            var from = GenieMath.TargetFor(w.Left, w.Top, w.Right, w.Bottom);
            var to = new PixelRect(saved.left, saved.top, saved.right - saved.left, saved.bottom - saved.top);
            Run(hwnd, from, to, () =>
            {
                Win32.ShowWindow(hwnd, Win32.SW_RESTORE);
                done?.Invoke();
            });
        }

        private static void Run(IntPtr source, PixelRect from, PixelRect to, Action atEnd)
        {
            var win = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ShowInTaskbar = false,
                Topmost = true,
                ShowActivated = false,
                ResizeMode = ResizeMode.NoResize,
                Width = 1,
                Height = 1
            };
            win.SourceInitialized += (_, _) => WindowOps.MakeToolNoActivate(win);
            win.Show();
            var h = new WindowInteropHelper(win).Handle;
            var thumb = new DwmThumb(h, source);
            if (!thumb.Ok)
            {
                // Sin miniatura no hay efecto: se termina en el acto.
                win.Close();
                atEnd();
                return;
            }

            int off = 1;
            Win32.DwmSetWindowAttribute(source, DWMWA_TRANSITIONS_FORCEDISABLED, ref off, 4);
            var sw = Stopwatch.StartNew();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (_, _) =>
            {
                double t = GenieMath.Progress(sw.Elapsed.TotalMilliseconds);
                var r = GenieMath.Lerp(from, to, GenieMath.EaseOut(t));
                Win32.SetWindowPos(h, Win32.HWND_TOPMOST, r.X, r.Y, r.W, r.H, Win32.SWP_NOACTIVATE);
                thumb.Show(0, 0, r.W, r.H, GenieMath.Opacity(t));
                if (t < 1) return;

                timer.Stop();
                int on = 0;
                Win32.DwmSetWindowAttribute(source, DWMWA_TRANSITIONS_FORCEDISABLED, ref on, 4);
                atEnd();
                thumb.Dispose();
                win.Close();
            };
            timer.Start();
        }
    }
}

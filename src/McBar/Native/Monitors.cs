// McBar — Creado por Andrés Londero
// Monitores conectados y "área de trabajo" de cada uno (el espacio que usan las ventanas maximizadas).
// McBar fija el área de trabajo por su cuenta: así desaparece el espacio que Windows guardaba para su
// barra de tareas y se reserva solo lo que ocupan la barra de menú y el Dock.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using McBar.Core;
using McBar.MenuBar;

namespace McBar.Native
{
    public sealed class MonitorInfo
    {
        public IntPtr Handle { get; init; }
        public string Device { get; init; } = "";
        public bool Primary { get; init; }
        /// <summary>Rectángulo completo del monitor, en píxeles.</summary>
        public PxRect Bounds { get; init; }
        public PxRect Work { get; init; }
        /// <summary>
        /// 1.5.0: escala de ESTE monitor (1 = 100 %, 1.25 = 125 %…). Con monitores de escalas distintas cada uno
        /// tiene la suya; antes se usaba la del principal para todos y en el otro se veía borroso o corrido.
        /// </summary>
        public double Scale { get; init; } = 1.0;
    }

    public readonly struct PxRect
    {
        public int Left { get; init; }
        public int Top { get; init; }
        public int Right { get; init; }
        public int Bottom { get; init; }
        public int Width => Right - Left;
        public int Height => Bottom - Top;
        public PxRect(int l, int t, int r, int b) { Left = l; Top = t; Right = r; Bottom = b; }
        public bool Contains(int x, int y) => x >= Left && x < Right && y >= Top && y < Bottom;
        public override string ToString() => $"{Left},{Top},{Right},{Bottom}";
    }

    internal static class Monitors
    {
        public static List<MonitorInfo> All()
        {
            var list = new List<MonitorInfo>();
            Win32.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr h, IntPtr hdc, ref Win32.RECT rc, IntPtr data) =>
            {
                var mi = Get(h);
                if (mi != null) list.Add(mi);
                return true;
            }, IntPtr.Zero);
            list.Sort((a, b) => a.Primary == b.Primary ? a.Bounds.Left.CompareTo(b.Bounds.Left) : (a.Primary ? -1 : 1));
            return list;
        }

        public static MonitorInfo? Get(IntPtr hMonitor)
        {
            var info = new Win32.MONITORINFOEX { cbSize = Marshal.SizeOf<Win32.MONITORINFOEX>(), szDevice = "" };
            if (!Win32.GetMonitorInfo(hMonitor, ref info)) return null;
            return new MonitorInfo
            {
                Handle = hMonitor,
                Device = info.szDevice ?? "",
                Primary = (info.dwFlags & Win32.MONITORINFOF_PRIMARY) != 0,
                Bounds = new PxRect(info.rcMonitor.left, info.rcMonitor.top, info.rcMonitor.right, info.rcMonitor.bottom),
                Work = new PxRect(info.rcWork.left, info.rcWork.top, info.rcWork.right, info.rcWork.bottom),
                Scale = Win32.MonitorScale(hMonitor)
            };
        }

        public static MonitorInfo? FromWindow(IntPtr hwnd) => Get(Win32.MonitorFromWindow(hwnd, Win32.MONITOR_DEFAULTTONEAREST));

        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr MonitorFromPoint(Win32.POINT pt, uint flags);

        /// <summary>Monitor que contiene el punto (píxeles de pantalla). 1.0.0: esquinas activas.</summary>
        public static MonitorInfo? FromPoint(int x, int y) => Get(MonitorFromPoint(new Win32.POINT { x = x, y = y }, 2 /*NEAREST*/));
    }

    /// <summary>Administra el área de trabajo de cada monitor.</summary>
    internal static class WorkArea
    {
        private static readonly Dictionary<string, PxRect> Desired = new Dictionary<string, PxRect>();
        private static readonly Queue<DateTime> Fixes = new Queue<DateTime>();
        private static DateTime _pausedUntil = DateTime.MinValue;
        private static int _pauses;
        private static bool _gaveUp;
        /// <summary>1.9.70: cuando se pierde el lugar de la barra de arriba, re-afirmar su AppBar (lo nativo: Windows
        /// vuelve a reservar el lugar y reacomoda ventanas e íconos solo, y el tope "pega"). Lo cablea App con la barra
        /// de cada monitor. Antes solo se re-fijaba el área a mano (band-aid que el Explorador volvía a deshacer).</summary>
        public static Action<string>? ReassertBar;

        /// <summary>Calcula el área de trabajo: el monitor menos lo reservado arriba y abajo (pura, se prueba).</summary>
        public static PxRect Compute(PxRect bounds, int topPx, int bottomPx) =>
            new PxRect(bounds.Left, bounds.Top + Math.Max(0, topPx), bounds.Right, bounds.Bottom - Math.Max(0, bottomPx));

        private static DateTime _silentUntil = DateTime.MinValue;

        /// <summary>1.9.104: true mientras McBar acaba de avisar al escritorio (los avisos que llegan son suyos).</summary>
        public static bool IsAnnouncing => DateTime.UtcNow < _silentUntil;

        /// <returns>1.9.8: true si cambió el área de trabajo de ese monitor.</returns>
        public static bool Set(MonitorInfo m, int topPx, int bottomPx)
        {
            var r = Compute(m.Bounds, topPx, bottomPx);
            // Un pedido explícito (arranque, Preferencias, monitores) vuelve a habilitar el vigilante.
            if (!Desired.TryGetValue(m.Device, out var prev) || prev.Left != r.Left || prev.Top != r.Top || prev.Right != r.Right || prev.Bottom != r.Bottom)
            { _gaveUp = false; _pauses = 0; Fixes.Clear(); }
            Desired[m.Device] = r;
            var w = m.Work;
            if (w.Left == r.Left && w.Top == r.Top && w.Right == r.Right && w.Bottom == r.Bottom) return false; // ya está bien: no avisar a todas las apps
            Apply(r);
            return true;
        }

        /// <summary>
        /// 1.9.8: vuelve a poner el área de trabajo AVISANDO a todas las ventanas y acomoda las maximizadas que
        /// quedaron ocupando todo el monitor (debajo de la barra de arriba o del Dock). Se usa al arrancar: el
        /// Explorador suele devolver el monitor entero mientras esconde su barra, y las ventanas y los íconos del
        /// escritorio quedaban debajo de la barra de McBar.
        /// </summary>
        public static void Refresh()
        {
            if (Desired.Count == 0) return;
            var before = new Dictionary<string, PxRect>();
            foreach (var m in Monitors.All())
            {
                if (!Desired.TryGetValue(m.Device, out var want)) continue;
                before[m.Device] = m.Bounds; // las que se maximizaron con el monitor entero
                Apply(want, notify: true);
            }
            _gaveUp = false; _pauses = 0; Fixes.Clear();
            McBar.Core.MaximizedFit.Schedule(before);
        }

        /// <summary>
        /// 1.9.65: vuelve a poner el área de trabajo SIN avisar a nadie (ni a las ventanas ni al Explorador). Avisar hacía que el
        /// Explorador la volviera a cambiar y se armaba un ida y vuelta cada ~2 s. Devuelve true si cambió algo.
        /// </summary>
        public static bool ReapplyQuiet()
        {
            bool changed = false;
            foreach (var m in Monitors.All())
            {
                if (!Desired.TryGetValue(m.Device, out var want)) continue;
                var w = m.Work;
                if (w.Left == want.Left && w.Top == want.Top && w.Right == want.Right && w.Bottom == want.Bottom) continue;
                Apply(want, notify: false);
                changed = true;
            }
            return changed;
        }

        /// <param name="notify">
        /// true = avisar a todas las ventanas (las maximizadas se reacomodan). Las correcciones del vigilante
        /// van SIN aviso (0.4.1): así ninguna ventana se sacude y el Explorador no se entera y no vuelve a
        /// cambiarla; las ventanas que se maximicen después ya usan el área correcta.
        /// </param>
        private static void Apply(PxRect r, bool notify = true, bool force = false, [CallerMemberName] string who = "")
        {
            // 1.9.101: si la barra de ManagedShell reserva el lugar de arriba del principal, no se lo quitamos.
            // force = true solo al devolver la pantalla completa (la barra ya no está).
            if (!force && PrimaryManagedBar.WouldDropBarTop(r))
            {
                Log.Write($"Área de trabajo: {who} quiso dejar el principal sin el lugar de la barra ({r}); se mantiene la reserva de ManagedShell.");
                return;
            }
            var rc = new Win32.RECT { left = r.Left, top = r.Top, right = r.Right, bottom = r.Bottom };
            Win32.SystemParametersInfoRect(Win32.SPI_SETWORKAREA, 0, ref rc, notify ? Win32.SPIF_SENDCHANGE : 0);
            if (notify) AnnounceToDesktop();
        }

        /// <summary>
        /// 1.9.64: los íconos del escritorio solo se reacomodan cuando el Explorador recibe el aviso de que cambió el área de
        /// trabajo, y Windows no lo manda si el valor ya era el mismo. Se manda a mano (a todos y al escritorio), dos veces
        /// (la segunda un poco después, cuando el escritorio ya terminó de armarse). Fuera de la interfaz: es un envío que espera.
        /// </summary>
        public static void AnnounceToDesktop()
        {
            // 1.9.104: mientras McBar avisa (y un poco después) el aviso de área de trabajo es el suyo: el gancho no reacciona,
            // si no se arma un bucle (aviso -> el Explorador cambia el área -> aviso de vuelta -> McBar la corrige otra vez).
            _silentUntil = DateTime.UtcNow.AddSeconds(5);
            System.Threading.Tasks.Task.Run(async () =>
            {
                for (int i = 0; i < 2; i++)
                {
                    try
                    {
                        const uint SPI_SETWORKAREA = 0x002F;
                        Win32.SendMessageTimeout(Win32.HWND_BROADCAST, Win32.WM_SETTINGCHANGE, (IntPtr)SPI_SETWORKAREA, IntPtr.Zero, Win32.SMTO_ABORTIFHUNG, 500, out _);
                        // el escritorio: SHELLDLL_DefView dentro de Progman o de algún WorkerW
                        Win32.EnumWindows((h, _) =>
                        {
                            var cls = WindowOps.GetClass(h);
                            if (cls != "Progman" && cls != "WorkerW") return true;
                            var view = Win32.FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null);
                            if (view == IntPtr.Zero) return true;
                            Win32.SendMessageTimeout(view, Win32.WM_SETTINGCHANGE, (IntPtr)SPI_SETWORKAREA, IntPtr.Zero, Win32.SMTO_ABORTIFHUNG, 500, out _);
                            var list = Win32.FindWindowEx(view, IntPtr.Zero, "SysListView32", null);
                            if (list != IntPtr.Zero)
                                Win32.SendMessageTimeout(list, Win32.WM_SETTINGCHANGE, (IntPtr)SPI_SETWORKAREA, IntPtr.Zero, Win32.SMTO_ABORTIFHUNG, 500, out _);
                            return true;
                        }, IntPtr.Zero);
                    }
                    catch { }
                    await System.Threading.Tasks.Task.Delay(1500);
                }
                DesktopIcons.FitBelowTopBar();
            });
        }

        /// <summary>
        /// Si Windows (o el Explorador) cambió el área de trabajo, la vuelve a poner como la queremos.
        /// 0.3.3: NUNCA pelear sin fin. Cada corrección hace que todas las ventanas maximizadas se reacomoden;
        /// si el Explorador la vuelve a cambiar seguido (3 veces en 30 s), McBar deja de corregir por 3 minutos.
        /// </summary>
        public static void Verify()
        {
            if (Desired.Count == 0 || _gaveUp || DateTime.Now < _pausedUntil) return;
            // 1.9.30: el hueco de abajo en las ventanas maximizadas suele ser porque el Explorador le sacó el
            // "ocultar automáticamente" a su barra y Windows le reserva el alto. Volvérselo a poner hace que Windows
            // devuelva la pantalla completa sin que McBar tenga que pelear con el área de trabajo (que es lo que
            // sacude las ventanas y lo que lleva a McBar a darse por vencido). Si corrigió algo, salimos: en el
            // próximo ciclo el área ya va a estar bien.
            if (Taskbar.ReassertAutohide()) return;
            while (Fixes.Count > 0 && (DateTime.Now - Fixes.Peek()).TotalSeconds > 30) Fixes.Dequeue();
            foreach (var m in Monitors.All())
            {
                if (!Desired.TryGetValue(m.Device, out var want)) continue;
                var w = m.Work;
                if (w.Left == want.Left && w.Top == want.Top && w.Right == want.Right && w.Bottom == want.Bottom) continue;
                if (Fixes.Count >= 3)
                {
                    // 0.4.1: después de la segunda vez, McBar deja de pelear hasta que cambie algo (monitores,
                    // Preferencias, reinicio del Explorador). Pelear es lo que hacía "temblar" las ventanas.
                    if (++_pauses >= 4)
                    {
                        _gaveUp = true;
                        Log.Write("El Explorador sigue cambiando el área de trabajo; McBar deja de corregirla hasta que cambie algo.");
                    }
                    else
                    {
                        _pausedUntil = DateTime.Now.AddMinutes(3);
                        Log.Write("El Explorador sigue cambiando el área de trabajo; McBar deja de corregirla por 3 minutos para no sacudir las ventanas.");
                    }
                    return;
                }
                Fixes.Enqueue(DateTime.Now);
                // 1.9.8: si se perdió el lugar de la barra de arriba, se avisa a las ventanas (antes iba en
                // silencio y las ventanas y los íconos del escritorio quedaban debajo de la barra) y se
                // acomodan las maximizadas que tomaron el área equivocada.
                bool topLost = w.Top != want.Top;
                // 1.9.70: antes que nada, re-afirmar la AppBar de ese monitor (lo nativo). Así es WINDOWS el que
                // vuelve a reservar el lugar, reacomoda ventanas e íconos y el tope "pega", en vez de que McBar
                // pelee fijando el área a mano (que el Explorador vuelve a deshacer).
                if (topLost) ReassertBar?.Invoke(m.Device);
                // 1.9.92: solo si se perdió el lugar de la barra se avisa y se reacomodan las maximizadas. Una corrección
                // de un borde lateral o inferior ya no repinta todas las ventanas (eso era el pantallazo al acomodarse).
                // 1.9.104: la corrección va SIN aviso (igual que el resto del vigilante). Con aviso, el Explorador volvía a
                // cambiar el área de trabajo y el vigilante la corregía de nuevo, cada pocos segundos (log del 1.9.102).
                Apply(want, notify: false);
                if (topLost) McBar.Core.MaximizedFit.Schedule(new Dictionary<string, PxRect> { [m.Device] = w });
            }
        }

        /// <summary>Al salir: devuelve todo el monitor (el Explorador recalcula lo suyo al volver su barra).</summary>
        public static void Reset()
        {
            foreach (var m in Monitors.All()) Apply(m.Bounds, force: true);
            Desired.Clear();
        }
    }
}

// McBar — Creado por Andrés Londero
// 1.9.65: los íconos del escritorio que quedaron debajo de la barra de arriba se bajan hasta el área de trabajo.
// El escritorio guarda la posición de cada ícono y no los acomoda solo cuando cambia el área de trabajo; acá se leen
// las posiciones (con memoria del Explorador, como TrayImport) y se corren con LVM_SETITEMPOSITION.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using McBar.Core;

namespace McBar.Native
{
    internal static class DesktopIcons
    {
        private const uint LVM_GETITEMCOUNT = 0x1004, LVM_SETITEMPOSITION = 0x100F, LVM_GETITEMPOSITION = 0x1010;
        private static int _running;

        private static IntPtr FindListView()
        {
            IntPtr found = IntPtr.Zero;
            Win32.EnumWindows((h, _) =>
            {
                var cls = WindowOps.GetClass(h);
                if (cls != "Progman" && cls != "WorkerW") return true;
                var view = Win32.FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (view == IntPtr.Zero) return true;
                var list = Win32.FindWindowEx(view, IntPtr.Zero, "SysListView32", null);
                if (list != IntPtr.Zero) { found = list; return false; }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        /// <summary>Baja los íconos que quedaron por encima del área de trabajo (debajo de la barra). Fuera de la interfaz.</summary>
        public static void FitBelowTopBar()
        {
            if (!SettingsStore.Current.FitDesktopIcons) return;
            if (System.Threading.Interlocked.Exchange(ref _running, 1) == 1) return;
            Task.Run(() =>
            {
                try { Fit(); }
                catch (Exception ex) { Log.Write("Íconos del escritorio: " + ex.Message); }
                finally { _running = 0; }
            });
        }

        private static void Fit()
        {
            var lv = FindListView();
            if (lv == IntPtr.Zero) return;
            if (!Win32.GetWindowRect(lv, out var wr)) return;
            Win32.GetWindowThreadProcessId(lv, out uint pid);
            if (pid == 0) return;
            var hProc = Win32.OpenProcess(Win32.PROCESS_VM_OPERATION | Win32.PROCESS_VM_READ | Win32.PROCESS_VM_WRITE | Win32.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (hProc == IntPtr.Zero) return;
            IntPtr remote = IntPtr.Zero;
            try
            {
                Win32.SendMessageTimeout(lv, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero, Win32.SMTO_ABORTIFHUNG, 800, out var cnt);
                int count = (int)cnt.ToInt64();
                if (count <= 0 || count > 2000) return;
                remote = Win32.VirtualAllocEx(hProc, IntPtr.Zero, (IntPtr)16, Win32.MEM_COMMIT | Win32.MEM_RESERVE, Win32.PAGE_READWRITE);
                if (remote == IntPtr.Zero) return;

                var monitors = Monitors.All();
                var items = new List<(int idx, int x, int y, int mon)>();
                var buf = new byte[8];
                for (int i = 0; i < count; i++)
                {
                    Win32.SendMessageTimeout(lv, LVM_GETITEMPOSITION, (IntPtr)i, remote, Win32.SMTO_ABORTIFHUNG, 300, out var ok);
                    if (ok == IntPtr.Zero) continue;
                    if (!Win32.ReadProcessMemory(hProc, remote, buf, (IntPtr)8, out _)) continue;
                    int x = BitConverter.ToInt32(buf, 0), y = BitConverter.ToInt32(buf, 4);
                    int sx = wr.left + x + 24, sy = wr.top + y + 24; // un punto dentro del ícono
                    int mi = -1;
                    for (int k = 0; k < monitors.Count; k++)
                    {
                        var b = monitors[k].Bounds;
                        if (sx >= b.Left && sx < b.Right && sy >= b.Top && sy < b.Bottom) { mi = k; break; }
                    }
                    if (mi >= 0) items.Add((i, x, y, mi));
                }

                for (int k = 0; k < monitors.Count; k++)
                {
                    var work = monitors[k].Work;
                    // el área de trabajo puede estar perdida (arriba=0): se usa lo que la barra debería reservar
                    var dev = monitors[k].Device;
                    int reserve = Math.Max(App.MenuBars.Find(x => x.Monitor.Device == dev)?.ReservePx ?? 0,
                                           App.Islands.Find(x => x.Monitor.Device == dev)?.ReservePx ?? 0);
                    int topLimit = Math.Max(work.Top, monitors[k].Bounds.Top + reserve);
                    int minScreenY = int.MaxValue;
                    foreach (var it in items) if (it.mon == k) minScreenY = Math.Min(minScreenY, wr.top + it.y);
                    if (minScreenY == int.MaxValue || minScreenY >= topLimit) continue;
                    int delta = topLimit - minScreenY;
                    int moved = 0;
                    foreach (var it in items)
                    {
                        if (it.mon != k) continue;
                        int ny = it.y + delta;
                        if (wr.top + ny + 80 > work.Bottom) continue; // no empujar los de abajo debajo del Dock
                        var lp = (IntPtr)(((ny & 0xFFFF) << 16) | (it.x & 0xFFFF));
                        Win32.SendMessageTimeout(lv, LVM_SETITEMPOSITION, (IntPtr)it.idx, lp, Win32.SMTO_ABORTIFHUNG, 300, out _);
                        moved++;
                    }
                    Log.Write($"Íconos del escritorio: {moved} bajados {delta} px (estaban debajo de la barra de arriba).");
                }
            }
            finally
            {
                if (remote != IntPtr.Zero) Win32.VirtualFreeEx(hProc, remote, IntPtr.Zero, Win32.MEM_RELEASE);
                Win32.CloseHandle(hProc);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using McBar.Core;
using McBar.Panels;

namespace McBar.Native
{
    /// <summary>
    /// 1.9.81: ícono propio de McBar en la bandeja de Windows (junto al reloj).
    /// Clic izquierdo o derecho abre un menú: Abrir Preferencias, Iniciar con Windows, Apps de la bandeja y Salir.
    /// Usa Shell_NotifyIcon directo (sin WinForms). Vuelve a registrarse si el Explorador se reinicia (TaskbarCreated).
    /// </summary>
    internal static class McBarTrayIcon
    {
        private const uint NIM_ADD = 0, NIM_DELETE = 2, NIM_SETVERSION = 4;
        private const uint NIF_MESSAGE = 0x1, NIF_ICON = 0x2, NIF_TIP = 0x4;
        private const uint NOTIFYICON_VERSION_4 = 4;
        private const int WM_APP_TRAY = 0x8001;   // WM_APP + 1: mensaje de callback del ícono
        private const int WM_LBUTTONUP = 0x0202, WM_RBUTTONUP = 0x0205, WM_CONTEXTMENU = 0x007B;
        private const uint IconId = 1;
        private const int MaxRegistryApps = 40;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NOTIFYICONDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uID;
            public uint uFlags;
            public uint uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
            public uint dwState;
            public uint dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
            public uint uVersion;               // unión con uTimeout: en versión 4 se usa como versión
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
            public uint dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern bool Shell_NotifyIconW(uint dwMessage, ref NOTIFYICONDATA lpData);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr ExtractIconW(IntPtr hInst, string exeFileName, uint iconIndex);

        private static HwndSource? _source;
        private static IntPtr _hwnd, _icon;
        private static uint _wmTaskbarCreated;
        private static bool _menuOpen;

        public static void Start()
        {
            if (_source != null) return;
            try
            {
                var p = new HwndSourceParameters("McBarTrayIcon") { WindowStyle = 0, ParentWindow = Win32.HWND_MESSAGE };
                _source = new HwndSource(p);
                _source.AddHook(WndProc);
                _hwnd = _source.Handle;
                _wmTaskbarCreated = Win32.RegisterWindowMessage("TaskbarCreated");
                _icon = LoadIcon();
                Add();
            }
            catch (Exception ex) { Log.Write("Ícono propio de la bandeja: " + ex.Message); }
        }

        public static void Stop()
        {
            if (_source == null) return;
            try
            {
                var d = Data();
                Shell_NotifyIconW(NIM_DELETE, ref d);
            }
            catch { }
            _source.Dispose();
            _source = null;
            if (_icon != IntPtr.Zero) { Win32.DestroyIcon(_icon); _icon = IntPtr.Zero; }
        }

        private static NOTIFYICONDATA Data() => new NOTIFYICONDATA
        {
            cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = _hwnd,
            uID = IconId,
            uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = WM_APP_TRAY,
            hIcon = _icon,
            szTip = "McBar"
        };

        private static void Add()
        {
            var d = Data();
            if (!Shell_NotifyIconW(NIM_ADD, ref d)) { Log.Write("Ícono propio de la bandeja: no se pudo agregar"); return; }
            d.uVersion = NOTIFYICON_VERSION_4; // versión 4: el mensaje llega en LOWORD(lParam)
            Shell_NotifyIconW(NIM_SETVERSION, ref d);
        }

        private static IntPtr LoadIcon()
        {
            try
            {
                var exe = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exe)) return IntPtr.Zero;
                var h = ExtractIconW(IntPtr.Zero, exe, 0);
                return (long)h > 1 ? h : IntPtr.Zero;
            }
            catch { return IntPtr.Zero; }
        }

        private static IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (_wmTaskbarCreated != 0 && msg == (int)_wmTaskbarCreated)
            {
                // el Explorador se reinició: el ícono hay que volver a agregarlo
                Add();
            }
            else if (msg == WM_APP_TRAY)
            {
                int ev = (int)(lParam.ToInt64() & 0xFFFF);
                if (ev == WM_LBUTTONUP || ev == WM_RBUTTONUP || ev == WM_CONTEXTMENU)
                {
                    handled = true;
                    ShowMenu();
                }
            }
            return IntPtr.Zero;
        }

        // ---------- menú ----------

        private static void ShowMenu()
        {
            if (_menuOpen) return;
            _menuOpen = true;
            try
            {
                // Un Window oculto sirve de ancla para el menú (un ContextMenu necesita un elemento visible).
                var host = new Window
                {
                    Width = 1, Height = 1, Left = 0, Top = 0,
                    WindowStyle = WindowStyle.None, ShowInTaskbar = false, Opacity = 0,
                    Topmost = true, ResizeMode = ResizeMode.NoResize
                };
                var anchor = new Border { Width = 1, Height = 1 };
                host.Content = anchor;
                host.Show();
                Win32.SetForegroundWindow(new WindowInteropHelper(host).Handle);

                var s = SettingsStore.Current;
                var cm = new ContextMenu { PlacementTarget = anchor, Placement = PlacementMode.MousePoint };
                cm.Items.Add(Item("Abrir Preferencias", () => App.OpenSettings()));
                cm.Items.Add(Item("Bandeja", () => ShelfWindow.Toggle())); // 1.9.82
                cm.Items.Add(Item("Letras", () => LyricsWindow.Toggle())); // 1.9.84
                cm.Items.Add(Item("Notch", () => NotchWindow.Toggle())); // 1.9.90

                var start = new MenuItem { Header = "Iniciar con Windows", IsCheckable = true, IsChecked = s.StartWithWindows };
                start.Click += (_, _) =>
                {
                    s.StartWithWindows = !s.StartWithWindows;
                    SettingsStore.Save();
                    SystemInfo.SetStartWithWindows(s.StartWithWindows);
                };
                cm.Items.Add(start);

                cm.Items.Add(new Separator());
                cm.Items.Add(BuildRegistryMenu());

                cm.Items.Add(new Separator());
                cm.Items.Add(Item("Salir de McBar", () =>
                {
                    if (McDialog.Confirm("¿Salir de McBar?", "Se va a volver a mostrar la barra de tareas de Windows.", "Salir")) App.Quit();
                }));

                cm.Closed += (_, _) => { host.Close(); _menuOpen = false; };
                cm.IsOpen = true;
            }
            catch (Exception ex)
            {
                _menuOpen = false;
                Log.Write("Ícono propio de la bandeja (menú): " + ex.Message);
            }
        }

        private static MenuItem Item(string header, Action act)
        {
            var mi = new MenuItem { Header = header };
            mi.Click += (_, _) => act();
            return mi;
        }

        /// <summary>1.9.81: apps que Windows recuerda como apps de bandeja (registro), con si están corriendo.</summary>
        private static MenuItem BuildRegistryMenu()
        {
            var root = new MenuItem { Header = "Apps de la bandeja" };
            var names = TrayHost.KnownTrayApps()
                .Where(n => !n.Equals("explorer.exe", StringComparison.OrdinalIgnoreCase))
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .Take(MaxRegistryApps)
                .ToList();
            if (names.Count == 0)
            {
                root.IsEnabled = false;
                return root;
            }
            int self = Environment.ProcessId;
            foreach (var exe in names)
            {
                var procs = ProcessesNamed(exe);
                var mine = procs.Where(p => p.Id != self).ToList();
                bool running = mine.Count > 0;
                var item = new MenuItem
                {
                    Header = Path.GetFileNameWithoutExtension(exe) + (running ? " (corriendo)" : " (cerrada)"),
                    IsEnabled = running
                };
                if (running)
                {
                    IntPtr main = mine.Select(p => p.MainWindowHandle).FirstOrDefault(h => h != IntPtr.Zero);
                    item.Click += (_, _) => { if (main != IntPtr.Zero) WindowOps.Activate(main); };
                }
                root.Items.Add(item);
                foreach (var p in procs) p.Dispose();
            }
            return root;
        }

        private static List<Process> ProcessesNamed(string exe)
        {
            try { return Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe)).ToList(); }
            catch { return new List<Process>(); }
        }
    }
}

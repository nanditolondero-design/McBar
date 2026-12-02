// McBar — Creado por Andrés Londero
// 1.9.95 (etapa 12, en prueba): la barra de menú del monitor principal se registra como AppBar de ManagedShell,
// que le pide a Windows el lugar arriba (SHAppBarMessage). Se activa con Settings.PrimaryManagedBar (apagado por defecto).
// Los demás monitores siguen con MenuBarWindow. Ver docs/ETAPAS.md (etapa 12).
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using ManagedShell;
using ManagedShell.AppBar;
using McBar.Core;
using McBar.Native;

namespace McBar.MenuBar
{
    /// <summary>Estado y ciclo de vida de la barra AppBar del monitor principal.</summary>
    internal static class PrimaryManagedBar
    {
        private static ShellManager? _shell;
        private static PrimaryManagedBarWindow? _bar;

        /// <summary>true si la barra de ManagedShell es la dueña del monitor indicado (ese monitor no usa WorkArea manual).</summary>
        public static bool Owns(string device) => _bar != null && _bar.Device == device;

        /// <summary>
        /// 1.9.101: true si la barra de ManagedShell está visible en el monitor principal y el área de trabajo pedida
        /// le quitaría su lugar de arriba (la pondría a 0). En ese caso WorkArea no la escribe: la reserva es de ManagedShell.
        /// </summary>
        public static bool WouldDropBarTop(PxRect r)
        {
            var bar = _bar;
            if (bar == null || !bar.IsVisible) return false;
            foreach (var m in Monitors.All())
            {
                if (m.Device != bar.Device) continue;
                int barPx = (int)Math.Round(MenuBarWindow.BarHeightDip * m.Scale);
                return r.Left < m.Bounds.Right && r.Right > m.Bounds.Left && r.Top < m.Bounds.Top + barPx;
            }
            return false;
        }

        /// <summary>Crea la barra en el monitor principal. Si visible es false, queda creada pero oculta.</summary>
        public static void Start(MonitorInfo monitor, bool visible)
        {
            Stop();
            CancelRelease(); // si se recrea la barra, no restablecer el área de trabajo: la reserva nueva la necesita
            Log.Write($"ManagedShell: barra AppBar en el principal ({monitor.Device}), visible={visible}");
            _shell ??= new ShellManager();
            _bar = new PrimaryManagedBarWindow(_shell, monitor);
            if (visible) _bar.Show();
            // 1.9.96: diagnóstico. Si la reserva funciona, el área de trabajo arranca en 28 px (alto de la barra).
            var check = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            check.Tick += (_, _) =>
            {
                check.Stop();
                Log.Write($"ManagedShell: área de trabajo arriba={SystemParameters.WorkArea.Top} (esperado 28 con la barra visible)");
            };
            check.Start();
        }

        /// <summary>Quita la barra y devuelve el lugar a Windows.</summary>
        public static void Stop()
        {
            bool hadBar = _bar != null;
            try { _bar?.Teardown(); } catch (Exception ex) { Log.Write("PrimaryManagedBar.Stop: " + ex.Message); }
            _bar = null;
            if (hadBar) ReleaseLater();
        }

        // 1.9.96: al quitar la barra, Windows puede tardar en soltar el lugar. Se restablece el área de trabajo
        // un poco después para que las ventanas vuelvan a ocupar toda la pantalla. Start lo cancela si se crea otra barra.
        private static System.Windows.Threading.DispatcherTimer? _release;

        private static void ReleaseLater()
        {
            _release?.Stop();
            _release = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _release.Tick += (_, _) =>
            {
                _release?.Stop();
                _release = null;
                try { WorkArea.Reset(); WorkArea.Refresh(); RefitMaximized(); Log.Write("ManagedShell: área de trabajo devuelta a la pantalla completa."); }
                catch (Exception ex) { Log.Write("ManagedShell: devolver área: " + ex.Message); }
            };
            _release.Start();
        }

        /// <summary>1.9.96: las ventanas ya maximizadas no se reacomodan solas al cambiar el área de trabajo.
        /// Se vuelven a maximizar para que ocupen el área nueva (con la barra, debajo de ella; sin barra, toda la pantalla).</summary>
        private static void RefitMaximized()
        {
            try
            {
                Win32.EnumWindows((h, _) =>
                {
                    // Restaurar y volver a maximizar: un SW_MAXIMIZE sobre una ventana ya maximizada puede no recalcular el área.
                    if (Win32.IsWindowVisible(h) && Win32.IsZoomed(h))
                    {
                        Win32.ShowWindow(h, Win32.SW_RESTORE);
                        Win32.ShowWindow(h, Win32.SW_MAXIMIZE);
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch (Exception ex) { Log.Write("ManagedShell: reacomodar maximizadas: " + ex.Message); }
        }

        private static void CancelRelease()
        {
            _release?.Stop();
            _release = null;
        }
    }

    /// <summary>Ventana AppBar (ManagedShell) con el mismo contenido que MenuBarWindow.</summary>
    internal sealed class PrimaryManagedBarWindow : AppBarWindow
    {
        private readonly MenuBarContent _content;
        private readonly Action _onTheme;
        private IntPtr _hwnd;

        public string Device { get; }

        public PrimaryManagedBarWindow(ShellManager shell, MonitorInfo monitor)
            : base(shell.AppBarManager, shell.ExplorerHelper, shell.FullScreenHelper,
                   AppBarScreen.FromPrimaryScreen(), ManagedShell.AppBar.AppBarEdge.Top, default(AppBarMode), MenuBarWindow.BarHeightDip)
        {
            Device = monitor.Device;
            Title = "McBar";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            ResizeMode = ResizeMode.NoResize;
            FontSize = 13;
            FontFamily = (FontFamily)FindResource("Mc.Font");

            _content = new MenuBarContent(monitor);
            _content.SetTwoRows(false);
            Content = new Border
            {
                Background = (Brush)FindResource("Mc.MenuBarBg"),
                Child = _content
            };

            SourceInitialized += (_, _) =>
            {
                _hwnd = new WindowInteropHelper(this).Handle;
                WindowOps.MakeToolNoActivate(this);
                ApplyBlur();
            };
            _onTheme = ApplyBlur;
            ThemeManager.ThemeChanged += _onTheme;
        }

        public void Teardown()
        {
            // 1.9.96: cada paso por separado. Si uno falla, los demás igual se ejecutan y queda registrado.
            try { ThemeManager.ThemeChanged -= _onTheme; } catch (Exception ex) { Log.Write("ManagedShell: tema: " + ex.Message); }
            try { _content.Teardown(); } catch (Exception ex) { Log.Write("ManagedShell: contenido: " + ex.Message); }
            try { Hide(); } catch (Exception ex) { Log.Write("ManagedShell: ocultar: " + ex.Message); }
            try { Close(); } catch (Exception ex) { Log.Write("ManagedShell: cerrar: " + ex.Message); }
            Log.Write($"ManagedShell: barra quitada (visible después de cerrar={IsVisible}).");
        }

        private void ApplyBlur()
        {
            if (_hwnd == IntPtr.Zero) return;
            // Mismo criterio que MenuBarWindow (1.9.56): con el tema Vidrio el tinte es oscuro.
            var tint = ThemeManager.IsGlass ? Color.FromArgb(0x66, 0x1E, 0x1E, 0x26) : ThemeManager.GetColor("Mc.BlurTint");
            WindowOps.EnableBlur(this, tint);
        }
    }
}

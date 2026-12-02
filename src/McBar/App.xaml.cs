// McBar — Creado por Andrés Londero
// Punto de entrada y coordinación.
// Arranca el seguimiento de ventanas, oculta la barra de Windows (si está activado), crea una barra de
// menú y un Dock por monitor, fija el área de trabajo de cada monitor, la bandeja propia, la animación
// de minimizar y el clima. Garantiza que todo vuelva a como estaba al salir, al cerrar sesión o ante un error.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using McBar.Core;
using McBar.Dock;
using McBar.MenuBar;
using McBar.Native;
using McBar.Panels;

namespace McBar
{
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private static DispatcherTimer? _trimTimer;
        private static DispatcherTimer? _weatherTimer;
        private static DispatcherTimer? _watchdog;
        private static DispatcherTimer? _workAreaDebounce;
        private static int _watchdogTicks;
        private static bool _cleanedUp;

        /// <summary>Escala de pantalla del sistema (1 = 100 %, 1.25 = 125 %...).</summary>
        public static double Scale { get; private set; } = 1.0;

        public static WindowTracker Tracker { get; private set; } = null!;
        internal static FullscreenWatcher? Fullscreen { get; private set; }
        internal static ShellHook? Hook { get; private set; }

        public static List<DockWindow> Docks { get; } = new List<DockWindow>();
        internal static List<Native.DropletWindow> Droplets { get; } = new List<Native.DropletWindow>(); // 1.9.74: modo gota
        public static List<MenuBarWindow> MenuBars { get; } = new List<MenuBarWindow>();
        internal static List<IslandWindow> Islands { get; } = new List<IslandWindow>();
        /// <summary>El Dock del monitor principal (para "Agregar al Dock" desde el Launchpad).</summary>
        public static DockWindow? Dock => Docks.FirstOrDefault(d => d.Monitor.Primary) ?? Docks.FirstOrDefault();

        public static WeatherData? LastWeather { get; private set; }
        /// <summary>Cambió la bandeja propia (íconos agregados, quitados o cambiados).</summary>
        public static event Action? TrayChanged;

        private static LaunchpadWindow? _launchpad;
        private static ControlCenterWindow? _controlCenter;
        private static WidgetsWindow? _widgets;
        private static SettingsWindow? _settings;
        private static string _lastLayoutKey = "";
        private static bool _lastHideTaskbar, _lastStartWithWindows, _lastAnimate, _lastOwnTray;
        private static string _lastIslandKey = "";

        private static string IslandKey(AppSettings s) => $"{s.IslandMedia}{s.IslandVolume}{s.IslandBattery}{s.IslandNotifications}";

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            SettingsStore.Load();
            // 1.9.62: dibujo por software (opcional): evita los errores de composición gráfica de algunos drivers
            if (SettingsStore.Current.SoftwareRender)
            {
                try { System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly; Log.Write("Dibujo por software activado."); }
                catch (Exception ex) { Log.Write("Dibujo por software: " + ex.Message); }
            }
            // 1.9.54: modo seguro: arranca solo con lo básico (Dock, barra y bandeja), sin teclas globales, widgets, lupa,
            // modo noche ni íconos descargados. Se activa con --seguro, manteniendo Mayús al abrir, o tras 3 errores seguidos.
            SafeMode = e.Args.Any(a => a.Equals("--seguro", StringComparison.OrdinalIgnoreCase))
                       || (Win32.GetAsyncKeyState(0x10 /*VK_SHIFT*/) & 0x8000) != 0
                       || Recovery.TooManyRecentCrashes(Recovery.RecentCrashTimes(), DateTime.Now);
            if (SafeMode) Log.Write("Modo seguro: McBar arranca solo con lo básico (sin teclas globales, widgets, modo noche ni íconos descargados).");

            // 1.9.28: "McBar.exe --trayhelper <pid>": copia abierta como administrador que solo reenvía clics del
            // área de notificaciones a los programas que corren como administrador. No muestra ventanas.
            int thIdx = Array.FindIndex(e.Args, a => a.Equals("--trayhelper", StringComparison.OrdinalIgnoreCase));
            if (thIdx >= 0)
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                int pid = 0;
                if (thIdx + 1 < e.Args.Length) int.TryParse(e.Args[thIdx + 1], out pid);
                TrayHelper.RunServer(pid);
                return;
            }

            // 1.9.29: modos elevados que registran/sacan la tarea programada del ayudante (piden permiso una vez).
            // Los lanza McBar (normal) con "Ejecutar como administrador"; hacen su trabajo y salen enseguida.
            if (e.Args.Any(a => a.Equals("--installtask", StringComparison.OrdinalIgnoreCase)))
            {
                TrayHelper.InstallTask();
                Shutdown();
                return;
            }
            if (e.Args.Any(a => a.Equals("--uninstalltask", StringComparison.OrdinalIgnoreCase)))
            {
                TrayHelper.UninstallTask();
                Shutdown();
                return;
            }

            // "McBar.exe --restaurar": devuelve la barra de Windows (y el área de trabajo) a como estaba y sale.
            if (e.Args.Any(a => a.Equals("--restaurar", StringComparison.OrdinalIgnoreCase)))
            {
                WorkArea.Reset();
                Taskbar.Restore();
                ShellHook.RestoreAnimation();
                Shutdown();
                return;
            }

            // 0.5.0: desinstalar (lo llama Windows desde "Aplicaciones instaladas")
            if (e.Args.Any(a => a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase)))
            {
                ThemeManager.Apply();
                if (McDialog.Confirm("¿Desinstalar McBar?",
                        "Se va a devolver la barra de Windows tal como estaba y se va a borrar McBar de esta PC. Tus ajustes quedan guardados por si lo volvés a instalar.",
                        "Desinstalar", danger: true))
                {
                    Installer.CloseOtherInstances();
                    try { WorkArea.Reset(); } catch { }
                    try { Taskbar.Restore(); } catch { }
                    try { ShellHook.RestoreAnimation(); } catch { }
                    Installer.Uninstall();
                    McDialog.Info("McBar se desinstaló", "La barra de Windows volvió a la normalidad. ¡Gracias por usar McBar!");
                }
                Shutdown();
                return;
            }

            // 0.5.0: McBar.exe es su propio instalador. Si se abre desde fuera de la carpeta instalada, ofrece
            // instalar (o actualizar). "Probar sin instalar" recuerda esa ruta y no vuelve a preguntar.
            bool portable = e.Args.Any(a => a.Equals("--portable", StringComparison.OrdinalIgnoreCase))
                            || e.Args.Any(a => a.Equals("--reinicio", StringComparison.OrdinalIgnoreCase))
                            || (string.Equals(SettingsStore.Current.PortablePath, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase)
                                && SettingsStore.Current.PortableVersion == Installer.CurrentVersion.ToString(3)); // 1.3.1: una versión nueva vuelve a mostrar el instalador
            if (!Edition.IsStore && !portable && !Installer.IsRunningInstalled && !System.Diagnostics.Debugger.IsAttached) // 1.9.2: la Store instala sola
            {
                var decision = Installer.Decide(Installer.CurrentVersion, Installer.InstalledVersion());
                if (decision == "launchInstalled") { Installer.LaunchInstalled(); Shutdown(); return; }
                ThemeManager.Apply();
                var setup = new InstallerWindow(decision == "update");
                setup.ShowDialog();
                if (setup.Result == "installed") { Installer.LaunchInstalled(); Shutdown(); return; }
                if (setup.Result != "portable") { Shutdown(); return; }
                SettingsStore.Current.PortablePath = Environment.ProcessPath ?? "";
                SettingsStore.Current.PortableVersion = Installer.CurrentVersion.ToString(3);
                SettingsStore.Save();
            }

            _mutex = new Mutex(true, "McBar.InstanciaUnica", out bool created);
            if (!created && e.Args.Any(a => a.Equals("--reinicio", StringComparison.OrdinalIgnoreCase)))
            {
                // 1.3.1: la copia anterior se trabó y se está cerrando: esperar que suelte el candado
                try { created = _mutex.WaitOne(TimeSpan.FromSeconds(15)); }
                catch (AbandonedMutexException) { created = true; }
            }
            if (!created) { Shutdown(); return; }

            DispatcherUnhandledException += (_, a) =>
            {
                // 1.9.47: si Windows se queda sin memoria de composición gráfica (OutOfMemory dentro de WPF/DUCE) la
                // interfaz no se recupera sola y repetía el error decenas de veces: se anota una vez y McBar se reinicia.
                if (a.Exception is OutOfMemoryException && (a.Exception.StackTrace ?? "").Contains("DUCE"))
                {
                    if (++_compositionErrors == 1) Log.Write("Error: Windows se quedó sin memoria de composición gráfica; McBar se reinicia. " + a.Exception.Message);
                    a.Handled = true;
                    if (_compositionErrors >= 4) HangWatch.RestartNow();
                    return;
                }
                // 1.9.49: el mismo error repetido (por ejemplo desde un cuadro de animación) se anota las primeras 3 veces y
                // después un resumen cada 200: antes un solo fallo llenaba el registro y lo hacía más lento.
                string errKey = a.Exception.GetType().Name + "|" + (a.Exception.StackTrace ?? "").Split('\n').FirstOrDefault();
                if (errKey == _lastErrorKey) _sameErrors++; else { _lastErrorKey = errKey; _sameErrors = 1; }
                if (_sameErrors <= 3) Log.Write("Error: " + a.Exception);
                else if (_sameErrors % 200 == 0) Log.Write($"Error repetido {_sameErrors} veces: {a.Exception.GetType().Name}: {a.Exception.Message}");
                a.Handled = true; // seguir funcionando ante errores menores
            };
            AppDomain.CurrentDomain.UnhandledException += (_, a) =>
            {
                // 0.9.0: informe + devolver todo a la normalidad; Windows lo vuelve a abrir (Recovery.Register)
                Log.Write("Error fatal: " + a.ExceptionObject);
                Recovery.SaveReport(a.ExceptionObject);
                SafeCleanup();
            };
            System.Threading.Tasks.TaskScheduler.UnobservedTaskException += (_, a) =>
            {
                Log.Write("Error en segundo plano: " + a.Exception);
                a.SetObserved();
            };
            Recovery.Register();
            // 0.5.0 (arranque sin parpadeo): al apagar o cerrar sesión la barra de Windows queda oculta si McBar
            // arranca con Windows, así al volver a entrar no aparece antes de que McBar abra.
            Microsoft.Win32.SystemEvents.SessionEnding += (_, _) =>
                SafeCleanup(keepTaskbarHidden: SettingsStore.Current.StartWithWindows && SettingsStore.Current.HideWindowsTaskbar);

            // 1.9.1: esconder la barra de Windows lo ANTES posible (antes se esperaba a armar el tema y el
            // seguimiento de ventanas, y la barra se llegaba a ver unos segundos al iniciar Windows)
            if (SettingsStore.Current.HideWindowsTaskbar) { try { Taskbar.Hide(); } catch { } }
            // 1.9.1: también el aviso de cierre de sesión de WPF (además del de SystemEvents, más abajo), por si uno no llega
            SessionEnding += (_, _) => SafeCleanup(keepTaskbarHidden: SettingsStore.Current.StartWithWindows && SettingsStore.Current.HideWindowsTaskbar);

            Scale = Win32.SystemScale();
            var s = SettingsStore.Current;
            if (!s.FirstRunDone)
            {
                s.Pinned = DefaultPins();
                s.FirstRunDone = true;
                SettingsStore.Save();
            }

            ThemeManager.Start();
            StartGlassReactive(); // 1.9.87
            StartTrashDrop(); // 1.9.90
            Tracker = new WindowTracker();
            Fullscreen = new FullscreenWatcher();
            Fullscreen.Changed += ApplyFullscreen;
            Tracker.ShellWindowShown += _ => { Taskbar.EnforceBurst(); TrayHost.Current?.Raise(); };
            Tracker.ForegroundChanged += hwnd =>
            {
                if (Taskbar.TemporarilyShown && !Taskbar.IsShellTrayClass(WindowOps.GetClass(hwnd))) Taskbar.EndTemporary();
                PopupGuard.OnForeground(hwnd);
                Fullscreen?.OnForeground(hwnd);
            };
            Tracker.Start();
            Tracker.Minimized += _ => FocusDesktopIfNoApp(); // 1.8.1

            if (s.HideWindowsTaskbar) Taskbar.Hide();
            else if (s.TaskbarModified) Taskbar.Restore(); // quedó modificada de una sesión anterior
            if (s.StartWithWindows) SystemInfo.SetStartWithWindows(true);
            SystemInfo.SetFastStartup(s.StartWithWindows && s.FastStartup); // 1.9.1
            if (s.UseOwnTray) StartTray();

            BuildMonitors();

            Hook = new ShellHook { MinRectProvider = MinRectFor };
            Hook.TaskbarCreated += OnExplorerRestarted;
            // Esperar un poco antes de revisar (el Explorador suele mandar varios avisos seguidos).
            _workAreaDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1500) };
            _workAreaDebounce.Tick += (_, _) => { _workAreaDebounce!.Stop(); WorkArea.Verify(); MaximizedFit.EnsureTopReserved(); };
            // 1.9.104: los avisos que McBar manda al escritorio no se reaccionan (ver WorkArea.IsAnnouncing)
            Hook.WorkAreaChanged += () => { if (WorkArea.IsAnnouncing) return; _workAreaDebounce.Stop(); _workAreaDebounce.Start(); };
            // 1.9.8: al arrancar el Explorador devuelve el monitor entero mientras esconde su barra; se vuelve a
            // poner el área avisando a todos (ventanas e íconos del escritorio) a los 3 y a los 10 segundos.
            foreach (var secs in new[] { 3, 10 })
            {
                var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(secs) };
                t.Tick += (_, _) => { t.Stop(); WorkArea.Refresh(); if (MenuBars.Count > 0) DesktopIcons.FitBelowTopBar(); };
                t.Start();
            }
            if (s.AnimateWindows) ShellHook.EnsureAnimationOn();

            _lastHideTaskbar = s.HideWindowsTaskbar;
            _lastStartWithWindows = s.StartWithWindows;
            _lastAnimate = s.AnimateWindows;
            _lastOwnTray = s.UseOwnTray;
            _lastIslandKey = IslandKey(s);
            SettingsStore.Changed += OnSettingsChanged;
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += (_, _) => Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                Scale = Win32.SystemScale();
                BuildMonitors();
                // Al enchufar/desenchufar un monitor, Windows a veces termina de acomodarse un poco después: revisar de nuevo.
                var again = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
                again.Tick += (_, _) => { again.Stop(); Scale = Win32.SystemScale(); BuildMonitors(); AutoProfileForMonitors(); };
                again.Start();
            }));

            if (s.OwnNotifications) NotificationCenter.Start();
            if (s.NeedsKeyboardHook && !SafeMode) KeyboardHook.Start();
            StartWeather();
            StartHealth();
            if (!SafeMode) { HotCorners.Apply(); StartDesktopWidgets(); }
            StartReminders();
            if (!SafeMode) LiveStatus.Start(); // 1.2.0: temporizador, cronómetro, micrófono/cámara y descargas
            if (!SafeMode) { StartPersonalization(); StartMacIcons(); } // 1.3.0 / 1.4.0
            StartWatchdog();
            // 1.9.70: cuando se pierde el lugar de la barra de arriba, re-afirmar su AppBar (lo nativo) en vez de pelear a mano.
            WorkArea.ReassertBar = dev => { try { MenuBars.Find(x => x.Monitor.Device == dev)?.ForceReserve(); } catch { } };
            HangWatch.Start(Dispatcher); // 1.3.1: si la interfaz se traba, lo anota y McBar se reinicia solo
            if (!SafeMode) NightShift.Start(); // 1.9.23: Modo noche
            UpdateCheck.Start(); // 1.9.55
            AutoProfileForMonitors();
            ScheduleTrim(6);
        }

        /// <summary>1.9.54: arranque con lo mínimo (ver OnStartup).</summary>
        public static bool SafeMode { get; private set; }
        private static int _compositionErrors, _sameErrors;
        private static string _lastErrorKey = "";

        protected override void OnExit(ExitEventArgs e)
        {
            SafeCleanup();
            base.OnExit(e);
        }

        internal static List<PinnedApp> DefaultPins()
        {
            var list = new List<PinnedApp>
            {
                new PinnedApp { Name = "Launchpad", Target = AppIdentity.Launchpad },
                new PinnedApp { Name = "Explorador", Target = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe") }
            };
            // 1.9.12: se respeta lo que el usuario ya tenía fijado en la barra de Windows, en el orden en que se fijaron.
            // Solo si no tiene nada fijado se ponen las apps de ejemplo de abajo.
            var mine = Installer.TaskbarPins();
            if (mine.Count > 0)
            {
                foreach (var p in mine)
                    if (!list.Any(x => string.Equals(x.Name, p.Name, StringComparison.OrdinalIgnoreCase))) list.Add(p);
                return list;
            }
            void AddIfExists(string name, params string[] paths)
            {
                foreach (var p in paths)
                    if (File.Exists(p)) { list.Add(new PinnedApp { Name = name, Target = p }); return; }
            }
            var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            AddIfExists("Microsoft Edge", Path.Combine(pf86, @"Microsoft\Edge\Application\msedge.exe"), Path.Combine(pf, @"Microsoft\Edge\Application\msedge.exe"));
            AddIfExists("Google Chrome", Path.Combine(pf, @"Google\Chrome\Application\chrome.exe"), Path.Combine(pf86, @"Google\Chrome\Application\chrome.exe"), Path.Combine(local, @"Google\Chrome\Application\chrome.exe"));
            list.Add(new PinnedApp { Name = "Calculadora", Target = AppIdentity.AppsFolderPrefix + "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App" });
            list.Add(new PinnedApp { Name = "Configuración", Target = AppIdentity.AppsFolderPrefix + "windows.immersivecontrolpanel_cw5n1h2txyewy!microsoft.windows.immersivecontrolpanel" });
            return list;
        }

        // ================== Monitores ==================

        /// <summary>Crea (o vuelve a crear) una barra de menú y un Dock por monitor, según los ajustes.</summary>
        /// <summary>1.9.74: fuerza reconstruir barras/isla/Dock/gotas (por ejemplo al prender/apagar el modo gota).</summary>
        public static void RebuildLayout() { _lastLayoutKey = ""; BuildMonitors(); }

        // 1.9.90: ventana arrastrada a la papelera del Dock (se minimiza con efecto genio).
        private static McBar.Native.WindowTrashWatcher? _trashDrop;

        private static void StartTrashDrop()
        {
            _trashDrop?.Dispose();
            _trashDrop = new McBar.Native.WindowTrashWatcher(() => Dock?.TrashScreenRect());
            _trashDrop.Start();
        }

        // 1.9.87: vidrio reactivo. Mide la franja justo debajo del área de trabajo (donde está el fondo de la barra).
        private static McBar.Native.GlassSampler? _glassSampler;

        private static void StartGlassReactive()
        {
            if (!SettingsStore.Current.GlassReactive) return;
            _glassSampler?.Dispose();
            _glassSampler = new McBar.Native.GlassSampler(GlassRegion);
            _glassSampler.Changed += light => ThemeManager.SetGlassLight(!light);
            _glassSampler.Start();
        }

        /// <summary>Franja de 32 px debajo del área de trabajo del monitor principal. Null si el tema no es Vidrio (no se captura nada).</summary>
        private static Win32.RECT? GlassRegion()
        {
            if (!ThemeManager.IsGlass) return null;
            var m = Monitors.All().FirstOrDefault(x => x.Primary);
            if (m == null) return null;
            var w = m.Work;
            return new Win32.RECT { left = w.Left, top = w.Top, right = w.Right, bottom = Math.Min(w.Bottom, w.Top + 32) };
        }

        private static void BuildMonitors()
        {
            var s = SettingsStore.Current;
            var monitors = Monitors.All();
            if (monitors.Count == 0) return;
            string key = string.Join(";", monitors.Select(m => m.Device + "@" + m.Bounds + "x" + m.Scale)) +
                         $"|{s.ShowMenuBar}|{s.MenuBarOnAllMonitors}|{s.DockOnAllMonitors}|{s.TopBarMode}|{s.FastWindows}|{s.PrimaryManagedBar}|{Scale}";
            if (key == _lastLayoutKey && Docks.Count > 0) { UpdateWorkAreas(); return; }
            _lastLayoutKey = key;

            foreach (var dp in Droplets) { try { dp.Teardown(); } catch { } } // 1.9.74
            Droplets.Clear();
            foreach (var d in Docks) { try { d.Teardown(); d.Close(); } catch { } }
            foreach (var mb in MenuBars) { try { mb.Teardown(); mb.Close(); } catch { } }
            PrimaryManagedBar.Stop(); // 1.9.95: la AppBar de ManagedShell (si estaba activa) se rehace abajo
            foreach (var isl in Islands) { try { isl.Teardown(); isl.Close(); } catch { } }
            Docks.Clear();
            MenuBars.Clear();
            Islands.Clear();
            bool island = s.IsIslandLike;
            if (island && s.ShowMenuBar) ActivityHub.Start(); else ActivityHub.Stop();
            WorkArea.Reset();

            foreach (var m in monitors)
            {
                bool primary = m.Primary || m == monitors[0];
                if (primary || s.MenuBarOnAllMonitors)
                {
                    if (island)
                    {
                        var isl = new IslandWindow(m);
                        Islands.Add(isl);
                        isl.SetVisible(s.ShowMenuBar);
                    }
                    else if (s.IsDockOnly)
                    {
                        // 1.9.103: Solo Dock: no hay barra de menú. El estado va dentro del Dock del monitor principal.
                    }
                    else if (primary && s.PrimaryManagedBar)
                    {
                        // 1.9.95 (prueba): el principal lo reserva ManagedShell; no entra en MenuBars
                        PrimaryManagedBar.Start(m, s.ShowMenuBar);
                    }
                    else
                    {
                        var mb = new MenuBarWindow(m);
                        MenuBars.Add(mb);
                        mb.SetVisible(s.ShowMenuBar);
                    }
                }
                if (primary || s.DockOnAllMonitors)
                {
                    var d = new DockWindow(m);
                    Docks.Add(d);
                    d.Show();
                }
            }
            ApplyDroplets(monitors); // 1.9.74: modo gota
            UpdateWorkAreas();
            ApplyFullscreen();
        }

        /// <summary>Reserva en cada monitor solo lo que ocupan nuestra barra y nuestro Dock.</summary>
        public static void UpdateWorkAreas()
        {
            var before = new Dictionary<string, PxRect>();
            foreach (var m in Monitors.All())
            {
                if (PrimaryManagedBar.Owns(m.Device)) continue; // 1.9.95: ese monitor lo reserva ManagedShell, no el WorkArea manual
                before[m.Device] = m.Work;
                var mb = MenuBars.FirstOrDefault(x => x.Monitor.Device == m.Device);
                var isl = Islands.FirstOrDefault(x => x.Monitor.Device == m.Device);
                var d = Docks.FirstOrDefault(x => x.Monitor.Device == m.Device);
                int top = mb?.ReservePx ?? isl?.ReservePx ?? 0;
                if (!WorkArea.Set(m, top, d?.ReservePx ?? 0)) before.Remove(m.Device);
            }
            // 1.9.6/1.9.8: acomoda las maximizadas que no se enteran del cambio (Explorador y otras)
            if (before.Count > 0) MaximizedFit.Schedule(before);
        }

        private static void ApplyFullscreen()
        {
            var fs = Fullscreen?.FullscreenMonitors ?? new HashSet<string>();
            foreach (var d in Docks) d.SetFullscreen(fs.Contains(d.Monitor.Device));
            foreach (var mb in MenuBars) mb.SetFullscreen(fs.Contains(mb.Monitor.Device));
            // 1.6.1: la isla también se esconde (dejando la manijita) con una ventana maximizada, si se eligió
            var max = Fullscreen?.MaximizedMonitors ?? new HashSet<string>();
            bool hideMax = SettingsStore.Current.IslandHideOnMaximized;
            foreach (var isl in Islands)
            {
                bool lpHere = _launchpadMonitor == isl.Monitor.Device; // 1.6.2: con el Launchpad abierto la isla se ve
                isl.SetFullscreen(!lpHere && (fs.Contains(isl.Monitor.Device) || (hideMax && max.Contains(isl.Monitor.Device))));
            }
            // 1.8.9: el Dock también se esconde con una ventana maximizada (vuelve con el mouse abajo)
            bool changed = false;
            foreach (var d in Docks) changed |= d.SetMaximized(max.Contains(d.Monitor.Device));
            if (changed) UpdateWorkAreas(); // deja (o vuelve a reservar) el lugar del Dock (y acomoda las maximizadas)
        }

        /// <summary>
        /// 1.3.1: acomoda una ventana de McBar (Preferencias) para que la isla o la barra no le tapen la parte
        /// de arriba: la baja debajo de la barra y, si no entra, la achica.
        /// </summary>
        public static void KeepBelowTopBar(Window w)
        {
            try
            {
                // 1.5.0: todo en píxeles del monitor donde está la ventana (cada monitor puede tener otra escala)
                var h = new System.Windows.Interop.WindowInteropHelper(w).Handle;
                if (h == IntPtr.Zero || !Win32.GetWindowRect(h, out var r)) return;
                var m = Monitors.FromWindow(h) ?? MonitorOrPrimary(null);
                double sc = m.Scale;
                int topPx = m.Bounds.Top + (int)Math.Round((TopInsetDip(m) - m.Bounds.Top / sc) * sc);
                int bottomPx = m.Work.Bottom - (int)Math.Round(8 * sc);
                int minH = (int)Math.Round(w.MinHeight * sc);
                if (bottomPx - topPx < minH) return;
                int top = Math.Max(r.top, topPx), height = r.bottom - r.top;
                if (top + height > bottomPx) height = Math.Max(minH, bottomPx - top);
                if (top + height > bottomPx) top = Math.Max(topPx, bottomPx - height);
                if (top != r.top || height != r.bottom - r.top)
                    Win32.SetWindowPos(h, IntPtr.Zero, r.left, top, r.right - r.left, height, 0x0004 | 0x0010);
            }
            catch (Exception ex) { Log.Write("KeepBelowTopBar: " + ex.Message); }
        }

        /// <summary>Dónde empiezan los paneles (Centro de control, Widgets) debajo de la barra o la isla, en unidades WPF.</summary>
        public static double TopInsetDip(MonitorInfo m)
        {
            var s = SettingsStore.Current;
            double top = m.Bounds.Top / m.Scale;
            if (!s.ShowMenuBar) return top + 8;
            return top + (s.IsIslandLike ? IslandWindow.TopGapFor(s) + IslandWindow.CompactHeightFor(s) + 8 : MenuBarWindow.BarHeightDip + 6);
        }

        /// <summary>Datos frescos del monitor (el área de trabajo puede haber cambiado desde que se guardó).</summary>
        internal static MonitorInfo MonitorOrPrimary(MonitorInfo? m)
        {
            if (m != null) return Monitors.Get(m.Handle) ?? m;
            return Monitors.All().FirstOrDefault(x => x.Primary) ?? Monitors.All().First();
        }

        /// <summary>Monitor donde está trabajando el usuario (el de la ventana con foco), para mostrar ahí los avisos de la isla.</summary>
        public static string ActiveMonitorDevice()
        {
            var fg = Win32.GetForegroundWindow();
            var m = fg != IntPtr.Zero ? Monitors.FromWindow(fg) : null;
            return m?.Device ?? Monitors.All().FirstOrDefault(x => x.Primary)?.Device ?? "";
        }

        /// <summary>Hacia dónde se achica una ventana al minimizarla: su ícono en el Dock de su monitor.</summary>
        private static PxRect? MinRectFor(IntPtr hwnd)
        {
            var m = Monitors.FromWindow(hwnd);
            var first = Docks.FirstOrDefault(d => m != null && d.Monitor.Device == m.Device);
            var r = first?.IconRectFor(hwnd);
            if (r != null) return r;
            foreach (var d in Docks)
            {
                r = d.IconRectFor(hwnd);
                if (r != null) return r;
            }
            return null;
        }

        // ================== Bandeja propia ==================

        private static void StartTray()
        {
            var host = TrayHost.Start();
            if (host == null) return;
            // 1.9.29: si el ayudante para apps-administrador está activado, dejamos la tubería lista desde el arranque
            // para que la copia elevada (la que lanza la tarea programada al iniciar sesión) se pueda conectar.
            // 1.9.59: el ayudante de administrador se apaga una sola vez (se puede volver a activar en Ajustes).
            if (!SettingsStore.Current.TrayHelperOffDone)
            {
                var cur = SettingsStore.Current;
                cur.TrayHelperOffDone = true;
                if (cur.TrayAdminHelper)
                {
                    cur.TrayAdminHelper = false;
                    try { TrayHelper.Disable(); } catch { } // saca la tarea programada (pide permiso una vez)
                }
                SettingsStore.Save();
            }
            if (SettingsStore.Current.TrayAdminHelper) TrayHelper.StartServer();
            host.Changed += () => TrayChanged?.Invoke();
            host.IconRectProvider = ic =>
            {
                foreach (var mb in MenuBars)
                {
                    var r = mb.TrayIconRect(ic);
                    if (r != null) return r;
                }
                foreach (var isl in Islands)
                {
                    var r = isl.TrayIconRect(ic);
                    if (r != null) return r;
                }
                return null;
            };
            TrayChanged?.Invoke();
        }

        private static void StopTray()
        {
            TrayHost.Current?.Dispose();
            TrayChanged?.Invoke();
        }

        // ================== Vigilante ==================

        /// <summary>
        /// Revisión liviana cada 0,7 s (unas pocas consultas a Windows, nada de dibujar):
        /// - la barra de Windows no debe aparecer (algunas apps la hacen asomar al parpadear),
        /// - la bandeja propia tiene que seguir siendo la primera,
        /// - pantalla completa,
        /// - el área de trabajo sigue como la dejamos (cada ~5 s).
        /// </summary>
        // ================== Estabilidad (0.9.0) ==================

        private static DispatcherTimer? _health;

        /// <summary>Anota el consumo cada 10 minutos y avisa si McBar se había cerrado por un error.</summary>
        private static void StartHealth()
        {
            Diagnostics.Sample(); // primera medición (para calcular el % de procesador después)
            var report = Recovery.RecentReport();
            if (report != null)
                NotificationCenter.Add(new NotificationInfo
                {
                    App = "McBar",
                    Title = "McBar se cerró por un error y se volvió a abrir",
                    Body = "El detalle quedó en " + report
                });
            _health = new DispatcherTimer { Interval = TimeSpan.FromMinutes(10) };
            _health.Tick += (_, _) => Log.Write("Consumo: " + Diagnostics.Sample().Format());
            _health.Start();
        }

        private static void StartWatchdog()
        {
            _watchdog = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(700) };
            _watchdog.Tick += (_, _) =>
            {
                try
                {
                    var s = SettingsStore.Current;
                    // 1.9.67: cada paso deja su "miga de pan"; si la interfaz se traba en uno, el informe lo nombra.
                    if (s.HideWindowsTaskbar) { HangWatch.Mark("Taskbar.Enforce"); Taskbar.Enforce(); }
                    HangWatch.Mark("TrayHost.EnsureFirst"); TrayHost.Current?.EnsureFirst();
                    if (_watchdogTicks % 2 == 0) { HangWatch.Mark("Fullscreen.Check"); Fullscreen?.Check(); } // 1.9.49: red de seguridad (~1,4 s)
                    if (++_watchdogTicks % 14 == 0) { HangWatch.Mark("WorkArea.Verify"); WorkArea.Verify(); } // cada ~10 s
                    // 1.9.32: importar de la bandeja real los íconos que no se re-registran (NVIDIA, Defender, etc.)
                    if (_watchdogTicks % 14 == 7) { HangWatch.Mark("Tray.ImportExisting"); TrayHost.Current?.ImportExisting(); } // cada ~10 s, desfasado
                    if (_watchdogTicks % 7 == 3) { HangWatch.Mark("Tray.AnnounceMissing"); TrayHost.Current?.AnnounceMissing(); } // ~5 s
                    if (MenuBars.Count > 0) { HangWatch.Mark("MaximizedFit.EnsureTopReserved"); MaximizedFit.EnsureTopReserved(); } // ~0,7 s
                    if (_watchdogTicks % 4 == 0) { HangWatch.Mark("KeepBarsOnTop"); KeepBarsOnTop(); }
                    // 1.9.93: ya no se bajan los íconos del escritorio cada 10 s. El Explorador los vuelve a subir y se armaba un bucle (log: "2 bajados 26 px" sin parar). Ahora se hace solo después de un cambio del área de trabajo.
                    if (_watchdogTicks % 5 == 1 && MenuBars.Count > 0) { HangWatch.Mark("MaximizedFit.Sweep"); MaximizedFit.Sweep(); } // ~3,5 s
                    if (_watchdogTicks % 3 == 0) { HangWatch.Mark("RefreshTrashIfChanged"); foreach (var d in Docks) d.RefreshTrashIfChanged(); } // ~2 s
                    // Con "apps por monitor": si una ventana se pasó a otro monitor, actualizar los Docks.
                    if (s.DockAppsPerMonitor && Docks.Count > 1 && _watchdogTicks % 3 == 0) { HangWatch.Mark("Dock.Resync"); foreach (var d in Docks) d.Resync(); }
                }
                catch (Exception ex) { Log.Write("Vigilante: " + ex.Message); }
                finally { HangWatch.Mark(null); }
            };
            _watchdog.Start();
        }

        // ================== Estilo Gota (1.9.77) ==================

        /// <summary>Crea (o saca) las gotas de los bordes. En el estilo Gota la isla y el Dock del monitor principal quedan
        /// escondidos; cada gota los muestra al tocarla y los vuelve a esconder cuando el mouse se va.</summary>
        private static void ApplyDroplets(List<MonitorInfo> monitors)
        {
            foreach (var dp in Droplets) { try { dp.Teardown(); } catch { } }
            Droplets.Clear();
            foreach (var dk in Docks) dk.SetDropletHidden(false);
            if (!SettingsStore.Current.IsDroplet || monitors.Count == 0) return;
            var m = monitors.FirstOrDefault(x => x.Primary) ?? monitors[0];
            var isl = Islands.FirstOrDefault(x => x.Monitor.Device == m.Device);
            var dock = Docks.FirstOrDefault(x => x.Monitor.Device == m.Device);
            try
            {
                if (isl != null)
                {
                    isl.SetVisible(false);
                    var top = new Native.DropletWindow(m, true, isl, () => isl.PanelRectPx(),
                        () =>
                        {
                            isl.SetVisible(true);
                            isl.Dispatcher.BeginInvoke(new Action(isl.ExpandNow), DispatcherPriority.Loaded);
                        },
                        () => isl.SetVisible(false));
                    top.Show(); Droplets.Add(top);
                }
                if (dock != null)
                {
                    dock.SetDropletHidden(true);
                    var bot = new Native.DropletWindow(m, false, dock, () => dock.PanelRectPx(),
                        () => dock.SetDropletHidden(false),
                        () => dock.SetDropletHidden(true));
                    bot.Show(); Droplets.Add(bot);
                }
            }
            catch (Exception ex) { Log.Write("Estilo Gota: " + ex.Message); }
        }

        /// <summary>Vuelve a poner arriba de todo la barra/isla y el Dock (por si otra ventana "siempre visible" los tapó).</summary>
        private static void KeepBarsOnTop()
        {
            const uint flags = Win32.SWP_NOMOVE | Win32.SWP_NOSIZE | Win32.SWP_NOACTIVATE;
            if (PopupGuard.AnyOpen) return; // 1.3.1: con un menú abierto, no subir la isla por encima de él
            if (Screenshots.Busy) return;   // 1.8.0: eligiendo la zona de una captura
            // 1.6.2: también con el Launchpad abierto (Dock e isla quedan encima de él, como en macOS)
            // 1.9.53: solo se vuelve a subir la que de verdad quedó tapada (arriba de ella hay una ventana que no es de
            // McBar); antes se reordenaban las tres cada ~3 s aunque ya estuvieran arriba de todo.
            var mine = new List<IntPtr>();
            foreach (Window w in MenuBars.Cast<Window>().Concat(Islands).Concat(Docks))
            {
                if (!w.IsVisible) continue;
                var h = new System.Windows.Interop.WindowInteropHelper(w).Handle;
                if (h != IntPtr.Zero) mine.Add(h);
            }
            foreach (var h in mine)
            {
                var above = Win32.GetWindow(h, Win32.GW_HWNDPREV);
                while (above != IntPtr.Zero && mine.Contains(above)) above = Win32.GetWindow(above, Win32.GW_HWNDPREV);
                if (above == IntPtr.Zero) continue; // ya está arriba de todo (salvo otras de McBar)
                Win32.SetWindowPos(h, Win32.HWND_TOPMOST, 0, 0, 0, 0, flags);
            }
        }

        // ================== Clima ==================

        private static void StartWeather()
        {
            WeatherService.Updated += w => LastWeather = w;
            _weatherTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMinutes(30) };
            _weatherTimer.Tick += async (_, _) => { if (SettingsStore.Current.ShowWeatherInMenuBar) await WeatherService.GetAsync(); };
            _weatherTimer.Start();
            if (SettingsStore.Current.ShowWeatherInMenuBar) _ = WeatherService.GetAsync();
        }

        // ================== Ajustes ==================

        private static void OnSettingsChanged()
        {
            var s = SettingsStore.Current;
            if (s.HideWindowsTaskbar != _lastHideTaskbar)
            {
                if (s.HideWindowsTaskbar) Taskbar.Hide(); else Taskbar.Restore();
                _lastHideTaskbar = s.HideWindowsTaskbar;
            }
            if (s.StartWithWindows != _lastStartWithWindows)
            {
                SystemInfo.SetStartWithWindows(s.StartWithWindows);
                _lastStartWithWindows = s.StartWithWindows;
                SystemInfo.SetFastStartup(s.StartWithWindows && s.FastStartup); // 1.9.1
            }
            if (s.AnimateWindows != _lastAnimate)
            {
                if (s.AnimateWindows) ShellHook.EnsureAnimationOn(); else ShellHook.RestoreAnimation();
                _lastAnimate = s.AnimateWindows;
            }
            if (s.UseOwnTray != _lastOwnTray)
            {
                if (s.UseOwnTray) StartTray(); else StopTray();
                _lastOwnTray = s.UseOwnTray;
            }
            if (s.ShowWeatherInMenuBar && LastWeather == null) _ = WeatherService.GetAsync();
            if (s.GlassTransparency != _lastGlass) // 1.6.1: rearmar el tema Vidrio con la transparencia nueva
            {
                bool first = _lastGlass < 0;
                _lastGlass = s.GlassTransparency;
                if (!first && s.Theme == "glass") ThemeManager.Apply();
            }
            if (s.IconPackPath != _lastIconPack || s.IconShape != _lastIconShape)
            {
                _lastIconPack = s.IconPackPath;
                _lastIconShape = s.IconShape;
                IconPack.Reset();
                IconLoader.ClearCache();
                foreach (var d in Docks) d.RefreshIcons();
            }
            if (s.OwnNotifications) NotificationCenter.Start(); else NotificationCenter.Stop();
            if (s.NeedsKeyboardHook && !SafeMode) KeyboardHook.Start(); else KeyboardHook.Stop();
            if (!SafeMode) HotCorners.Apply();
            DynamicWallpaper.Apply(); // 1.3.0
            if (!SafeMode) MacLook.Apply();          // 1.8.0: opciones de Estilo Mac
            ApplyFullscreen(); // 1.6.1: por si cambió "Esconder la isla con ventanas maximizadas"
            if (IslandKey(s) != _lastIslandKey)
            {
                _lastIslandKey = IslandKey(s);
                if (s.IsIslandLike && s.ShowMenuBar) ActivityHub.Restart();
            }
            BuildMonitors(); // si cambiaron monitores/visibilidad/modo se rehace; si no, solo recalcula áreas
            foreach (var mb in MenuBars) mb.SetVisible(s.ShowMenuBar);
            foreach (var isl in Islands) isl.SetVisible(s.ShowMenuBar);
            UpdateWorkAreas();
        }

        // ================== Coordinación ==================

        /// <summary>El Explorador de Windows se reinició: volver a esconder su barra y recuperar la bandeja.</summary>
        public static void OnExplorerRestarted()
        {
            var tray = TrayHost.Current;
            if (tray != null && tray.IsOwnBroadcastRecent) return; // fue nuestro propio aviso
            if (SettingsStore.Current.HideWindowsTaskbar) { Taskbar.Hide(); Taskbar.EnforceBurst(5); }
            foreach (var mb in MenuBars) { try { mb.OnShellRestarted(); } catch { } } // 1.9.9
            UpdateWorkAreas();
            WorkArea.Refresh(); // 1.9.8: avisar a las ventanas y a los íconos del escritorio
            if (tray != null)
            {
                tray.Raise();
                var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
                t.Tick += (_, _) => { t.Stop(); tray.Raise(); tray.Broadcast(); tray.AnnounceMissing(); };
                t.Start();
            }
        }

        private static bool RecentlyClosed(DateTime closedAt) => (DateTime.Now - closedAt).TotalMilliseconds < 350;

        public static void ToggleLaunchpad() => ToggleLaunchpad(null);

        public static void ToggleLaunchpad(MonitorInfo? monitor)
        {
            if (_launchpad != null && _launchpad.IsVisible) { _launchpad.CloseAnimated(); return; }
            if (_launchpad != null && RecentlyClosed(_launchpad.ClosedAt)) return;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var m = MonitorOrPrimary(monitor);
            // 1.6.2: el Launchpad deja abajo el lugar del Dock, que queda a la vista encima de él
            var dock = Docks.FirstOrDefault(d => d.Monitor.Device == m.Device);
            _launchpad = new LaunchpadWindow(m, dock?.VisibleHeightDip ?? 0);
            _launchpad.ContentRendered += (_, _) => Perf.LaunchpadOpened(sw.Elapsed.TotalMilliseconds); // 1.5.0
            _launchpadMonitor = m.Device;
            var lp = _launchpad;
            lp.Closed += (_, _) => { if (_launchpad == lp || _launchpad == null || !_launchpad.IsVisible) LaunchpadBars(false); };
            _launchpad.ShowAnimated();
            LaunchpadBars(true);
        }

        private static string? _launchpadMonitor;

        public static void CloseLaunchpad()
        {
            if (_launchpad != null && _launchpad.IsVisible) _launchpad.CloseAnimated(); // CloseAnimated ignora si ya se está cerrando
        }

        /// <summary>1.6.2: Dock e isla (o barra) siempre a la vista encima del Launchpad mientras está abierto.</summary>
        private static void LaunchpadBars(bool open)
        {
            if (!open) _launchpadMonitor = null;
            foreach (var d in Docks) d.ShowOverLaunchpad(open && d.Monitor.Device == _launchpadMonitor);
            ApplyFullscreen(); // la isla vuelve aunque haya una ventana maximizada debajo
            if (open) KeepBarsOnTop();
        }

        public static void ToggleControlCenter(MonitorInfo? monitor = null)
        {
            // Con la isla dinámica, el Centro de control se despliega como un cajón desde la isla.
            var isl = Islands.FirstOrDefault(i => monitor != null && i.Monitor.Device == monitor.Device) ?? Islands.FirstOrDefault();
            if (isl != null && isl.IsVisible) { isl.ToggleDrawer(IslandWindow.DrawerKind.ControlCenter); return; }
            if (_controlCenter != null && _controlCenter.IsVisible && !_controlCenter.IsClosing) { _controlCenter.CloseAnimated(); return; }
            if (_controlCenter != null && RecentlyClosed(_controlCenter.ClosedAt)) return;
            _widgets?.CloseAnimated();
            _controlCenter = new ControlCenterWindow();
            _controlCenter.ShowBelowMenuBar(MonitorOrPrimary(monitor));
        }

        /// <summary>
        /// Reloj / Win+N: centro de notificaciones. Con la isla se despliega como cajón desde la píldora;
        /// con la barra de menú es el panel de la derecha (notificaciones + widgets).
        /// </summary>
        public static void ToggleWidgets(MonitorInfo? monitor = null)
        {
            var isl = Islands.FirstOrDefault(i => monitor != null && i.Monitor.Device == monitor.Device) ?? Islands.FirstOrDefault();
            if (isl != null && isl.IsVisible) { isl.ToggleDrawer(IslandWindow.DrawerKind.Notifications); return; }
            OpenWidgetsPanel(monitor);
        }

        private static WeatherWindow? _weather;
        private static string? _lastIconPack;
        private static string? _lastIconShape;
        private static int _lastGlass = -1;

        /// <summary>Widget del clima propio (barra de menú).</summary>
        public static void ToggleWeather(MonitorInfo? monitor = null)
        {
            if (_weather != null && _weather.IsVisible && !_weather.IsClosing) { _weather.CloseAnimated(); return; }
            if (_weather != null && RecentlyClosed(_weather.ClosedAt)) return;
            _controlCenter?.CloseAnimated();
            _widgets?.CloseAnimated();
            _weather = new WeatherWindow();
            _weather.ShowBelowMenuBar(MonitorOrPrimary(monitor));
        }

        /// <summary>Cajón propio de cada ícono de la isla (Wi-Fi, sonido, batería).</summary>
        internal static void ToggleIslandDrawer(MonitorInfo? monitor, IslandWindow.DrawerKind kind)
        {
            var isl = Islands.FirstOrDefault(i => monitor != null && i.Monitor.Device == monitor.Device) ?? Islands.FirstOrDefault();
            if (isl != null && isl.IsVisible) isl.ToggleDrawer(kind);
            else ToggleControlCenter(monitor);
        }

        public static void OpenWidgetsPanel(MonitorInfo? monitor = null) => OpenWidgetsPanel(monitor, false);

        /// <summary>1.6.1: <paramref name="centered"/> = debajo de la píldora (al tocar el globito de avisos).</summary>
        public static void OpenWidgetsPanel(MonitorInfo? monitor, bool centered)
        {
            if (_widgets != null && _widgets.IsVisible && !_widgets.IsClosing) { _widgets.CloseAnimated(); return; }
            if (_widgets != null && RecentlyClosed(_widgets.ClosedAt)) return;
            _controlCenter?.CloseAnimated();
            var m = MonitorOrPrimary(monitor);
            _widgets = new WidgetsWindow();
            double top = TopInsetDip(m);
            double bottom = m.Work.Bottom / m.Scale - 8;
            // 0.4.0: el panel mide lo que su contenido (antes ocupaba todo el alto y quedaba un hueco vacío)
            _widgets.MaxHeight = Math.Max(300, bottom - top);
            _widgets.ShowBelowMenuBar(m, centered: centered);
        }

        /// <summary>Monitor de la ventana con foco (para los atajos de teclado).</summary>
        public static MonitorInfo? ActiveMonitor()
        {
            var fg = Win32.GetForegroundWindow();
            return fg != IntPtr.Zero ? Monitors.FromWindow(fg) : null;
        }

        private static ViewWindow? _view;

        /// <summary>
        /// Wi-Fi, Bluetooth y Sonido propios (0.7.0): con la isla se abren como cajón; con la barra, como panel.
        /// kind: "wifi", "bluetooth" o "sound".
        /// </summary>
        public static void ShowConnectivity(string kind, MonitorInfo? monitor = null)
        {
            var isl = Islands.FirstOrDefault(i => monitor != null && i.Monitor.Device == monitor.Device) ?? Islands.FirstOrDefault();
            if (isl != null && isl.IsVisible)
            {
                isl.ToggleDrawer(kind == "wifi" ? IslandWindow.DrawerKind.Wifi : kind == "bluetooth" ? IslandWindow.DrawerKind.Bluetooth
                    : kind == "timer" ? IslandWindow.DrawerKind.Timer : IslandWindow.DrawerKind.Sound);
                return;
            }
            if (_view != null && _view.IsVisible && !_view.IsClosing)
            {
                bool same = _view.Kind == kind;
                _view.CloseAnimated();
                if (same) return;
            }
            else if (_view != null && _view.Kind == kind && RecentlyClosed(_view.ClosedAt)) return;
            _controlCenter?.CloseAnimated();
            _widgets?.CloseAnimated();
            FrameworkElement view = kind == "wifi" ? new WifiView() : kind == "bluetooth" ? new BluetoothView()
                : kind == "timer" ? new TimerView() : new SoundView(); // 1.2.0: "timer"
            _view = new ViewWindow(kind, view);
            _view.ShowBelowMenuBar(MonitorOrPrimary(monitor));
        }

        // ================== Ventanas estilo Mac (0.8.0) ==================

        private static SwitcherWindow? _switcher;
        private static MissionControlWindow? _mission;
        private static PreviewWindow? _preview;

        /// <summary>Alt+Tab: abre el selector (si no está) o pasa a la siguiente app.</summary>
        public static void SwitcherStep(bool back)
        {
            if (_switcher == null)
            {
                _switcher = new SwitcherWindow(MonitorOrPrimary(ActiveMonitor()));
                if (!_switcher.HasApps) { _switcher = null; return; }
                _switcher.Closed += (_, _) => _switcher = null;
                _switcher.Show();
                if (back) { _switcher.Step(true); _switcher.Step(true); } // Alt+Mayús+Tab: la última app
                return;
            }
            _switcher.Step(back);
        }

        /// <summary>Al soltar Alt: ir a la app elegida.</summary>
        public static void SwitcherCommit() => _switcher?.Commit();

        public static void SwitcherCancel() => _switcher?.Close();

        /// <summary>Win+Tab: todas las ventanas del monitor activo.</summary>
        public static void ToggleMissionControl(MonitorInfo? monitor = null)
        {
            if (_mission != null && _mission.IsVisible && !_mission.IsClosing) { _mission.CloseAnimated(); return; }
            if (_mission != null && RecentlyClosed(_mission.ClosedAt)) return;
            HideDockPreview(now: true);
            _mission = new MissionControlWindow(MonitorOrPrimary(monitor ?? ActiveMonitor()));
            _mission.Show();
        }

        /// <summary>Vista previa de las ventanas de una app del Dock (posición en DIP de pantalla).</summary>
        public static void ShowDockPreview(IReadOnlyList<TrackedWindow> windows, double centerX, double dockTopY, MonitorInfo m)
        {
            if (!SettingsStore.Current.DockPreviews || windows.Count == 0) return;
            if (_preview != null && _preview.IsVisible && _preview.Sources.SequenceEqual(windows.Select(w => w.Hwnd))) { _preview.KeepOpen(); return; }
            HideDockPreview(now: true);
            _preview = new PreviewWindow(windows, centerX, dockTopY, m);
            _preview.Closed += (s, _) => { if (ReferenceEquals(_preview, s)) _preview = null; };
            _preview.Show();
        }

        /// <summary>¿Hay una vista previa del Dock a la vista? (para pasar de un ícono a otro sin esperar).</summary>
        public static bool DockPreviewOpen => _preview != null && _preview.IsVisible;

        public static void HideDockPreview(bool now = false)
        {
            if (_preview == null) return;
            if (now) { _preview.Close(); _preview = null; }
            else _preview.HideSoon();
        }

        // ================== Widgets en el escritorio, calendario y recordatorios (1.1.0) ==================

        private static readonly List<DesktopWidgetWindow> DesktopWidgetWindows = new List<DesktopWidgetWindow>();
        private static DispatcherTimer? _reminderTimer;

        // ================== Íconos de macOSicons (1.4.0) ==================

        private static DispatcherTimer? _macIconsTimer;

        private static void StartMacIcons()
        {
            MacIcons.IconsChanged += UseMacIconsFolder;
            _macIconsTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMinutes(2) };
            _macIconsTimer.Tick += async (_, _) =>
            {
                _macIconsTimer.Interval = TimeSpan.FromHours(6);
                var s = SettingsStore.Current;
                if (!s.MacIconsAuto || !MacIcons.HasKey || MacIcons.Busy) return;
                await MacIcons.RunAsync(manual: false);
            };
            _macIconsTimer.Start();
        }

        /// <summary>Usa la carpeta de macOSicons como paquete de íconos y vuelve a cargar los íconos.</summary>
        public static void UseMacIconsFolder()
        {
            var s = SettingsStore.Current;
            if (!string.Equals(s.IconPackPath, MacIcons.Folder, StringComparison.OrdinalIgnoreCase))
            {
                s.IconPackPath = MacIcons.Folder;
                SettingsStore.NotifyChanged(); // OnSettingsChanged recarga los íconos
                return;
            }
            IconPack.Reset();
            IconLoader.ClearCache();
            foreach (var d in Docks) d.RefreshIcons();
        }

        // ================== Personalización (1.3.0) ==================

        /// <summary>
        /// 1.8.1: al minimizar, si Windows no le da el foco a otra app (queda en nadie o en una ventana "fantasma"),
        /// McBar se lo da al escritorio, como macOS se lo da al Finder. Así la barra y la isla dejan de mostrar
        /// los menús de la ventana minimizada sin tener que tocar el escritorio.
        /// </summary>
        private static void FocusDesktopIfNoApp()
        {
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
            t.Tick += (_, _) =>
            {
                t.Stop();
                try
                {
                    var fg = Win32.GetForegroundWindow();
                    if (fg != IntPtr.Zero && Win32.ProcessOf(fg) == (uint)Environment.ProcessId) return; // un menú o panel de McBar
                    if (fg != IntPtr.Zero && !Win32.IsIconic(fg) && McBar.MenuBar.MenuBarContent.IsAppWindow(fg)) return; // otra app: bien
                    var desk = Win32.FindWindow("Progman", null);
                    if (desk != IntPtr.Zero) WindowOps.Activate(desk); // la barra y la isla lo ven solas (cada 0,4 s)
                }
                catch (Exception ex) { Log.Write("Foco al escritorio: " + ex.Message); }
            };
            t.Start();
        }

        private static void StartPersonalization()
        {
            DynamicWallpaper.Apply();
            MacLook.Apply(); // 1.8.0
            var s = SettingsStore.Current;
            if (Profiles.Find(s, s.ActiveProfile)?.GameMode == true) GameMode.Set(true);
            GameMode.Changed += () => UpdateWorkAreas(); // el Dock se oculta y deja lugar
            Profiles.ProfileChanged += () => { ThemeManager.Apply(); ReloadDesktopWidgets(); };
        }

        /// <summary>Usar un perfil (desde el menú de McBar, Preferencias o el buscador).</summary>
        /// <summary>1.9.55: pasa al perfil elegido para «un monitor» o «varios monitores» (Preferencias → Perfiles).</summary>
        private static void AutoProfileForMonitors()
        {
            try
            {
                var name = Profiles.ForMonitorCount(SettingsStore.Current, Monitors.All().Count);
                if (name == null) return;
                Log.Write($"Perfil automático por monitores: {name}");
                Profiles.Use(name);
            }
            catch (Exception ex) { Log.Write("Perfil por monitores: " + ex.Message); }
        }

        public static void UseProfile(string name)
        {
            if (!Profiles.Use(name)) McDialog.Info("No se pudo usar el perfil", $"El perfil «{name}» está vacío o dañado.");
        }

        /// <summary>Al cambiar de perfil o importar ajustes, los widgets del escritorio se vuelven a armar.</summary>
        private static void ReloadDesktopWidgets()
        {
            foreach (var w in DesktopWidgetWindows.ToList()) { try { w.Close(); } catch { } }
            DesktopWidgetWindows.Clear();
            StartDesktopWidgets();
        }

        private static void StartDesktopWidgets()
        {
            foreach (var w in SettingsStore.Current.DesktopWidgets.ToList())
            {
                var win = new DesktopWidgetWindow(w);
                DesktopWidgetWindows.Add(win);
                win.Show();
            }
        }

        /// <summary>Pone un widget nuevo en el escritorio (arriba a la derecha de la pantalla principal, en cascada).</summary>
        public static void AddDesktopWidget(string kind)
        {
            var m = MonitorOrPrimary(null);
            int n = DesktopWidgetWindows.Count;
            var model = new DesktopWidget
            {
                Kind = kind,
                X = m.Work.Right / m.Scale - 360 - (n / 4) * 330,
                Y = m.Work.Top / m.Scale + 60 + (n % 4) * 190
            };
            SettingsStore.Current.DesktopWidgets.Add(model);
            SettingsStore.Save();
            var win = new DesktopWidgetWindow(model);
            DesktopWidgetWindows.Add(win);
            win.Show();
        }

        internal static void RemoveDesktopWidget(DesktopWidgetWindow win)
        {
            SettingsStore.Current.DesktopWidgets.Remove(win.Model);
            SettingsStore.Save();
            DesktopWidgetWindows.Remove(win);
            win.Close();
        }

        /// <summary>Cada 30 s: recordatorios vencidos y eventos que empiezan en 10 min → notificación (e isla).</summary>
        private static void StartReminders()
        {
            _ = IcsCalendar.RefreshAsync();
            _reminderTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _reminderTimer.Tick += async (_, _) =>
            {
                foreach (var r in Reminders.TakeDue(DateTime.Now))
                    NotificationCenter.Add(new NotificationInfo { App = "Recordatorios", Title = r.Text, Body = r.Due != null ? Reminders.When(r.Due.Value, DateTime.Now) : "" });
                await IcsCalendar.RefreshAsync();
                if (SettingsStore.Current.EventReminders)
                    foreach (var e in IcsCalendar.DueForReminder(10))
                        NotificationCenter.Add(new NotificationInfo
                        {
                            App = "Calendario",
                            Title = e.Title,
                            Body = $"Empieza a las {e.Start:HH:mm}" + (e.Location.Length > 0 ? " · " + e.Location : "")
                        });
            };
            _reminderTimer.Start();
        }

        /// <summary>Quick Look (1.0.0): vista previa del archivo elegido en esa ventana del Explorador.</summary>
        public static void QuickLookFromExplorer(IntPtr explorer)
        {
            var path = QuickLookData.SelectedInExplorer(explorer);
            if (path != null) QuickLookWindow.Toggle(path);
        }

        private static SpotlightWindow? _spotlight;

        /// <summary>Buscador tipo Spotlight (0.6.0): Win+S o la lupa.</summary>
        public static void ToggleSpotlight(MonitorInfo? monitor = null)
        {
            if (_spotlight != null && _spotlight.IsVisible && !_spotlight.IsClosing) { _spotlight.CloseAnimated(); return; }
            if (_spotlight != null && RecentlyClosed(_spotlight.ClosedAt)) return;
            _spotlight = new SpotlightWindow(MonitorOrPrimary(monitor ?? ActiveMonitor()));
            _spotlight.Show();
        }

        public static void OpenSettings()
        {
            try
            {
                // 1.8.3: si estaba minimizada o escondida detrás, se la trae (antes "no abría": Activate no la
                // restauraba). Y si algo falla al armarla, se avisa en vez de no hacer nada.
                if (_settings != null && _settings.IsLoaded)
                {
                    if (_settings.WindowState == WindowState.Minimized) _settings.WindowState = WindowState.Normal;
                    if (!_settings.IsVisible) _settings.Show();
                    WindowOps.Activate(new System.Windows.Interop.WindowInteropHelper(_settings).Handle);
                    _settings.Activate();
                    return;
                }
                _settings = new SettingsWindow();
                _settings.Closed += (_, _) => _settings = null;
                _settings.Show();
                _settings.Activate();
            }
            catch (Exception ex)
            {
                Log.Write("Preferencias: " + ex);
                _settings = null;
                McDialog.Info("No se pudieron abrir las Preferencias", ex.Message);
            }
        }

        public static void ShowAbout() => McDialog.ShowAbout();

        /// <summary>Libera memoria que no se usa unos segundos después de cerrar paneles.</summary>
        public static void ScheduleTrim(int seconds = 4)
        {
            if (_trimTimer == null)
            {
                _trimTimer = new DispatcherTimer(DispatcherPriority.Background);
                _trimTimer.Tick += (_, _) =>
                {
                    _trimTimer!.Stop();
                    // 1.5.0: ya NO se vacía la memoria a la fuerza (TrimWorkingSet): Windows la volvía a cargar
                    // del disco la próxima vez y abrir el Launchpad o un panel tenía tironcitos. Solo se le
                    // sugiere al recolector que junte lo que sobra, sin bloquear.
                    GC.Collect(2, GCCollectionMode.Optimized, false);
                };
            }
            _trimTimer.Stop();
            _trimTimer.Interval = TimeSpan.FromSeconds(seconds);
            _trimTimer.Start();
        }

        /// <summary>1.8.8: McBar se está probando sin instalar (no corre desde la carpeta instalada).</summary>
        public static bool IsTrying => !Edition.IsStore && !Installer.IsRunningInstalled; // 1.9.2: en la Store no

        /// <summary>
        /// 1.8.8: instalar desde McBar mientras se lo prueba. Abre el instalador; al terminar abre la copia
        /// instalada (con --reinicio, que espera a que esta se cierre) y esta se cierra sin volver a mostrar la
        /// barra de Windows. Los ajustes son los mismos (%AppData%\McBar), así que queda todo igual.
        /// </summary>
        public static void InstallNow()
        {
            if (!IsTrying) { McDialog.Info("McBar ya está instalado", "Esta copia es la instalada."); return; }
            var setup = new InstallerWindow(Installer.InstalledVersion() != null, fromRunning: true);
            setup.ShowDialog();
            if (setup.Result != "installed") return;
            SettingsStore.Current.PortablePath = "";
            SettingsStore.Current.PortableVersion = "";
            SettingsStore.Save();
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Installer.InstalledExe, "--reinicio") { UseShellExecute = false, WorkingDirectory = Installer.InstallDir });
            }
            catch (Exception ex) { Log.Write("Abrir McBar instalado: " + ex.Message); McDialog.Info("McBar se instaló", "Abrilo desde el menú Inicio."); }
            SafeCleanup(keepTaskbarHidden: true);
            Current.Shutdown();
        }

        /// <summary>
        /// 1.9.29: desinstalar McBar desde Preferencias (mismo flujo que "Aplicaciones instaladas" de Windows).
        /// Devuelve la barra de Windows, saca accesos directos y registro, y cierra McBar.
        /// </summary>
        public static void UninstallNow()
        {
            if (Edition.IsStore) { McDialog.Info("Versión de la Store", "Esta copia se instaló desde Microsoft Store: desinstalala desde Configuración de Windows → Aplicaciones."); return; }
            if (!McDialog.Confirm("¿Desinstalar McBar?",
                    "Se va a devolver la barra de Windows tal como estaba y se va a borrar McBar de esta PC. Tus ajustes quedan guardados por si lo volvés a instalar.",
                    "Desinstalar", danger: true))
                return;
            try { WorkArea.Reset(); } catch { }
            try { Taskbar.Restore(); } catch { }
            try { ShellHook.RestoreAnimation(); } catch { }
            if (SettingsStore.Current.TrayAdminHelper) { try { TrayHelper.Disable(); } catch { } } // 1.9.29: sacar la tarea del ayudante (pide permiso)
            Installer.Uninstall();
            McDialog.Info("McBar se desinstaló", "La barra de Windows volvió a la normalidad. ¡Gracias por usar McBar!");
            SafeCleanup();
            Current.Shutdown();
        }

        public static void Quit()
        {
            SafeCleanup();
            Current.Shutdown();
        }

        private static void SafeCleanup(bool keepTaskbarHidden = false)
        {
            if (_cleanedUp) return;
            _cleanedUp = true;
            _watchdog?.Stop();
            _glassSampler?.Dispose(); // 1.9.87
            _trashDrop?.Dispose(); // 1.9.90 // 1.9.81
            HangWatch.Stop();
            _health?.Stop();
            HotCorners.Stop();
            _reminderTimer?.Stop();
            try { LiveStatus.Stop(); } catch { }
            try { DynamicWallpaper.Stop(); } catch { }
            try { MacLook.Stop(); } catch { }
            _macIconsTimer?.Stop();
            foreach (var w in DesktopWidgetWindows.ToList()) { try { w.Close(); } catch { } }
            foreach (var d in Docks) { try { d.Teardown(); } catch { } }
            foreach (var mb in MenuBars) { try { mb.Teardown(); } catch { } }
            foreach (var isl in Islands) { try { isl.Teardown(); } catch { } }
            try { ActivityHub.Stop(); } catch { }
            try { NotificationCenter.Stop(); } catch { }
            try { KeyboardHook.Stop(); } catch { }
            try { TrayHost.Current?.Dispose(); } catch { }
            try { Hook?.Dispose(); } catch { }
            try { Fullscreen?.Dispose(); } catch { }
            try { Tracker?.Dispose(); } catch { }
            try { WorkArea.Reset(); } catch { }
            if (!keepTaskbarHidden)
            {
                try { if (Taskbar.IsHiddenByUs || SettingsStore.Current.TaskbarModified) Taskbar.Restore(); } catch { }
            }
            try { ShellHook.RestoreAnimation(); } catch { }
            try { NightShift.Stop(); } catch { }
            try { TrayHelper.Stop(); } catch { }
        }
    }
}

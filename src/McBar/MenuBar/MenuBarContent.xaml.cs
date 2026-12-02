// McBar — Creado por Andrés Londero
// Contenido de la barra de menú (menús, bandeja, clima, estado y reloj). Lo usan tanto la barra de menú
// clásica (MenuBarWindow, en una fila) como la isla dinámica expandida (IslandWindow, en dos filas).
// Los menús de la app activa (Archivo, Edición, Ver, Ventana, Ayuda) mandan los atajos de teclado
// estándar de Windows a esa app (Ctrl+C, Ctrl+S, etc.), porque las apps de Windows no exponen sus menús.
// A la derecha: íconos de la bandeja propia, clima, batería, red, volumen, búsqueda, Centro de control y reloj.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using McBar.Core;
using McBar.Native;
using McBar.Panels;

namespace McBar.MenuBar
{
    public partial class MenuBarContent : UserControl
    {
        private static readonly CultureInfo Es = new CultureInfo("es-AR");

        private readonly MonitorInfo _monitor;
        private readonly DispatcherTimer _clockTimer;
        private readonly Dictionary<string, Button> _trayButtons = new Dictionary<string, Button>();
        private readonly WeatherIcon _weatherIcon = new WeatherIcon { Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };

        // manejadores guardados para poder desconectarlos al cerrar (si cambian los monitores)
        private readonly Action _onSettings, _onTray, _onNotif;
        private readonly Action<IntPtr> _onForeground;
        private readonly Action _onWindows;
        private readonly Action<WeatherData> _onWeather;
        private readonly NetworkAddressChangedEventHandler _onNetwork;
        private readonly Microsoft.Win32.PowerModeChangedEventHandler _onPower;

        public MonitorInfo Monitor => _monitor;

        /// <summary>true cuando este contenido está dentro de la isla: Wi-Fi, volumen, batería y Centro de control abren el cajón.</summary>
        public bool InIsland { get; set; }

        private IntPtr Target => App.Tracker.LastExternalForeground;
        private static AppSettings S => SettingsStore.Current;

        internal MenuBarContent(MonitorInfo monitor)
        {
            InitializeComponent();
            _monitor = monitor;
            _clockTimer = new DispatcherTimer(DispatcherPriority.Background);
            _clockTimer.Tick += (_, _) => { UpdateClock(); RefreshStatus(); ScheduleClock(); };
            WeatherContent.Children.Insert(0, _weatherIcon);

            LogoButton.Click += (_, _) => OpenMenu(LogoButton, BuildSystemMenu());
            AppNameButton.Click += (_, _) => OpenMenu(AppNameButton, BuildAppMenu());
            FileButton.Click += (_, _) => OpenMenu(FileButton, BuildFileMenu());
            EditButton.Click += (_, _) => OpenMenu(EditButton, BuildEditMenu());
            ViewButton.Click += (_, _) => OpenMenu(ViewButton, BuildViewMenu());
            WindowButton.Click += (_, _) => OpenMenu(WindowButton, BuildWindowMenu());
            HelpButton.Click += (_, _) => OpenMenu(HelpButton, BuildHelpMenu());
            TrayButton.Click += (_, _) => { if (TrayHost.Current != null) ShowTrayOverflow(); else Taskbar.ShowTemporarily(); };
            // 0.4.1: el clima abre su propio widget (ahora, 24 horas y 7 días)
            WeatherButton.Click += (_, _) => { if (InIsland) App.ToggleIslandDrawer(_monitor, IslandWindow.DrawerKind.Weather); else App.ToggleWeather(_monitor); };
            WifiButton.Click += (_, _) => App.ShowConnectivity("wifi", _monitor); // 0.7.0: Wi-Fi propio
            BatteryButton.Click += (_, _) => { if (InIsland) App.ToggleIslandDrawer(_monitor, IslandWindow.DrawerKind.Battery); else OpenMenu(BatteryButton, BuildBatteryMenu()); };
            VolumeButton.Click += (_, _) => App.ShowConnectivity("sound", _monitor); // 0.7.0: sonido propio
            // 0.6.0: buscador tipo Spotlight. 1.9.43: desde la isla, la píldora se pliega enseguida y el foco pasa al buscador.
            SearchButton.Click += (_, _) =>
            {
                if (InIsland) IslandWindow.Suppress(true); // se pliega; el buscador la mantiene chica mientras esté abierto
                App.ToggleSpotlight(_monitor);
                if (InIsland) IslandWindow.Suppress(false); // Spotlight suma su propio bloqueo mientras está abierto
            };
            ControlCenterButton.Click += (_, _) => App.ToggleControlCenter(_monitor);
            ClockButton.Click += (_, _) => App.ToggleWidgets(_monitor);
            LiveButton.Click += (_, _) => App.ShowConnectivity("timer", _monitor); // 1.2.0

            _onSettings = () => { RefreshStatus(); BuildTray(); UpdateWeather(null); };
            _onTray = BuildTray;
            _onForeground = _ => UpdateAppName();
            _onWeather = w => UpdateWeather(w);
            _onNetwork = (_, _) => Dispatcher.BeginInvoke(new Action(RefreshStatus));
            _onPower = (_, _) => Dispatcher.BeginInvoke(new Action(RefreshStatus));
            SettingsStore.Changed += _onSettings;
            // 1.9.43: el ícono de volumen se actualiza al instante (cambios de McBar y de afuera: teclas, mezclador de Windows…)
            _onVolume = () => Dispatcher.BeginInvoke(new Action(RefreshVolumeGlyph));
            CoreAudio.Changed += _onVolume;
            try
            {
                _volWatcher = new VolumeWatcher();
                _volWatcher.Changed += (_, _) => _onVolume();
                if (!_volWatcher.Start()) { _volWatcher.Dispose(); _volWatcher = null; }
            }
            catch { _volWatcher = null; }
            App.Tracker.ForegroundChanged += _onForeground;
            // 1.6.2: al minimizar la app elegida, sus menús se van enseguida (antes había que tocar el escritorio).
            // Se mira dos veces porque Windows termina de minimizar un momento después.
            _onMinimized = h => Dispatcher.BeginInvoke(new Action(() =>
            {
                foreach (var ms in new[] { 120, 450 })
                {
                    var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
                    t.Tick += (_, _) => { t.Stop(); UpdateAppName(); };
                    t.Start();
                }
            }));
            App.Tracker.Minimized += _onMinimized;
            _onWindows = () => Dispatcher.BeginInvoke(new Action(UpdateAppName));
            App.Tracker.WindowsChanged += _onWindows; // minimizar / restaurar / cerrar
            WeatherService.Updated += _onWeather;
            NetworkChange.NetworkAddressChanged += _onNetwork;
            Microsoft.Win32.SystemEvents.PowerModeChanged += _onPower;
            App.TrayChanged += _onTray;
            _onNotif = () => Dispatcher.BeginInvoke(new Action(UpdateClockBadge));
            NotificationCenter.Changed += _onNotif;
            _onLive = () => Dispatcher.BeginInvoke(new Action(UpdateLive));
            LiveStatus.Changed += _onLive;

            UpdateClock();
            UpdateLive();
            RefreshStatus();
            BuildTray();
            UpdateWeather(null);
            ScheduleClock();
        }

        private Action? _onLive;
        private Action<IntPtr>? _onMinimized;
        private DispatcherTimer? _appCheckTimer;
        private DispatcherTimer _appCheck
        {
            get
            {
                if (_appCheckTimer == null)
                {
                    _appCheckTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(400) };
                    _appCheckTimer.Tick += (_, _) => UpdateAppName();
                }
                return _appCheckTimer;
            }
        }

        /// <summary>1.2.0: chip en vivo (temporizador, cronómetro o descarga) y puntitos de micrófono/cámara.</summary>
        private void UpdateLive()
        {
            var sum = SettingsStore.Current.LiveActivities ? LiveStatus.Summary() : null;
            LiveButton.Visibility = sum != null ? Visibility.Visible : Visibility.Collapsed;
            if (sum != null) { LiveGlyph.Text = sum.Value.glyph; LiveText.Text = sum.Value.text; }
            bool dots = SettingsStore.Current.PrivacyDots;
            MicDot.Visibility = dots && LiveStatus.MicApps.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            CamDot.Visibility = dots && LiveStatus.CamApps.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            PrivacyDots.Visibility = MicDot.Visibility == Visibility.Visible || CamDot.Visibility == Visibility.Visible ? Visibility.Visible : Visibility.Collapsed;
            PrivacyDots.ToolTip = LiveStatus.PrivacyText();
        }

        /// <summary>Puntito en el reloj cuando hay notificaciones sin leer.</summary>
        private void UpdateClockBadge()
        {
            int unread = NotificationCenter.UnreadCount;
            ClockBadge.Visibility = unread > 0 ? Visibility.Visible : Visibility.Collapsed;
            ClockButton.ToolTip = unread > 0 ? $"{unread} notificación(es) sin leer" : "Notificaciones y widgets";
        }

        // ================== Diseño ==================

        /// <summary>Una fila (barra de menú) o dos filas centradas (isla dinámica expandida).</summary>
        private bool _wantTwoRows;
        private bool _hasApp = true;

        /// <summary>¿Se está mostrando en dos filas ahora? (en la isla, solo si hay una app activa)</summary>
        public bool IsTwoRowsNow { get; private set; }

        /// <summary>Avisa cuando cambia de una a dos filas (la isla se reacomoda).</summary>
        public event Action? RowsChanged;

        public void SetTwoRows(bool twoRows)
        {
            _wantTwoRows = twoRows;
            ApplyRows();
        }

        /// <summary>
        /// 0.4.4: en la isla, si no hay app activa la primera fila quedaba solo con el logo.
        /// Entonces el logo pasa a la derecha, después de todo lo demás, y queda todo en UN solo renglón.
        /// </summary>
        /// <summary>
        /// 1.9.103 (Solo Dock): solo el grupo de estado en un renglón, alineado a la derecha: el botón de McBar,
        /// bandeja, clima, batería, red, volumen, Centro de control y reloj. Se oculta el grupo de menús de la app activa
        /// (cada app muestra los suyos). Lo llama el Dock; la barra de menú nunca usa este modo.
        /// </summary>
        public void SetStatusOnly()
        {
            _statusOnly = true;
            if (LogoButton.Parent == LeftGroup)
            {
                LeftGroup.Children.Remove(LogoButton);
                RightGroup.Children.Insert(0, LogoButton);
            }
            LeftGroup.Visibility = Visibility.Collapsed;
            // 1.9.105: volumen y Wi-Fi ya están en el Centro de control: en Solo Dock no tienen botón propio
            WifiButton.Visibility = Visibility.Collapsed;
            VolumeButton.Visibility = Visibility.Collapsed;
            LayoutGrid.RowDefinitions.Clear();
            LayoutGrid.ColumnDefinitions.Clear();
            LayoutGrid.RowDefinitions.Add(new RowDefinition());
            LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetRow(RightGroup, 0);
            Grid.SetColumn(RightGroup, 0);
            RightGroup.HorizontalAlignment = HorizontalAlignment.Right;
            RightGroup.VerticalAlignment = VerticalAlignment.Center;
        }

        private bool _statusOnly;

        private void ApplyRows()
        {
            if (_statusOnly) return; // 1.9.103: Solo Dock no usa el reparto de filas
            bool twoRows = _wantTwoRows && _hasApp;
            // 1.9.43: sin app activa, todo queda en UN solo renglón PERO el botón del menú de McBar sigue a la izquierda
            // (antes saltaba a la derecha del todo y cambiaba de lado según hubiera o no una app abierta).
            bool oneRow = _wantTwoRows && !_hasApp;
            if (LogoButton.Parent == RightGroup)
            {
                RightGroup.Children.Remove(LogoButton);
                LeftGroup.Children.Insert(0, LogoButton);
            }
            LeftGroup.Visibility = Visibility.Visible;
            bool changed = IsTwoRowsNow != twoRows;
            IsTwoRowsNow = twoRows;

            LayoutGrid.RowDefinitions.Clear();
            LayoutGrid.ColumnDefinitions.Clear();
            if (oneRow)
            {
                LayoutGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition());
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition());
                Grid.SetRow(LeftGroup, 0); Grid.SetColumn(LeftGroup, 1);
                Grid.SetRow(RightGroup, 0); Grid.SetColumn(RightGroup, 2);
                LeftGroup.HorizontalAlignment = HorizontalAlignment.Left;
                RightGroup.HorizontalAlignment = HorizontalAlignment.Left;
            }
            else if (twoRows)
            {
                LayoutGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
                LayoutGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
                Grid.SetRow(LeftGroup, 0); Grid.SetColumn(LeftGroup, 0);
                Grid.SetRow(RightGroup, 1); Grid.SetColumn(RightGroup, 0);
                LeftGroup.HorizontalAlignment = HorizontalAlignment.Center;
                RightGroup.HorizontalAlignment = HorizontalAlignment.Center;
            }
            else
            {
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition());
                LayoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                Grid.SetRow(LeftGroup, 0); Grid.SetColumn(LeftGroup, 0);
                Grid.SetRow(RightGroup, 0); Grid.SetColumn(RightGroup, 2);
                LeftGroup.HorizontalAlignment = HorizontalAlignment.Left;
                RightGroup.HorizontalAlignment = HorizontalAlignment.Right;
            }
            if (changed) RowsChanged?.Invoke();
        }

        private Action? _onVolume;
        private VolumeWatcher? _volWatcher;

        public void Teardown()
        {
            if (_onVolume != null) CoreAudio.Changed -= _onVolume;
            try { _volWatcher?.Dispose(); } catch { }
            _volWatcher = null;
            _clockTimer.Stop();
            SettingsStore.Changed -= _onSettings;
            App.Tracker.ForegroundChanged -= _onForeground;
            if (_onMinimized != null) App.Tracker.Minimized -= _onMinimized;
            _appCheckTimer?.Stop();
            App.Tracker.WindowsChanged -= _onWindows;
            WeatherService.Updated -= _onWeather;
            NetworkChange.NetworkAddressChanged -= _onNetwork;
            Microsoft.Win32.SystemEvents.PowerModeChanged -= _onPower;
            App.TrayChanged -= _onTray;
            NotificationCenter.Changed -= _onNotif;
            if (_onLive != null) LiveStatus.Changed -= _onLive;
        }

        // ================== Bandeja propia ==================

        private void BuildTray()
        {
            TrayPanel.Children.Clear();
            _trayButtons.Clear();
            var host = TrayHost.Current;
            if (host == null)
            {
                TrayButton.ToolTip = "Íconos de la bandeja de Windows";
                TrayButton.Visibility = Taskbar.IsHiddenByUs ? Visibility.Visible : Visibility.Collapsed;
                return;
            }
            var hidden = new HashSet<string>(S.TrayHiddenIds);
            var visible = host.Icons.Where(i => !i.Hidden && i.Icon != null && !i.IsWindowsSystem).ToList();
            foreach (var ic in visible.Where(i => !hidden.Contains(i.StableId)))
            {
                var b = TrayButtonFor(ic, host);
                _trayButtons[ic.Id] = b;
                TrayPanel.Children.Add(b);
            }
            TrayButton.ToolTip = "Más íconos de la bandeja";
            TrayButton.Visibility = visible.Any(i => hidden.Contains(i.StableId)) ? Visibility.Visible : Visibility.Collapsed;
        }

        private Button TrayButtonFor(TrayIcon ic, TrayHost host)
        {
            FrameworkElement content;
            if (S.TrayMonochrome)
            {
                // Estilo Mac: el ícono toma el color del texto de la barra (se adapta a claro/oscuro).
                var r = new System.Windows.Shapes.Rectangle { Width = 16, Height = 16, OpacityMask = new ImageBrush(ic.Icon) { Stretch = Stretch.Uniform } };
                r.SetBinding(System.Windows.Shapes.Shape.FillProperty, new Binding("Foreground") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Button), 1) });
                content = r;
            }
            else
            {
                var img = new Image { Source = ic.Icon, Width = 16, Height = 16 };
                RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                content = img;
            }
            var b = new Button { Content = content, Padding = new Thickness(6, 0, 6, 0), ToolTip = string.IsNullOrWhiteSpace(ic.Tooltip) ? null : ic.Tooltip };
            b.SetResourceReference(StyleProperty, "McFlatButton");
            b.PreviewMouseDown += (_, e) =>
            {
                if (e.ChangedButton == MouseButton.Left) host.Send(ic, e.ClickCount >= 2 ? TrayHost.Click.LeftDouble : TrayHost.Click.LeftDown, RectOf(b));
                else if (e.ChangedButton == MouseButton.Right) host.Send(ic, TrayHost.Click.RightDown, RectOf(b));
                e.Handled = true;
            };
            b.PreviewMouseUp += (_, e) =>
            {
                if (e.ChangedButton == MouseButton.Left) host.Send(ic, TrayHost.Click.LeftUp, RectOf(b));
                else if (e.ChangedButton == MouseButton.Right) host.Send(ic, TrayHost.Click.RightUp, RectOf(b));
                e.Handled = true;
            };
            return b;
        }

        private static PxRect RectOf(FrameworkElement el)
        {
            try
            {
                var p = el.PointToScreen(new Point(0, 0));
                double sc = WindowOps.DpiScale(el); // 1.5.0
                return new PxRect((int)p.X, (int)p.Y, (int)(p.X + el.ActualWidth * sc), (int)(p.Y + el.ActualHeight * sc));
            }
            catch { return new PxRect(0, 0, 16, 16); }
        }

        /// <summary>Dónde está dibujado un ícono de la bandeja en esta barra (o null).</summary>
        public PxRect? TrayIconRect(TrayIcon ic) =>
            IsVisible && _trayButtons.TryGetValue(ic.Id, out var b) && b.IsLoaded ? RectOf(b) : (PxRect?)null;

        private void ShowTrayOverflow()
        {
            var host = TrayHost.Current;
            if (host == null) return;
            var hidden = new HashSet<string>(S.TrayHiddenIds);
            var wrap = new WrapPanel { MaxWidth = 220 };
            foreach (var ic in host.Icons.Where(i => !i.Hidden && i.Icon != null && !i.IsWindowsSystem && hidden.Contains(i.StableId)))
            {
                var b = TrayButtonFor(ic, host);
                b.Height = 30;
                wrap.Children.Add(b);
            }
            var border = new Border
            {
                Margin = new Thickness(10),
                Padding = new Thickness(6),
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Child = wrap,
                Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.35 }
            };
            border.SetResourceReference(Border.BackgroundProperty, "Mc.PanelBg");
            border.SetResourceReference(Border.BorderBrushProperty, "Mc.PanelBorder");
            var popup = new Popup
            {
                PlacementTarget = TrayButton,
                // 1.9.105: en Solo Dock la barra está abajo: el menú se abre hacia arriba
                Placement = _statusOnly ? PlacementMode.Top : PlacementMode.Bottom,
                HorizontalOffset = -10,
                VerticalOffset = _statusOnly ? 8 : -8,
                AllowsTransparency = true,
                StaysOpen = false,
                PopupAnimation = PopupAnimation.Fade,
                Child = border
            };
            PopupGuard.Attach(popup);
            TrayButton.Tag = "open";
            popup.Closed += (_, _) => TrayButton.Tag = null;
            popup.IsOpen = true;
            JellyPopIn(border); // 1.9.72: en modo gota, el panel entra con un rebote (tipo gelatina)
        }

        /// <summary>1.9.72: entrada con rebote elástico (modo gota) para un panel que se despliega desde la barra.</summary>
        internal static void JellyPopIn(FrameworkElement panel)
        {
            if (!Core.SettingsStore.Current.JellyMode) return;
            var sc = new System.Windows.Media.ScaleTransform(0.86, 0.72);
            panel.RenderTransformOrigin = new Point(0.5, 0);
            panel.RenderTransform = sc;
            var ease = new System.Windows.Media.Animation.BackEase { Amplitude = 0.5, EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
            var dur = TimeSpan.FromMilliseconds(520);
            sc.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, new System.Windows.Media.Animation.DoubleAnimation(1, dur) { EasingFunction = ease });
            sc.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, new System.Windows.Media.Animation.DoubleAnimation(1, dur) { EasingFunction = ease });
        }

        // ================== Clima ==================

        private void UpdateWeather(WeatherData? w)
        {
            if (!S.ShowWeatherInMenuBar) { WeatherButton.Visibility = Visibility.Collapsed; return; }
            w ??= App.LastWeather;
            if (w == null) { WeatherButton.Visibility = Visibility.Collapsed; return; }
            _weatherIcon.Set(WeatherCodes.Kind(w.Code), w.IsDay);
            WeatherText.Text = $"{Math.Round(w.Temp)}°";
            WeatherButton.ToolTip = $"{w.Place}: {WeatherCodes.Describe(w.Code).text}";
            WeatherButton.Visibility = Visibility.Visible;
        }

        // ================== Reloj y estado ==================

        private void ScheduleClock()
        {
            var now = DateTime.Now;
            _clockTimer.Interval = TimeSpan.FromSeconds(60 - now.Second) - TimeSpan.FromMilliseconds(now.Millisecond) + TimeSpan.FromMilliseconds(50);
            _clockTimer.Start();
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            string time = now.ToString("HH:mm", Es);
            if (SettingsStore.Current.ShowDateInClock)
            {
                string day = now.ToString("ddd", Es).TrimEnd('.');
                string month = now.ToString("MMM", Es).TrimEnd('.');
                ClockText.Text = $"{day} {now.Day} {month}  {time}";
            }
            else ClockText.Text = time;
        }

        public void RefreshStatus()
        {
            // Batería
            var b = SystemInfo.Battery();
            BatteryButton.Visibility = b.HasBattery ? Visibility.Visible : Visibility.Collapsed;
            if (b.HasBattery)
            {
                BatteryText.Text = SettingsStore.Current.ShowBatteryPercent ? b.Percent + " %" : "";
                BatteryFill.Width = Math.Max(1.5, 18.0 * b.Percent / 100.0);
                BatteryBolt.Visibility = b.Charging ? Visibility.Visible : Visibility.Collapsed;
                if (b.Percent <= 20 && !b.Charging) BatteryFill.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0x45, 0x3A));
                else BatteryFill.SetBinding(Border.BackgroundProperty, new System.Windows.Data.Binding("Foreground") { Source = BatteryButton });
                BatteryButton.ToolTip = $"Batería: {b.Percent} %" + (b.Charging ? " (cargando)" : "");
            }

            // Red
            var (kind, name) = SystemInfo.Network();
            WifiGlyph.Text = kind == NetKind.Ethernet ? "" : "";
            WifiGlyph.Opacity = kind == NetKind.None ? 0.35 : 1;
            WifiButton.ToolTip = kind == NetKind.None ? "Sin conexión" : name;

            // Volumen
            RefreshVolumeGlyph();
            UpdateAppName();
            TrayHost.Current?.Prune();
        }

        private void RefreshVolumeGlyph()
        {
            var v = CoreAudio.GetVolume();
            bool mute = CoreAudio.GetMute();
            VolumeButton.Visibility = _statusOnly || v == null ? Visibility.Collapsed : Visibility.Visible; // 1.9.105
            // 1.9.43: el umbral era 0,01 y 1 % (0,01f) quedaba apenas por debajo: seguía con el ícono de silencio.
            VolumeGlyph.Text = mute || (v ?? 0) <= 0.001f ? "" : "";
            VolumeButton.ToolTip = v == null ? null : $"Volumen: {Math.Round(v.Value * 100)} %";
        }

        /// <summary>
        /// 0.4.3 (como GNOME): el nombre de la app y sus menús (Archivo, Edición, Ver, Ventana, Ayuda) se ven
        /// solo cuando hay una app abierta y elegida. Con el escritorio, todo minimizado o sin ventanas,
        /// desaparecen y queda solo el logo.
        /// </summary>
        private void UpdateAppName()
        {
            var t = Target;
            bool has = HasActiveApp(t);
            if (has) AppNameText.Text = App.Tracker.AppNameFor(t);
            if (has != _hasApp) { _hasApp = has; ApplyRows(); }
            // 1.6.3: mientras se muestran los menús de una app, se vuelve a mirar cada 0,4 s si sigue elegida
            // (minimizada, cerrada, escondida…). No depende de que Windows avise: antes, al minimizar, los
            // menús quedaban hasta tocar el escritorio.
            if (has) { if (!_appCheck.IsEnabled) _appCheck.Start(); }
            else _appCheck.Stop();
            // 1.8.0: menús reales de la app (si tiene un menú de Windows); si no, los de siempre
            bool real = has && SettingsStore.Current.RealAppMenus && ShowRealMenus(t);
            if (!real) ClearRealMenus();
            var v = has ? Visibility.Visible : Visibility.Collapsed;
            foreach (var b in new UIElement[] { AppNameButton, FileButton, EditButton, ViewButton, WindowButton, HelpButton })
            {
                var want = real && b != AppNameButton ? Visibility.Collapsed : v;
                if (b.Visibility == want) continue;
                b.Visibility = want;
                if (want == Visibility.Visible) b.BeginAnimation(OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160)));
            }
        }

        private string _realKey = "";

        /// <summary>1.8.0: arma un botón por cada menú real de la app. Devuelve false si la app no tiene menú.</summary>
        private bool ShowRealMenus(IntPtr t)
        {
            var menu = AppMenus.MainMenu(t);
            if (menu == IntPtr.Zero) return false;
            var top = AppMenus.Read(menu);
            if (top.Count == 0) return false;
            var key = t + "|" + string.Join("|", top.Select(e => e.Text));
            if (key == _realKey && RealMenusPanel.Visibility == Visibility.Visible) return true;
            _realKey = key;
            RealMenusPanel.Children.Clear();
            for (int i = 0; i < top.Count && i < 12; i++)
            {
                var e = top[i];
                if (e.Separator) continue;
                var btn = new Button { Content = e.Text.Replace("_", "__"), IsEnabled = !e.Disabled };
                btn.SetResourceReference(StyleProperty, "McFlatButton");
                int pos = i;
                var sub = e.Sub;
                uint id = e.Id;
                btn.Click += (_, _) =>
                {
                    if (sub != IntPtr.Zero) OpenMenu(btn, AppMenus.Build(t, sub, pos));
                    else { WindowOps.Activate(t); Win32.PostMessage(t, 0x0111 /*WM_COMMAND*/, (IntPtr)(id & 0xFFFF), IntPtr.Zero); }
                };
                RealMenusPanel.Children.Add(btn);
            }
            RealMenusPanel.Visibility = Visibility.Visible;
            return true;
        }

        private void ClearRealMenus()
        {
            if (RealMenusPanel.Visibility == Visibility.Collapsed && RealMenusPanel.Children.Count == 0) return;
            RealMenusPanel.Children.Clear();
            RealMenusPanel.Visibility = Visibility.Collapsed;
            _realKey = "";
        }

        private static readonly uint OwnPid = (uint)Environment.ProcessId;

        private static bool HasActiveApp(IntPtr t)
        {
            if (t == IntPtr.Zero || !Win32.IsWindow(t) || !Win32.IsWindowVisible(t) || Win32.IsIconic(t)) return false;
            var cls = WindowOps.GetClass(t);
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd") return false;
            // 1.8.1: tiene que ser una ventana de app de verdad (de las que McBar sigue, o un diálogo de una de ellas).
            // Al minimizar, Windows a veces le da el foco a una ventana "fantasma" de otro programa (invisible para
            // el usuario) y los menús quedaban con esa.
            if (!IsAppWindow(t)) return false;
            // 1.6.3: se mira la ventana que tiene el foco AHORA (salvo que sea de McBar, por ejemplo al abrir un menú)
            var fg = Win32.GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;                    // nadie tiene el foco (pasa al minimizar)
            if (fg != t && Win32.ProcessOf(fg) != OwnPid)
            {
                if (Win32.IsIconic(fg)) return false;               // la del foco está minimizada
                var fc = WindowOps.GetClass(fg);
                if (fc == "Progman" || fc == "WorkerW" || fc == "Shell_TrayWnd" || fc == "Shell_SecondaryTrayWnd") return false; // escritorio / barra
                if (!IsAppWindow(fg)) return false;                 // 1.8.1: el foco lo tiene algo que no es una app
            }
            return true;
        }

        /// <summary>1.8.1: ¿es una ventana de app que McBar sigue (o un diálogo/ventana hija de una)?</summary>
        internal static bool IsAppWindow(IntPtr h)
        {
            if (h == IntPtr.Zero) return false;
            var owner = Win32.GetAncestor(h, 3 /*GA_ROOTOWNER*/);
            foreach (var w in App.Tracker.Windows)
                if (w.Hwnd == h || w.Hwnd == owner) return true;
            return false;
        }

        // ================== Menús ==================

        private void OpenMenu(Button owner, ContextMenu cm)
        {
            cm.PlacementTarget = owner;
            cm.Placement = _statusOnly ? PlacementMode.Top : PlacementMode.Bottom; // 1.9.105: Solo Dock abre hacia arriba
            cm.HorizontalOffset = -18; // 1.6.0: margen nuevo del menú
            cm.VerticalOffset = _statusOnly ? 13 : -13;
            owner.Tag = "open";
            PopupGuard.Attach(cm);
            cm.Closed += (_, _) => owner.Tag = null;
            cm.IsOpen = true;
        }

        private static MenuItem Mi(string header, Action action, string? gesture = null, bool enabled = true)
        {
            var mi = new MenuItem { Header = header, IsEnabled = enabled };
            if (gesture != null) mi.InputGestureText = gesture;
            mi.Click += (_, _) => action();
            return mi;
        }

        private static MenuItem Info(string header) => new MenuItem { Header = header, IsEnabled = false };

        private void Keys(params ushort[] keys) => WindowOps.SendChordTo(Target, keys);

        private ContextMenu BuildSystemMenu()
        {
            var cm = new ContextMenu();
            cm.Items.Add(Mi("Acerca de este equipo", () => Launcher.Open("ms-settings:about")));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Configuración del sistema…", () => Launcher.Open("ms-settings:")));
            cm.Items.Add(Mi("Preferencias de McBar…", App.OpenSettings));
            cm.Items.Add(Mi("Acerca de McBar", App.ShowAbout));
            cm.Items.Add(Mi("Copiar texto de la pantalla (OCR)", () => Core.LiveText.Start())); // 1.9.24
            cm.Items.Add(Mi("Leer en voz alta la selección", () => Core.Speaker.Toggle())); // 1.9.26
            cm.Items.Add(Mi("Visor de emojis", () => Panels.EmojiViewer.Toggle())); // 1.9.27
            cm.Items.Add(Mi("Protector de pantalla", () => Panels.ScreenSaverWindow.Show())); // 1.9.27
            // 1.9.18: abre el registro para diagnóstico (p. ej. problemas con el área de notificaciones)
            cm.Items.Add(Mi("Abrir registro (diagnóstico)", () =>
            {
                try
                {
                    var log = System.IO.Path.Combine(Core.SettingsStore.Folder, "mcbar.log");
                    if (System.IO.File.Exists(log)) Launcher.Launch(log);
                    else Launcher.Open(Core.SettingsStore.Folder);
                }
                catch { Launcher.Open(Core.SettingsStore.Folder); }
            }));
            // 1.9.91: opciones de McBar que antes estaban en el ícono de la bandeja
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Bandeja", () => Panels.ShelfWindow.Toggle())); // 1.9.82
            cm.Items.Add(Mi("Letras", () => Panels.LyricsWindow.Toggle())); // 1.9.84
            cm.Items.Add(Native.TrayMenu.BuildRegistryMenu()); // 1.9.81: apps de la bandeja
            var startWith = new MenuItem { Header = "Iniciar con Windows", IsCheckable = true, IsChecked = Core.SettingsStore.Current.StartWithWindows };
            startWith.Click += (_, _) =>
            {
                var s = Core.SettingsStore.Current;
                s.StartWithWindows = !s.StartWithWindows;
                Core.SettingsStore.Save();
                Core.SystemInfo.SetStartWithWindows(s.StartWithWindows);
            };
            cm.Items.Add(startWith);
            if (App.IsTrying) cm.Items.Add(Mi("Instalar McBar…", App.InstallNow)); // 1.8.8: se está probando sin instalar
            cm.Items.Add(new Separator());
            // 1.3.0: perfiles y modo juego
            var prof = SettingsStore.Current.Profiles;
            if (prof.Count > 0)
            {
                var sub = new MenuItem { Header = "Perfil" };
                foreach (var p in prof)
                {
                    var name = p.Name;
                    var mi = Mi(name, () => App.UseProfile(name));
                    mi.IsCheckable = true;
                    mi.IsChecked = name == SettingsStore.Current.ActiveProfile;
                    sub.Items.Add(mi);
                }
                cm.Items.Add(sub);
            }
            var game = Mi("Modo juego", GameMode.Toggle);
            game.IsCheckable = true;
            game.IsChecked = GameMode.On;
            cm.Items.Add(game);
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Forzar salida…", () => Launcher.Launch("taskmgr.exe"), "Ctrl+Mayús+Esc"));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Suspender", Launcher.Sleep));
            cm.Items.Add(Mi("Reiniciar…", () =>
            {
                if (McDialog.Confirm("¿Querés reiniciar el equipo ahora?", "Las apps abiertas se van a cerrar.", "Reiniciar")) Launcher.Restart();
            }));
            cm.Items.Add(Mi("Apagar…", () =>
            {
                if (McDialog.Confirm("¿Querés apagar el equipo ahora?", "Las apps abiertas se van a cerrar.", "Apagar")) Launcher.Shutdown();
            }));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Bloquear pantalla", Launcher.Lock, "Win+L"));
            cm.Items.Add(Mi("Cerrar sesión…", () =>
            {
                if (McDialog.Confirm("¿Querés cerrar la sesión?", "Las apps abiertas se van a cerrar.", "Cerrar sesión")) Launcher.LogOff();
            }));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Salir de McBar", () =>
            {
                if (McDialog.Confirm("¿Salir de McBar?", "Se va a volver a mostrar la barra de tareas de Windows.", "Salir")) App.Quit();
            }));
            return cm;
        }

        private ContextMenu BuildAppMenu()
        {
            var cm = new ContextMenu();
            var name = AppNameText.Text;
            var target = Target;
            var sameApp = App.Tracker.Windows.Where(w => SameApp(w.Hwnd, target)).Select(w => w.Hwnd).ToList();
            bool hasApp = target != IntPtr.Zero && sameApp.Count > 0;
            cm.Items.Add(Mi($"Ocultar {name}", () => { foreach (var h in sameApp) WindowOps.Minimize(h); }, null, hasApp));
            cm.Items.Add(Mi("Ocultar otros", () =>
            {
                foreach (var w in App.Tracker.Windows) if (!sameApp.Contains(w.Hwnd)) WindowOps.Minimize(w.Hwnd);
            }, null, hasApp));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi($"Salir de {name}", () => { foreach (var h in sameApp) WindowOps.Close(h); }, "Alt+F4", hasApp));
            return cm;
        }

        private static bool SameApp(IntPtr a, IntPtr b)
        {
            if (a == IntPtr.Zero || b == IntPtr.Zero) return false;
            var wa = App.Tracker.Windows.FirstOrDefault(w => w.Hwnd == a);
            var wb = App.Tracker.Windows.FirstOrDefault(w => w.Hwnd == b);
            return wa != null && wb != null && wa.PrimaryKey == wb.PrimaryKey;
        }

        private ContextMenu BuildFileMenu()
        {
            const ushort C = WindowOps.VK_CONTROL, S = WindowOps.VK_SHIFT;
            bool ok = Target != IntPtr.Zero;
            var cm = new ContextMenu();
            cm.Items.Add(Mi("Nueva ventana", () => Keys(C, 0x4E), "Ctrl+N", ok));
            cm.Items.Add(Mi("Abrir…", () => Keys(C, 0x4F), "Ctrl+O", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Guardar", () => Keys(C, 0x53), "Ctrl+S", ok));
            cm.Items.Add(Mi("Guardar como…", () => Keys(C, S, 0x53), "Ctrl+Mayús+S", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Imprimir…", () => Keys(C, 0x50), "Ctrl+P", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Cerrar ventana", () => WindowOps.Close(Target), "Alt+F4", ok));
            return cm;
        }

        private ContextMenu BuildEditMenu()
        {
            const ushort C = WindowOps.VK_CONTROL;
            bool ok = Target != IntPtr.Zero;
            var cm = new ContextMenu();
            cm.Items.Add(Mi("Deshacer", () => Keys(C, 0x5A), "Ctrl+Z", ok));
            cm.Items.Add(Mi("Rehacer", () => Keys(C, 0x59), "Ctrl+Y", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Cortar", () => Keys(C, 0x58), "Ctrl+X", ok));
            cm.Items.Add(Mi("Copiar", () => Keys(C, 0x43), "Ctrl+C", ok));
            cm.Items.Add(Mi("Pegar", () => Keys(C, 0x56), "Ctrl+V", ok));
            cm.Items.Add(Mi("Seleccionar todo", () => Keys(C, 0x41), "Ctrl+A", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Buscar…", () => Keys(C, 0x46), "Ctrl+F", ok));
            cm.Items.Add(Mi("Emojis y símbolos", () => Keys(WindowOps.VK_LWIN, 0xBE /* . */), "Win+.", ok));
            return cm;
        }

        private ContextMenu BuildViewMenu()
        {
            const ushort C = WindowOps.VK_CONTROL;
            bool ok = Target != IntPtr.Zero;
            var cm = new ContextMenu();
            cm.Items.Add(Mi("Pantalla completa", () => Keys(WindowOps.VK_F11), "F11", ok));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Acercar", () => Keys(C, WindowOps.VK_OEM_PLUS), "Ctrl++", ok));
            cm.Items.Add(Mi("Alejar", () => Keys(C, WindowOps.VK_OEM_MINUS), "Ctrl+-", ok));
            cm.Items.Add(Mi("Tamaño real", () => Keys(C, 0x30), "Ctrl+0", ok));
            return cm;
        }

        private ContextMenu BuildWindowMenu()
        {
            bool ok = Target != IntPtr.Zero;
            var cm = new ContextMenu();
            cm.Items.Add(Mi("Minimizar", () => WindowOps.Minimize(Target), null, ok));
            cm.Items.Add(Mi("Zoom", () => WindowOps.ToggleZoom(Target), null, ok));
            cm.Items.Add(new Separator());
            // 1.0.0: mosaico, como "Mover y cambiar tamaño" de macOS Sequoia
            var t = Target;
            var tile = new MenuItem { Header = "Mover y cambiar tamaño", IsEnabled = ok };
            foreach (var (header, layout, keys) in new (string, TileLayout, string?)[]
            {
                ("Mitad izquierda", TileLayout.Left, "Ctrl+Alt+←"), ("Mitad derecha", TileLayout.Right, "Ctrl+Alt+→"),
                ("Mitad de arriba", TileLayout.Top, "Ctrl+Alt+↑"), ("Mitad de abajo", TileLayout.Bottom, "Ctrl+Alt+↓"),
                ("Arriba a la izquierda", TileLayout.TopLeft, "Ctrl+Alt+U"), ("Arriba a la derecha", TileLayout.TopRight, "Ctrl+Alt+I"),
                ("Abajo a la izquierda", TileLayout.BottomLeft, "Ctrl+Alt+J"), ("Abajo a la derecha", TileLayout.BottomRight, "Ctrl+Alt+K"),
                ("Tercio izquierdo", TileLayout.LeftThird, null), ("Tercio del medio", TileLayout.CenterThird, null), ("Tercio derecho", TileLayout.RightThird, null),
                ("Dos tercios a la izquierda", TileLayout.LeftTwoThirds, null), ("Dos tercios a la derecha", TileLayout.RightTwoThirds, null),
                ("Llenar", TileLayout.Fill, "Ctrl+Alt+Enter"), ("Centrar", TileLayout.Center, "Ctrl+Alt+C")
            })
            {
                var l = layout;
                tile.Items.Add(Mi(header, () => WindowTiler.Apply(t, l), keys));
                if (l == TileLayout.Bottom || l == TileLayout.BottomRight || l == TileLayout.RightTwoThirds) tile.Items.Add(new Separator());
            }
            tile.Items.Add(new Separator());
            tile.Items.Add(Mi("Volver al tamaño anterior", () => WindowTiler.Restore(t), "Ctrl+Alt+Retroceso", WindowTiler.CanRestore(t)));
            cm.Items.Add(tile);
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Todas las ventanas", () => App.ToggleMissionControl(_monitor), "Win+Tab"));
            cm.Items.Add(Mi("Mostrar escritorio", () => WindowOps.SendChord(WindowOps.VK_LWIN, 0x44 /* D */), "Win+D"));
            return cm;
        }

        private ContextMenu BuildHelpMenu()
        {
            bool ok = Target != IntPtr.Zero;
            var cm = new ContextMenu();
            cm.Items.Add(Mi($"Ayuda de {AppNameText.Text}", () => Keys(WindowOps.VK_F1), "F1", ok));
            cm.Items.Add(Mi("Ayuda de Windows", () => Launcher.Open("ms-contact-support:")));
            return cm;
        }

        private ContextMenu BuildNetworkMenu()
        {
            var (kind, name) = SystemInfo.Network();
            var cm = new ContextMenu();
            cm.Items.Add(Info(kind switch
            {
                NetKind.Wifi => $"Wi-Fi: conectado ({name})",
                NetKind.Ethernet => $"Ethernet: conectado ({name})",
                NetKind.Other => $"Conectado ({name})",
                _ => "Sin conexión"
            }));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Mostrar redes disponibles", () => Launcher.Open("ms-availablenetworks:")));
            cm.Items.Add(Mi("Configuración de red…", () => Launcher.Open("ms-settings:network")));
            return cm;
        }

        private ContextMenu BuildBatteryMenu()
        {
            var b = SystemInfo.Battery();
            var cm = new ContextMenu();
            cm.Items.Add(Info($"Batería: {b.Percent} %"));
            cm.Items.Add(Info(b.Charging ? "Conectada a la corriente" : "Usando la batería"));
            cm.Items.Add(new Separator());
            cm.Items.Add(Mi("Configuración de batería…", () => Launcher.Open("ms-settings:batterysaver")));
            return cm;
        }

        private void ShowVolumePopup()
        {
            var vol = CoreAudio.GetVolume();
            if (vol == null) return;

            var title = new TextBlock { Text = "Sonido", FontWeight = FontWeights.SemiBold, Margin = new Thickness(2, 0, 0, 10) };
            title.SetResourceReference(TextBlock.ForegroundProperty, "Mc.Text");
            var slider = new Slider { Minimum = 0, Maximum = 100, Value = vol.Value * 100, Width = 220 };
            slider.SetResourceReference(StyleProperty, "McSlider");
            slider.ValueChanged += (_, e) => { CoreAudio.SetVolume((float)(e.NewValue / 100.0)); RefreshVolumeGlyph(); };
            var settings = new Button { Content = "Configuración de sonido…", Margin = new Thickness(0, 12, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
            settings.SetResourceReference(StyleProperty, "McButton");

            var sp = new StackPanel();
            sp.Children.Add(title);
            sp.Children.Add(slider);
            sp.Children.Add(settings);

            var border = new Border
            {
                Margin = new Thickness(10),
                Padding = new Thickness(14),
                CornerRadius = new CornerRadius(12),
                BorderThickness = new Thickness(1),
                Child = sp,
                Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.35 }
            };
            border.SetResourceReference(Border.BackgroundProperty, "Mc.PanelBg");
            border.SetResourceReference(Border.BorderBrushProperty, "Mc.PanelBorder");

            var popup = new Popup
            {
                PlacementTarget = VolumeButton,
                Placement = PlacementMode.Bottom,
                HorizontalOffset = -120,
                VerticalOffset = -8,
                AllowsTransparency = true,
                StaysOpen = false,
                PopupAnimation = PopupAnimation.Fade,
                Child = border
            };
            settings.Click += (_, _) => { popup.IsOpen = false; Launcher.Open("ms-settings:sound"); };
            VolumeButton.Tag = "open";
            PopupGuard.Attach(popup);
            popup.Closed += (_, _) => { VolumeButton.Tag = null; App.ScheduleTrim(); };
            popup.IsOpen = true;
        }
    }
}

// McBar — Creado por Andrés Londero
// 1.9.90: notch (etapa 9). Una píldora chica bajo la barra, centrada en el monitor principal. Tres páginas:
// Ahora (hora y fecha), Música (la canción que suena) y Oración (próximo horario). Un clic pasa a la página siguiente.
// Se abre y se cierra desde el menú del ícono de McBar. No es un PanelWindow: no se cierra al perder el foco.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using McBar.Core;
using McBar.Native;

namespace McBar.Panels
{
    internal sealed class NotchWindow : Window
    {
        private const double WidthDip = 240;
        private const double HeightDip = 34;
        private static NotchWindow? _current;

        private readonly TextBlock _text;
        private readonly DispatcherTimer _tick;
        private NotchPage _page = NotchPage.Now;
        private DateTime _prayerDay = DateTime.MinValue;
        private System.Collections.Generic.List<PrayerTime> _prayers = new System.Collections.Generic.List<PrayerTime>();
        private bool _prayerLoading;

        /// <summary>Abre el notch si está cerrado, o lo cierra si ya está abierto.</summary>
        public static void Toggle()
        {
            if (_current != null) { _current.Close(); return; }
            _current = new NotchWindow();
            _current.Closed += (_, _) => _current = null;
            _current.Show();
        }

        private NotchWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = WidthDip;
            Height = HeightDip;
            SetResourceReference(FontFamilyProperty, "Mc.Font");
            FontSize = 13;

            _text = PanelWindow.Text("", 13, true);
            _text.HorizontalAlignment = HorizontalAlignment.Center;
            _text.VerticalAlignment = VerticalAlignment.Center;
            var card = new Border
            {
                CornerRadius = new CornerRadius(HeightDip / 2),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 0, 12, 0),
                Child = _text,
                Cursor = Cursors.Hand
            };
            card.SetResourceReference(Border.BackgroundProperty, "Mc.LabelBg");
            card.SetResourceReference(Border.BorderBrushProperty, "Mc.PanelBorder");
            card.MouseLeftButtonUp += (_, _) => { _page = NotchPages.Next(_page); Refresh(); };
            Content = card;

            SourceInitialized += (_, _) => WindowOps.MakeToolNoActivate(this);
            Loaded += (_, _) => PlaceTopCenter();

            _tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _tick.Tick += (_, _) => Refresh();
            _tick.Start();
            Refresh();
        }

        private void PlaceTopCenter()
        {
            var wa = SystemParameters.WorkArea;
            Left = (wa.Left + wa.Right) / 2 - WidthDip / 2;
            Top = wa.Top + 6;
        }

        private void Refresh()
        {
            switch (_page)
            {
                case NotchPage.Now:
                    var now = DateTime.Now;
                    _text.Text = now.ToString("HH:mm") + "  ·  " + now.ToString("ddd d MMM", new System.Globalization.CultureInfo("es-AR"));
                    break;
                case NotchPage.Music:
                    var info = ActivityHub.Media?.Current;
                    _text.Text = info == null || string.IsNullOrWhiteSpace(info.Title)
                        ? "Sin música"
                        : (string.IsNullOrWhiteSpace(info.Artist) ? info.Title : info.Title + " — " + info.Artist);
                    break;
                case NotchPage.Prayer:
                    _text.Text = PrayerLine();
                    break;
            }
        }

        private string PrayerLine()
        {
            var s = SettingsStore.Current;
            if (s.WeatherLat == null || s.WeatherLon == null) return "Sin horarios de oración";
            if (_prayerDay.Date != DateTime.Today && !_prayerLoading) LoadPrayers(s.WeatherLat.Value, s.WeatherLon.Value);
            var next = PrayerTimes.Next(_prayers, DateTime.Now.TimeOfDay);
            return next == null ? "Sin horarios de oración" : "Próximo: " + next.Name + " " + next.At.ToString(@"hh\:mm");
        }

        private async void LoadPrayers(double lat, double lon)
        {
            _prayerLoading = true;
            var day = DateTime.Today;
            var list = await PrayerTimes.GetAsync(lat, lon, day);
            _prayers = list;
            _prayerDay = day;
            _prayerLoading = false;
            Refresh();
        }

        protected override void OnClosed(EventArgs e)
        {
            _tick.Stop();
            base.OnClosed(e);
        }
    }
}

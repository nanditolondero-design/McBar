// McBar — Creado por Andrés Londero
// 1.9.84: Letras sincronizadas. Muestra las líneas de la canción que suena y resalta la que corresponde
// a la posición actual (LivePosition de MediaWatcher). Se abre y se cierra desde el menú del ícono de McBar.
// Como la bandeja, no es un PanelWindow: no se cierra al perder el foco.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using McBar.Core;
using McBar.Native;

namespace McBar.Panels
{
    internal sealed class LyricsWindow : Window
    {
        private const double WidthDip = 300;
        private static LyricsWindow? _current;

        private readonly MediaWatcher _media;
        private readonly bool _ownsMedia;
        private readonly Action<MediaInfo> _onTrack;
        private readonly StackPanel _lines = new StackPanel();
        private readonly TextBlock _empty;
        private readonly ScrollViewer _scroll;
        private readonly DispatcherTimer _tick;
        private readonly List<TextBlock> _views = new List<TextBlock>();
        private List<LyricLine> _lyrics = new List<LyricLine>();
        private string _key = "";
        private int _active = -2;

        /// <summary>Abre la ventana de letras si está cerrada, o la cierra si ya está abierta.</summary>
        public static void Toggle()
        {
            if (_current != null) { _current.Close(); return; }
            _current = new LyricsWindow();
            _current.Closed += (_, _) => _current = null;
            _current.Show();
        }

        private LyricsWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = WidthDip;
            SizeToContent = SizeToContent.Height;
            SetResourceReference(FontFamilyProperty, "Mc.Font");
            FontSize = 13;

            // Si la isla de medios no está activa, ActivityHub.Media es null: en ese caso esta ventana usa su propia instancia.
            _ownsMedia = ActivityHub.Media == null;
            _media = ActivityHub.Media ?? new MediaWatcher();
            if (_ownsMedia) _media.Start();

            _empty = PanelWindow.Text("Sin letras para esta canción", 12, false, true);
            _scroll = new ScrollViewer
            {
                MaxHeight = 320,
                VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
                Content = _lines
            };

            var sp = new StackPanel();
            sp.Children.Add(PanelWindow.Text("Letras", 13, true));
            sp.Children.Add(_empty);
            sp.Children.Add(_scroll);

            var card = new Border
            {
                CornerRadius = new CornerRadius(18),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14),
                Child = sp
            };
            card.SetResourceReference(Border.BackgroundProperty, "Mc.PanelCardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "Mc.PanelBorder");
            Content = card;

            SourceInitialized += (_, _) => WindowOps.MakeTool(this);
            Loaded += (_, _) => PlaceTopRight();

            _onTrack = _ => LoadCurrent(); // el evento llega en el hilo de la UI
            _media.TrackChanged += _onTrack;
            _tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _tick.Tick += (_, _) => Highlight();
            _tick.Start();
            LoadCurrent();
        }

        private void PlaceTopRight()
        {
            var wa = SystemParameters.WorkArea;
            Left = wa.Right - WidthDip - 12;
            Top = wa.Top + 12;
        }

        private async void LoadCurrent()
        {
            var info = _media.Current;
            string key = info == null ? "" : info.Title + "|" + info.Artist;
            _key = key;
            _lyrics = new List<LyricLine>();
            Rebuild();
            if (info == null || string.IsNullOrWhiteSpace(info.Title)) return;

            var lines = await Lyrics.GetAsync(info.Title, info.Artist, info.Duration);
            // Si mientras se buscaba cambió la canción, se descarta este resultado.
            if (key != _key) return;
            _lyrics = lines;
            Rebuild();
        }

        private void Rebuild()
        {
            _lines.Children.Clear();
            _views.Clear();
            _active = -2;
            bool none = _lyrics.Count == 0;
            _empty.Visibility = none ? Visibility.Visible : Visibility.Collapsed;
            _scroll.Visibility = none ? Visibility.Collapsed : Visibility.Visible;
            foreach (var line in _lyrics)
            {
                var tb = PanelWindow.Text(string.IsNullOrWhiteSpace(line.Text) ? " " : line.Text, 13, false);
                tb.Opacity = 0.45;
                tb.Margin = new Thickness(0, 3, 0, 3);
                _views.Add(tb);
                _lines.Children.Add(tb);
            }
            Highlight();
        }

        private void Highlight()
        {
            if (_lyrics.Count == 0) return;
            var info = _media.Current;
            if (info == null) return;
            int idx = Lyrics.IndexAt(_lyrics, info.LivePosition);
            if (idx == _active) return;

            if (_active >= 0 && _active < _views.Count) { _views[_active].Opacity = 0.45; _views[_active].FontWeight = FontWeights.Normal; }
            _active = idx;
            if (idx >= 0 && idx < _views.Count)
            {
                _views[idx].Opacity = 1.0;
                _views[idx].FontWeight = FontWeights.SemiBold;
                _views[idx].BringIntoView();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _tick.Stop();
            _media.TrackChanged -= _onTrack;
            if (_ownsMedia) { try { _media.Dispose(); } catch { } }
            base.OnClosed(e);
        }
    }
}

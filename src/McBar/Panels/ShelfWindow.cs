// McBar — Creado por Andrés Londero
// 1.9.82: Bandeja de archivos. Se suelta un archivo y queda guardada su ruta (no se copia ni se mueve).
// Para sacarlo, se arrastra la fila hacia cualquier ventana. Se abre y se cierra desde el menú del ícono de McBar.
// No es un PanelWindow a propósito: esos se cierran al perder el foco, y al arrastrar desde el Explorador perderían el foco.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using McBar.Core;
using McBar.Native;

namespace McBar.Panels
{
    internal sealed class ShelfWindow : Window
    {
        private const int MaxItems = 12;
        private const double WidthDip = 260;
        private static ShelfWindow? _current;
        private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions { WriteIndented = true };

        private readonly List<string> _items;
        private readonly StackPanel _list = new StackPanel();
        private readonly TextBlock _hint;
        private readonly Button _clear;

        private static string FilePath => Path.Combine(SettingsStore.Folder, "bandeja.json");

        /// <summary>Abre la bandeja si está cerrada, o la cierra si ya está abierta.</summary>
        public static void Toggle()
        {
            if (_current != null) { _current.Close(); return; }
            _current = new ShelfWindow();
            _current.Closed += (_, _) => _current = null;
            _current.Show();
        }

        private ShelfWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = WidthDip;
            SizeToContent = SizeToContent.Height;
            AllowDrop = true;
            SetResourceReference(FontFamilyProperty, "Mc.Font");
            FontSize = 13;

            _items = Load();

            var sp = new StackPanel();
            sp.Children.Add(PanelWindow.Text("Bandeja", 13, true));
            _hint = PanelWindow.Text("Soltá archivos acá", 12, false, true);
            sp.Children.Add(_hint);
            sp.Children.Add(new ScrollViewer
            {
                MaxHeight = 320,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = _list
            });
            _clear = new Button { Content = "Vaciar bandeja", Margin = new Thickness(0, 8, 0, 0), Padding = new Thickness(10, 4, 10, 4) };
            _clear.Click += (_, _) => { _items.Clear(); Save(); Refresh(); };
            sp.Children.Add(_clear);

            var card = new Border
            {
                CornerRadius = new CornerRadius(18),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12),
                Child = sp
            };
            card.SetResourceReference(Border.BackgroundProperty, "Mc.PanelCardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "Mc.PanelBorder");
            Content = card;

            DragOver += (_, e) =>
            {
                e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            };
            Drop += OnDrop;
            SourceInitialized += (_, _) => WindowOps.MakeTool(this);
            Loaded += (_, _) => PlaceTopRight();
            Refresh();
        }

        private void PlaceTopRight()
        {
            var wa = SystemParameters.WorkArea;
            Left = wa.Right - WidthDip - 12;
            Top = wa.Top + 12;
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            if (e.Data.GetData(DataFormats.FileDrop) is string[] files)
            {
                foreach (var f in files)
                {
                    if (_items.Any(x => string.Equals(x, f, StringComparison.OrdinalIgnoreCase))) continue;
                    _items.Insert(0, f); // lo más nuevo arriba
                }
                while (_items.Count > MaxItems) _items.RemoveAt(_items.Count - 1);
                Save();
                Refresh();
            }
            e.Handled = true;
        }

        private void Refresh()
        {
            _list.Children.Clear();
            bool empty = _items.Count == 0;
            _hint.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
            _clear.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
            foreach (var path in _items) _list.Children.Add(Row(path));
        }

        private UIElement Row(string path)
        {
            bool exists = File.Exists(path) || Directory.Exists(path);
            string name = Path.GetFileName(path.TrimEnd('\\', '/'));
            if (string.IsNullOrEmpty(name)) name = path;
            var row = new Border
            {
                Padding = new Thickness(6, 4, 6, 4),
                Margin = new Thickness(0, 2, 0, 2),
                CornerRadius = new CornerRadius(8),
                Background = Brushes.Transparent,
                Child = PanelWindow.Text(name, 12.5, false, !exists),
                ToolTip = path,
                Cursor = exists ? Cursors.Hand : Cursors.Arrow
            };
            // Arrastrar la fila hacia otra ventana: entrega la ruta del archivo (sin copiar nada de la bandeja).
            row.MouseMove += (_, e) =>
            {
                if (e.LeftButton != MouseButtonState.Pressed || !exists) return;
                var data = new DataObject(DataFormats.FileDrop, new[] { path });
                DragDrop.DoDragDrop(row, data, DragDropEffects.Copy | DragDropEffects.Move);
            };
            return row;
        }

        private static List<string> Load()
        {
            try
            {
                if (File.Exists(FilePath))
                    return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(FilePath)) ?? new List<string>();
            }
            catch (Exception ex) { Log.Write("Bandeja: no se pudo leer: " + ex.Message); }
            return new List<string>();
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsStore.Folder);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(_items, JsonOpts));
            }
            catch (Exception ex) { Log.Write("Bandeja: no se pudo guardar: " + ex.Message); }
        }
    }
}

// McBar — Creado por Andrés Londero
// Avisos (notificaciones) de Windows para mostrarlos en la isla.
//
// Plan A: el "lector de notificaciones" oficial de Windows (pide permiso la primera vez). Windows solo lo
//         habilita para algunas apps; si no está disponible...
// Plan B: cuando Windows muestra el cartelito de una notificación, McBar lee su texto con la
//         accesibilidad de Windows (UI Automation), igual que un lector de pantalla.
// El cartelito de Windows se sigue mostrando: McBar solo lo repite en la isla.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace McBar.Core
{
    public sealed class NotificationInfo
    {
        public string App { get; init; } = "";
        public string Title { get; init; } = "";
        public string Body { get; init; } = "";
        public ImageSource? Icon { get; init; }
        /// <summary>1.9.58: identificador de la app en Windows (para abrirla al tocar el aviso). Vacío si no se supo.</summary>
        public string AppId { get; init; } = "";
    }

    internal sealed class NotificationWatcher : IDisposable
    {
        private readonly Dispatcher _ui;
        private UserNotificationListener? _listener;
        private bool _usingListener;
        private DateTime _lastToast = DateTime.MinValue;
        private string _lastText = "";

        /// <summary>Llegó una notificación (en el hilo de la interfaz).</summary>
        public event Action<NotificationInfo>? Notified;

        /// <summary>"Lector oficial", "Lectura de pantalla" o "No disponible" (se muestra en Preferencias).</summary>
        public string Mode { get; private set; } = "Iniciando…";

        public NotificationWatcher() => _ui = Dispatcher.CurrentDispatcher;

        public async void Start()
        {
            try { if (AppCatalog.Cached == null) _ = AppCatalog.LoadAsync(); } catch { } // 1.9.65: para saber qué app abrir
            try
            {
                _listener = UserNotificationListener.Current;
                var access = await _listener.RequestAccessAsync();
                if (access == UserNotificationListenerAccessStatus.Allowed)
                {
                    _listener.NotificationChanged += OnListenerChanged;
                    _usingListener = true;
                    Mode = "Lector oficial de Windows";
                    return;
                }
            }
            catch (Exception ex) { Log.Write("Notificaciones (plan A no disponible): " + ex.Message); }
            _usingListener = false;
            Mode = "Lectura de los avisos en pantalla";
        }

        // ---------- Plan A ----------

        private void OnListenerChanged(UserNotificationListener sender, UserNotificationChangedEventArgs args)
        {
            if (args.ChangeKind != UserNotificationChangedKind.Added) return;
            try
            {
                var n = sender.GetNotification(args.UserNotificationId);
                if (n == null) return;
                var binding = n.Notification?.Visual?.GetBinding(KnownNotificationBindings.ToastGeneric);
                var texts = binding?.GetTextElements().Select(t => t.Text).Where(t => !string.IsNullOrWhiteSpace(t)).ToList() ?? new List<string>();
                string app = n.AppInfo?.DisplayInfo?.DisplayName ?? "";
                string appId = n.AppInfo?.AppUserModelId ?? "";
                if (SettingsStore.Current.HideWindowsToasts) HideToastsSoon();
                _ = PublishAsync(app, texts, n.AppInfo?.DisplayInfo, appId);
            }
            catch (Exception ex) { Log.Write("Notificaciones: " + ex.Message); }
        }

        private async Task PublishAsync(string app, List<string> texts, Windows.ApplicationModel.AppDisplayInfo? info, string appId)
        {
            ImageSource? icon = null;
            try
            {
                if (info != null)
                {
                    var stream = await info.GetLogo(new Windows.Foundation.Size(48, 48)).OpenReadAsync();
                    using var st = stream.AsStreamForRead();
                    var ms = new MemoryStream();
                    await st.CopyToAsync(ms);
                    ms.Position = 0;
                    var bi = new BitmapImage();
                    bi.BeginInit(); bi.CacheOption = BitmapCacheOption.OnLoad; bi.StreamSource = ms; bi.EndInit(); bi.Freeze();
                    icon = bi;
                }
            }
            catch { }
            var ni = new NotificationInfo
            {
                App = app,
                Title = texts.Count > 0 ? texts[0] : app,
                Body = string.Join(" ", texts.Skip(1)),
                Icon = icon,
                AppId = appId
            };
            _ = _ui.BeginInvoke(new Action(() => Notified?.Invoke(ni)));
        }

        // ---------- Plan B ----------

        /// <summary>Llamar cuando aparece una ventana de primer nivel (WindowTracker avisa).</summary>
        public void OnWindowShown(IntPtr hwnd, string cls)
        {
            if (_usingListener || cls != "Windows.UI.Core.CoreWindow") return;
            var proc = ProcessName(hwnd);
            if (!proc.Equals("ShellExperienceHost", StringComparison.OrdinalIgnoreCase)) return;
            if ((DateTime.Now - _lastToast).TotalMilliseconds < 300) return;
            _lastToast = DateTime.Now;
            Task.Run(async () =>
            {
                // Leer lo antes posible (cada 100 ms, hasta ~1 s) para poder esconder el cartelito de Windows enseguida.
                var texts = new List<string>();
                for (int attempt = 0; attempt < 9 && texts.Count == 0; attempt++)
                {
                    await Task.Delay(attempt == 0 ? 40 : 60);
                    try { texts = ReadTexts(AutomationElement.FromHandle(hwnd)); } catch { }
                }
                if (texts.Count == 0) return;
                if (SettingsStore.Current.HideWindowsToasts) KeepHidden(hwnd);
                var all = string.Join("|", texts);
                if (all == _lastText) return;
                _lastText = all;
                string app = texts.Count > 2 ? texts[0] : "";
                string appId = "";
                try
                {
                    // 1.9.65: sin lector oficial no se sabe qué app mandó el aviso: se deduce del nombre de la app, o de otros
                    // textos del cartelito (logo, atribución) que no son el título ni el cuerpo.
                    if (app.Length == 0)
                    {
                        var extra = ReadAllNames(hwnd).Where(n => !texts.Contains(n));
                        var hit = AppCatalog.MatchIn(extra);
                        if (hit != null) app = hit.Name;
                    }
                    var cat = app.Length > 0 ? AppCatalog.Find(app) : null;
                    if (cat != null) { appId = AppCatalog.IdOf(cat); if (app.Length < 3) app = cat.Name; }
                }
                catch { }
                var ni = new NotificationInfo
                {
                    App = app,
                    Title = texts.Count > 2 ? texts[1] : texts[0],
                    Body = string.Join(" ", texts.Skip(texts.Count > 2 ? 2 : 1)),
                    AppId = appId
                };
                _ = _ui.BeginInvoke(new Action(() => Notified?.Invoke(ni)));
            });
        }

        /// <summary>1.9.58: Windows vuelve a mostrar el cartelito unos segundos; se lo esconde de nuevo mientras dure.</summary>
        private static void KeepHidden(IntPtr hwnd)
        {
            HideToast(hwnd);
            Task.Run(async () =>
            {
                for (int i = 0; i < 80; i++)
                {
                    await Task.Delay(75);
                    try
                    {
                        if (!Native.Win32.IsWindow(hwnd)) return;
                        if (Native.Win32.IsWindowVisible(hwnd)) HideToast(hwnd);
                    }
                    catch { return; }
                }
            });
        }

        /// <summary>1.9.58: con el lector oficial (plan A) también se esconde el cartelito de Windows.</summary>
        private static void HideToastsSoon()
        {
            Task.Run(async () =>
            {
                for (int i = 0; i < 60; i++)
                {
                    try
                    {
                        Native.Win32.EnumWindows((h, _) =>
                        {
                            if (!Native.Win32.IsWindowVisible(h)) return true;
                            if (Native.WindowOps.GetClass(h) != "Windows.UI.Core.CoreWindow") return true;
                            if (ProcessName(h).Equals("ShellExperienceHost", StringComparison.OrdinalIgnoreCase)) HideToast(h);
                            return true;
                        }, IntPtr.Zero);
                    }
                    catch { }
                    await Task.Delay(75);
                }
            });
        }

        private static List<string> ReadAllNames(IntPtr hwnd)
        {
            try
            {
                var el = AutomationElement.FromHandle(hwnd);
                var l = el.FindAll(TreeScope.Descendants, Condition.TrueCondition).Cast<AutomationElement>()
                    .Select(e => e.Current.Name?.Trim() ?? "").Where(t => t.Length > 0).Distinct().Take(40).ToList();
                var self = el.Current.Name?.Trim();
                if (!string.IsNullOrEmpty(self)) l.Add(self);
                return l;
            }
            catch { return new List<string>(); }
        }

        private static List<string> ReadTexts(AutomationElement el)
        {
            var texts = el.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text))
                .Cast<AutomationElement>()
                .Select(e => e.Current.Name?.Trim() ?? "")
                .Where(t => t.Length > 0)
                .Distinct()
                .Take(4)
                .ToList();
            if (texts.Count == 0)
            {
                var name = el.Current.Name?.Trim();
                if (!string.IsNullOrEmpty(name)) texts.Add(name);
            }
            return texts;
        }

        /// <summary>Esconde el cartelito de Windows (McBar ya lo muestra a su manera). Experimental.</summary>
        private static void HideToast(IntPtr hwnd)
        {
            try
            {
                Native.Win32.SetWindowPos(hwnd, IntPtr.Zero, -32000, -32000, 0, 0,
                    Native.Win32.SWP_NOSIZE | Native.Win32.SWP_NOZORDER | Native.Win32.SWP_NOACTIVATE);
                Native.Win32.ShowWindow(hwnd, Native.Win32.SW_HIDE);
            }
            catch { }
        }

        private static string ProcessName(IntPtr hwnd)
        {
            try
            {
                using var p = System.Diagnostics.Process.GetProcessById((int)Native.Win32.ProcessOf(hwnd));
                return p.ProcessName;
            }
            catch { return ""; }
        }

        public void Dispose()
        {
            try { if (_listener != null && _usingListener) _listener.NotificationChanged -= OnListenerChanged; } catch { }
        }
    }
}

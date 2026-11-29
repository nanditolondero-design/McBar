// McBar — Creado por Andrés Londero
// 1.9.58: al tocar un aviso se abre la app que lo mandó.
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using McBar.Native;

namespace McBar.Core
{
    public static class NotificationOpen
    {
        /// <summary>Trae al frente la ventana de la app; si no está abierta, la inicia con su identificador de Windows.</summary>
        public static void Activate(string app, string appId)
        {
            try
            {
                var w = FindWindowOf(app);
                if (w != null) { WindowOps.Activate(w.Hwnd); return; }
                if (string.IsNullOrWhiteSpace(appId)) return;
                Task.Run(() =>
                {
                    try { Process.Start(new ProcessStartInfo("explorer.exe", "shell:AppsFolder\\" + appId) { UseShellExecute = false }); }
                    catch (Exception ex) { Log.Write("Aviso: no se pudo abrir " + app + ": " + ex.Message); }
                });
            }
            catch (Exception ex) { Log.Write("Aviso: " + ex.Message); }
        }

        public static TrackedWindow? FindWindowOf(string app)
        {
            if (string.IsNullOrWhiteSpace(app)) return null;
            foreach (var w in App.Tracker.Windows)
            {
                var name = App.Tracker.AppNameFor(w.Hwnd);
                if (name.Length < 3) continue;
                if (name.Equals(app, StringComparison.OrdinalIgnoreCase) ||
                    name.Contains(app, StringComparison.OrdinalIgnoreCase) ||
                    app.Contains(name, StringComparison.OrdinalIgnoreCase))
                    return w;
            }
            return null;
        }
    }
}

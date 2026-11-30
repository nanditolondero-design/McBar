// McBar — Creado por Andrés Londero
// 1.9.91: menú "Apps de la bandeja" (1.9.81). Antes vivía en el ícono propio de la bandeja; ahora lo usa el menú del botón de McBar.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace McBar.Native
{
    internal static class TrayMenu
    {
        private const int MaxRegistryApps = 40;

        /// <summary>Apps que Windows recuerda como apps de bandeja (registro), con si están corriendo.</summary>
        public static MenuItem BuildRegistryMenu()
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

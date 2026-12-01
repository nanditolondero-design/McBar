// McBar — Creado por Andrés Londero
// 1.9.94: páginas de la píldora de la isla. La rueda del mouse sobre la píldora alterna entre Ahora y Oración.
// Antes era un notch aparte (1.9.90); se quitó porque la idea era que las funciones vivieran en la píldora.
namespace McBar.Core
{
    public enum NotchPage { Now, Prayer }

    public static class NotchPages
    {
        /// <summary>Página siguiente: Ahora ↔ Oración.</summary>
        public static NotchPage Next(NotchPage page) => page == NotchPage.Now ? NotchPage.Prayer : NotchPage.Now;
    }
}

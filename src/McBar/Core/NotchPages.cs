// McBar — Creado por Andrés Londero
// 1.9.90: páginas del notch (etapa 9). Pura: el orden y la rotación se prueban sin ventanas.
namespace McBar.Core
{
    public enum NotchPage { Now, Music, Prayer }

    public static class NotchPages
    {
        /// <summary>Página siguiente en el orden Ahora → Música → Oración → Ahora.</summary>
        public static NotchPage Next(NotchPage page) => page switch
        {
            NotchPage.Now => NotchPage.Music,
            NotchPage.Music => NotchPage.Prayer,
            _ => NotchPage.Now
        };
    }
}

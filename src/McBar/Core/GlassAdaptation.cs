// McBar — Creado por Andrés Londero
// 1.9.87: lógica del vidrio reactivo (etapa 10). Pura, sin ventanas: mide la luminosidad de una zona de
// pantalla y decide si el fondo es oscuro o claro. Tiene histéresis: no cambia por debajo de 0,42 ni por
// encima de 0,58, así el vidrio no parpadea cuando el fondo tiene una franja de brillo intermedio.
using System;

namespace McBar.Core
{
    public static class GlassAdaptation
    {
        public const double DarkBelow = 0.42;
        public const double LightAbove = 0.58;

        /// <summary>Luminosidad media 0..1 de píxeles BGRA (4 bytes por píxel, sin relleno de fila). Muestrea 1 de cada 4 píxeles.</summary>
        public static double Luminance(byte[] bgra, int width, int height)
        {
            if (bgra == null || width <= 0 || height <= 0) return 0;
            long sum = 0;
            int n = 0;
            int total = width * height;
            for (int p = 0; p < total; p += 4)
            {
                int i = p * 4;
                if (i + 2 >= bgra.Length) break;
                double l = 0.0722 * bgra[i] + 0.7152 * bgra[i + 1] + 0.2126 * bgra[i + 2]; // BT.709 sobre B,G,R
                sum += (long)Math.Round(l);
                n++;
            }
            return n == 0 ? 0 : sum / (double)n / 255.0;
        }

        /// <summary>Nuevo estado "fondo oscuro" según el estado anterior y la luminosidad medida (con histéresis).</summary>
        public static bool Decide(bool darkBackground, double luminance)
        {
            if (darkBackground) return !(luminance > LightAbove);
            return luminance < DarkBelow;
        }
    }
}

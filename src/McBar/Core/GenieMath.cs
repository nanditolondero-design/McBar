// McBar — Creado por Andrés Londero
// 1.9.85: matemática del efecto genio (etapa 8). Pura, sin ventanas, para poder probarla.
// Lo que hace: la ventana se achica y se mueve hacia el destino (centro inferior del monitor),
// con desaceleración, y se desvanece al final. No deforma la imagen en curva: DWM dibuja la miniatura
// en un rectángulo, así que el efecto es de achicar y desplazar, no de pliegue real.
using System;

namespace McBar.Core
{
    public readonly record struct PixelRect(int X, int Y, int W, int H);

    public static class GenieMath
    {
        public const int DurationMs = 380;
        public const int TargetW = 96;
        public const int TargetH = 48;

        /// <summary>Progreso lineal 0..1 según el tiempo transcurrido.</summary>
        public static double Progress(double elapsedMs) => Math.Clamp(elapsedMs / DurationMs, 0, 1);

        /// <summary>Desaceleración cúbica: empieza rápido y termina suave.</summary>
        public static double EaseOut(double t)
        {
            t = Math.Clamp(t, 0, 1);
            return 1 - Math.Pow(1 - t, 3);
        }

        /// <summary>Interpola de un rectángulo a otro con t ya suavizado (0 = origen, 1 = destino).</summary>
        public static PixelRect Lerp(PixelRect from, PixelRect to, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return new PixelRect(
                (int)Math.Round(from.X + (to.X - from.X) * t),
                (int)Math.Round(from.Y + (to.Y - from.Y) * t),
                Math.Max(1, (int)Math.Round(from.W + (to.W - from.W) * t)),
                Math.Max(1, (int)Math.Round(from.H + (to.H - from.H) * t)));
        }

        /// <summary>Opacidad 0..255: se mantiene casi entera y se desvanece en el último tercio.</summary>
        public static byte Opacity(double t)
        {
            t = Math.Clamp(t, 0, 1);
            if (t <= 0.66) return 255;
            return (byte)Math.Round(255 * (1 - (t - 0.66) / 0.34));
        }

        /// <summary>Destino: centro inferior del área de trabajo del monitor, a 40 px del borde inferior.</summary>
        public static PixelRect TargetFor(int workLeft, int workTop, int workRight, int workBottom)
        {
            int cx = (workLeft + workRight) / 2;
            return new PixelRect(cx - TargetW / 2, workBottom - TargetH - 40, TargetW, TargetH);
        }
    }
}

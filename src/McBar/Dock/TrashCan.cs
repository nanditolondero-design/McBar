// McBar — Creado por Andrés Londero
// 1.9.72: papelera animada del Dock. 1.9.73: aspecto más realista (bote metálico con volumen: gradientes, boca
// elíptica y tapa con relieve) en vez del dibujo plano "caricatura".
//   - vacía  → tapa cerrada
//   - llena  → tapa a medio cerrar y un papel asomando
//   - al acercar un archivo (o arrastrar algo a la papelera) → la tapa se abre con un rebote tipo gota
// Todo con animaciones suaves sobre el ángulo de la tapa. Escala sola al tamaño del ícono (Viewbox).
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace McBar.Dock
{
    internal sealed class TrashCan : Viewbox
    {
        private readonly RotateTransform _lid = new RotateTransform(0, 26, 28); // bisagra atrás-izquierda de la tapa
        private readonly ScaleTransform _squash = new ScaleTransform(1, 1, 50, 92);
        private readonly RotateTransform _tilt = new RotateTransform(0); // 1.9.78: se tumba al arrastrarla fuera del Dock
        private readonly ScaleTransform _tiltScale = new ScaleTransform(1, 1); // 1.9.79: se achica un poco al tumbarse para quedar dentro del Dock
        private readonly UIElement _paper;
        private bool _full;
        private bool _open;

        private const double Closed = 0;
        private const double Ajar = -14;   // a medio cerrar (llena)
        private const double Open = -74;   // abierta

        public TrashCan()
        {
            Stretch = Stretch.Uniform;
            var canvas = new Canvas { Width = 100, Height = 100 };

            // ----- metal: gradientes que dan la curva del cilindro -----
            var metal = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0), EndPoint = new Point(1, 0),
                GradientStops =
                {
                    new GradientStop(Color.FromRgb(0xB9, 0xBF, 0xC7), 0.00),
                    new GradientStop(Color.FromRgb(0xEE, 0xF1, 0xF4), 0.22),
                    new GradientStop(Color.FromRgb(0xCF, 0xD4, 0xDA), 0.50),
                    new GradientStop(Color.FromRgb(0xF2, 0xF4, 0xF6), 0.74),
                    new GradientStop(Color.FromRgb(0xA7, 0xAD, 0xB6), 1.00),
                }
            };
            metal.Freeze();
            var metalLid = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0), EndPoint = new Point(1, 0),
                GradientStops =
                {
                    new GradientStop(Color.FromRgb(0xC4, 0xCA, 0xD1), 0.00),
                    new GradientStop(Color.FromRgb(0xF6, 0xF8, 0xFA), 0.30),
                    new GradientStop(Color.FromRgb(0xD7, 0xDC, 0xE1), 0.60),
                    new GradientStop(Color.FromRgb(0xAE, 0xB4, 0xBC), 1.00),
                }
            };
            metalLid.Freeze();
            Brush edge = Frozen(Color.FromRgb(0x82, 0x89, 0x92));
            Brush innerMouth = new LinearGradientBrush(Color.FromRgb(0x3A, 0x3E, 0x44), Color.FromRgb(0x62, 0x67, 0x6E), 90);

            // sombra en el piso
            var shadow = new Ellipse { Width = 54, Height = 10, Fill = Frozen(Color.FromArgb(0x33, 0, 0, 0)) };
            Canvas.SetLeft(shadow, 23); Canvas.SetTop(shadow, 90);
            canvas.Children.Add(shadow);

            // ----- cuerpo (cilindro un poco cónico) con el "squash" al abrir -----
            var bodyG = new TransformGroup(); bodyG.Children.Add(_squash);
            var body = new Path
            {
                Fill = metal, Stroke = edge, StrokeThickness = 1.4, StrokeLineJoin = PenLineJoin.Round,
                Data = Geometry.Parse("M 26,36 L 74,36 L 70,88 Q 69,93 50,93 Q 31,93 30,88 Z"),
                RenderTransform = _squash,
            };
            canvas.Children.Add(body);

            // boca (elipse oscura) para dar profundidad
            var mouth = new Ellipse { Width = 48, Height = 13, Fill = innerMouth, Stroke = edge, StrokeThickness = 1.2, RenderTransform = _squash };
            Canvas.SetLeft(mouth, 26); Canvas.SetTop(mouth, 29);
            canvas.Children.Add(mouth);

            // ----- papel asomando (solo cuando está llena) -----
            _paper = new Path
            {
                Fill = Frozen(Color.FromRgb(0xF6, 0xF8, 0xFA)), Stroke = Frozen(Color.FromRgb(0xC2, 0xC7, 0xCE)), StrokeThickness = 1,
                Data = Geometry.Parse("M 40,34 Q 45,25 51,31 Q 57,24 61,33 Q 64,30 62,36 L 39,36 Q 37,31 40,34 Z"),
                Opacity = 0, RenderTransformOrigin = new Point(0.5, 1), RenderTransform = new ScaleTransform(1, 0),
            };
            canvas.Children.Add(_paper);

            // ----- tapa (disco con relieve + manija), con bisagra atrás -----
            var lidGroup = new Canvas { RenderTransform = _lid };
            var lidDisc = new Ellipse { Width = 54, Height = 15, Fill = metalLid, Stroke = edge, StrokeThickness = 1.4 };
            Canvas.SetLeft(lidDisc, 23); Canvas.SetTop(lidDisc, 21);
            var lidTop = new Ellipse { Width = 40, Height = 9, Fill = metalLid, Stroke = Frozen(Color.FromArgb(0x55, 0x82, 0x89, 0x92)), StrokeThickness = 1 };
            Canvas.SetLeft(lidTop, 30); Canvas.SetTop(lidTop, 18);
            var knob = new Ellipse { Width = 12, Height = 7, Fill = metalLid, Stroke = edge, StrokeThickness = 1.2 };
            Canvas.SetLeft(knob, 44); Canvas.SetTop(knob, 13);
            lidGroup.Children.Add(lidDisc);
            lidGroup.Children.Add(lidTop);
            lidGroup.Children.Add(knob);
            canvas.Children.Add(lidGroup);

            Child = canvas;
            // 1.9.80: gira sobre su centro. Antes lo hacía sobre el borde inferior y la esquina lejana bajaba
            // por debajo del borde del Dock. Girando desde el centro y achicando, queda dentro de su espacio.
            var tiltGroup = new TransformGroup();
            tiltGroup.Children.Add(_tiltScale);
            tiltGroup.Children.Add(_tilt);
            RenderTransform = tiltGroup;
            RenderTransformOrigin = new Point(0.5, 0.5);
        }

        private static Brush Frozen(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }

        /// <summary>
        /// 1.9.78: tumba la papelera (al arrastrarla fuera del Dock) o la vuelve a su lugar. Al volver puede rebotar.
        /// </summary>
        public void SetTilt(bool tipped, bool bouncy)
        {
            var a = new DoubleAnimation(tipped ? TippedAngle : 0, TimeSpan.FromMilliseconds(tipped ? 300 : 420))
            {
                EasingFunction = bouncy
                    ? new BackEase { Amplitude = 0.4, EasingMode = EasingMode.EaseOut }
                    : new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            _tilt.BeginAnimation(RotateTransform.AngleProperty, a);
            double k = tipped ? TippedScale : 1;
            var sx = new DoubleAnimation(k, TimeSpan.FromMilliseconds(tipped ? 300 : 420)) { EasingFunction = a.EasingFunction };
            _tiltScale.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            _tiltScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(k, TimeSpan.FromMilliseconds(tipped ? 300 : 420)) { EasingFunction = a.EasingFunction });
        }

        /// <summary>1.9.80: escala de la papelera tumbada; con -64° el conjunto entra en el espacio del ícono.</summary>
        private const double TippedScale = 0.74;

        /// <summary>Ángulo de la papelera tumbada (negativo = hacia la izquierda).</summary>
        private const double TippedAngle = -64;

        public void SetFull(bool full)
        {
            if (_full == full) return;
            _full = full;
            if (!_open) AnimateLid(_full ? Ajar : Closed, bouncy: false);
            AnimatePaper(_full);
        }

        public void SetOpen(bool open)
        {
            if (_open == open) return;
            _open = open;
            AnimateLid(_open ? Open : (_full ? Ajar : Closed), bouncy: _open);
            if (_open)
            {
                Pulse(_squash, ScaleTransform.ScaleYProperty, 0.93);
                Pulse(_squash, ScaleTransform.ScaleXProperty, 1.05);
            }
        }

        private void AnimateLid(double to, bool bouncy)
        {
            var a = new DoubleAnimation(to, TimeSpan.FromMilliseconds(bouncy ? 420 : 240))
            {
                EasingFunction = bouncy
                    ? new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut }
                    : new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            _lid.BeginAnimation(RotateTransform.AngleProperty, a);
        }

        private void AnimatePaper(bool show)
        {
            if (_paper.RenderTransform is ScaleTransform st)
                st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(show ? 1 : 0, TimeSpan.FromMilliseconds(260)) { EasingFunction = new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut } });
            _paper.BeginAnimation(OpacityProperty, new DoubleAnimation(show ? 1 : 0, TimeSpan.FromMilliseconds(200)));
        }

        private static void Pulse(Transform t, DependencyProperty p, double mid)
        {
            var a = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(380) };
            a.KeyFrames.Add(new EasingDoubleKeyFrame(mid, KeyTime.FromPercent(0.4), new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(1, KeyTime.FromPercent(1.0), new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut }));
            t.BeginAnimation(p, a);
        }
    }
}

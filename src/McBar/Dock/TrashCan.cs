// McBar — Creado por Andrés Londero
// 1.9.72: papelera animada del Dock. Un tacho dibujado por McBar (vectorial) con la tapa en una bisagra:
//   - vacía  → tapa cerrada (plana arriba)
//   - llena  → tapa a medio cerrar (un poco levantada) y un papel asomando adentro
//   - al acercar un archivo (o arrastrar algo a la papelera) → la tapa se abre de golpe, con un rebote tipo gota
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
        private readonly RotateTransform _lid = new RotateTransform(0, 14, 24); // bisagra arriba a la izquierda
        private readonly ScaleTransform _squash = new ScaleTransform(1, 1, 50, 92); // "squash" del cuerpo (pivota en la base)
        private readonly UIElement _paper;        // papel que asoma cuando está llena
        private bool _full;
        private bool _open;

        // ángulos de la tapa
        private const double Closed = 0;
        private const double Ajar = -16;   // a medio cerrar (llena)
        private const double Open = -62;   // abierta (archivo encima)

        public TrashCan()
        {
            Stretch = Stretch.Uniform;
            var canvas = new Canvas { Width = 100, Height = 100 };

            Brush body = Frozen(Color.FromRgb(0xD5, 0xD9, 0xDF));   // gris claro (se ve bien sobre el Dock oscuro)
            Brush edge = Frozen(Color.FromRgb(0x9A, 0xA1, 0xAA));
            Brush slat = Frozen(Color.FromArgb(0x66, 0x6B, 0x72, 0x7C));

            // ----- cuerpo del tacho (trapecio con base redondeada) -----
            var bodyPath = new Path
            {
                Fill = body,
                Stroke = edge,
                StrokeThickness = 2.2,
                StrokeLineJoin = PenLineJoin.Round,
                Data = Geometry.Parse("M 22,34 L 78,34 L 72,90 Q 71,95 66,95 L 34,95 Q 29,95 28,90 Z"),
                RenderTransform = _squash,
            };
            canvas.Children.Add(bodyPath);

            // rayitas verticales (como el tacho de macOS)
            for (int i = 0; i < 3; i++)
            {
                double x = 38 + i * 12;
                var line = new Line { X1 = x, Y1 = 40, X2 = x - 1.5, Y2 = 88, Stroke = slat, StrokeThickness = 2.4, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, RenderTransform = _squash };
                canvas.Children.Add(line);
            }

            // ----- papel asomando (solo cuando está llena) -----
            _paper = new Path
            {
                Fill = Frozen(Color.FromRgb(0xF4, 0xF6, 0xF8)),
                Stroke = edge,
                StrokeThickness = 1.6,
                Data = Geometry.Parse("M 40,36 Q 44,27 50,33 Q 56,26 60,36 Q 62,33 61,38 L 39,38 Q 38,33 40,36 Z"),
                Opacity = 0,
                RenderTransformOrigin = new Point(0.5, 1),
                RenderTransform = new ScaleTransform(1, 0),
            };
            canvas.Children.Add(_paper);

            // ----- tapa (barra redondeada + manija), con bisagra a la izquierda -----
            var lidGroup = new Canvas { RenderTransform = _lid };
            var lidBar = new Rectangle { Width = 72, Height = 11, RadiusX = 5, RadiusY = 5, Fill = body, Stroke = edge, StrokeThickness = 2.2 };
            Canvas.SetLeft(lidBar, 14); Canvas.SetTop(lidBar, 19);
            var handle = new Rectangle { Width = 20, Height = 7, RadiusX = 3.5, RadiusY = 3.5, Fill = body, Stroke = edge, StrokeThickness = 2.2 };
            Canvas.SetLeft(handle, 40); Canvas.SetTop(handle, 12);
            lidGroup.Children.Add(handle);
            lidGroup.Children.Add(lidBar);
            canvas.Children.Add(lidGroup);

            Child = canvas;
        }

        private static Brush Frozen(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }

        /// <summary>Vacía / llena. Cambia el reposo de la tapa (cerrada vs a medio cerrar) y muestra el papel.</summary>
        public void SetFull(bool full)
        {
            if (_full == full) return;
            _full = full;
            if (!_open) AnimateLid(_full ? Ajar : Closed, bouncy: false);
            AnimatePaper(_full);
        }

        /// <summary>Abierta (hay un archivo encima / se está por tirar algo) → tapa bien arriba, con rebote.</summary>
        public void SetOpen(bool open)
        {
            if (_open == open) return;
            _open = open;
            AnimateLid(_open ? Open : (_full ? Ajar : Closed), bouncy: _open);
            if (_open)
            {
                // pequeño "squash" del cuerpo al abrir, tipo gota
                Pulse(_squash, ScaleTransform.ScaleYProperty, 1, 0.92, 1);
                Pulse(_squash, ScaleTransform.ScaleXProperty, 1, 1.06, 1);
            }
        }

        private void AnimateLid(double to, bool bouncy)
        {
            var a = new DoubleAnimation(to, TimeSpan.FromMilliseconds(bouncy ? 420 : 240))
            {
                EasingFunction = bouncy
                    ? new BackEase { Amplitude = 0.6, EasingMode = EasingMode.EaseOut }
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

        private static void Pulse(Transform t, DependencyProperty p, double from, double mid, double to)
        {
            var a = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(380) };
            a.KeyFrames.Add(new EasingDoubleKeyFrame(mid, KeyTime.FromPercent(0.4), new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            a.KeyFrames.Add(new EasingDoubleKeyFrame(to, KeyTime.FromPercent(1.0), new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut }));
            t.BeginAnimation(p, a);
        }
    }
}

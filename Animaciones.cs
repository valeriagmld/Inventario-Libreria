using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Sistema_Inventario
{
    public static class Animaciones
    {
        public static void AnimarEntrada(Window ventana)
        {
            // 🔥 asegurar que SIEMPRE sea visible
            ventana.Opacity = 1;

            ventana.Loaded += (s, e) =>
            {
                // estado inicial
                ventana.Opacity = 0;

                var scale = new ScaleTransform(0.85, 0.85);
                ventana.RenderTransform = scale;
                ventana.RenderTransformOrigin = new Point(0.5, 0.5);

                var zoom = new DoubleAnimation
                {
                    From = 0.85,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                var fade = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300)
                };

                fade.Completed += (s2, e2) =>
                {
                    // 🔥 limpiar para evitar bugs
                    ventana.Opacity = 1;
                    ventana.RenderTransform = null;
                };

                scale.BeginAnimation(ScaleTransform.ScaleXProperty, zoom);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, zoom);
                ventana.BeginAnimation(Window.OpacityProperty, fade);
            };
        }
        public static void AnimarSalida(Window ventana, Action despues = null)
        {
            var scale = new ScaleTransform(1, 1);
            ventana.RenderTransform = scale;
            ventana.RenderTransformOrigin = new Point(0.5, 0.5);

            var zoom = new DoubleAnimation
            {
                From = 1,
                To = 0.7, // 🔥 más fuerte aún
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var fade = new DoubleAnimation
            {
                From = ventana.Opacity,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(200)
            };

            fade.Completed += (s, e) =>
            {
                despues?.Invoke(); // 🔥 aquí abres la nueva ventana
                ventana.Close();
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, zoom);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, zoom);
            ventana.BeginAnimation(Window.OpacityProperty, fade);
        }
        public static void Transicion(Window actual, Window nueva)
        {
            // POSICIÓN inicial de la nueva (a la derecha)
            nueva.Left = actual.Left + actual.Width;
            nueva.Top = actual.Top;
            nueva.Show();

            // TRANSFORMACIONES
            var transActual = new TranslateTransform();
            var transNueva = new TranslateTransform();

            actual.RenderTransform = transActual;
            nueva.RenderTransform = transNueva;

            // ANIMACIÓN DE SALIDA (actual → izquierda)
            var salir = new DoubleAnimation(0, -actual.Width, TimeSpan.FromMilliseconds(300))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            // ANIMACIÓN DE ENTRADA (nueva → centro)
            var entrar = new DoubleAnimation(actual.Width, 0, TimeSpan.FromMilliseconds(300))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            salir.Completed += (s, e) =>
            {
                //actual.Close();
                actual.Hide();
            };

            transActual.BeginAnimation(TranslateTransform.XProperty, salir);
            transNueva.BeginAnimation(TranslateTransform.XProperty, entrar);
        }
    }
}



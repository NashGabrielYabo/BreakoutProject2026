using Microsoft.Maui.Controls.Shapes;

namespace BreakoutProject2026
{
    public class BoxEffect
    {
        //Class for temporary rectangles that play animations to act as effects
        public Rectangle Effect { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 15;
        public double Height { get; private set; } = 15;

        private Random random = new Random();
        public BoxEffect(double x, double y, String effectType)
        {

            X = x;
            Y = y;

            Effect = new Rectangle
            {
                Fill = new SolidColorBrush(Colors.White),
                WidthRequest = Width,
                HeightRequest = Height,
                HorizontalOptions = LayoutOptions.Center
            };

            //Set the translation to the given coordinates
            Effect.TranslationX = X;
            Effect.TranslationY = Y;

            //Animate it

            if (effectType == "Scatter")
            {
                //The random direction the effect goes in
                double randomX = random.Next(-50, 50);
                double randomY = random.Next(-50, 50);

                Effect.TranslateToAsync(Effect.TranslationX + randomX, Effect.TranslationY + randomY, 300);
                Effect.FadeToAsync(0, 300);
            }
            else if (effectType == "Fall")
            {
                //The random offset of the effect starting position
                double randomXOffset = random.Next(-40, 40);

                //The random direction the effect goes in
                double randomX = random.Next(-60, 60);
                double randomY = random.Next(20,100);

                Effect.TranslationX = X + randomXOffset;

                Effect.TranslateToAsync(Effect.TranslationX + randomX, Effect.TranslationY + randomY, 1000);
                Effect.FadeToAsync(0, 1000);
            }
            else if (effectType == "ExplosionOuter")
            {
                Effect.Fill = new SolidColorBrush(Colors.Red);
                //The random direction the effect goes in
                double randomX = random.Next(-150, 150);
                double randomY = random.Next(-150, 150);

                Effect.WidthRequest = 40;
                Effect.HeightRequest = 40;

                Effect.TranslateToAsync(Effect.TranslationX + randomX, Effect.TranslationY + randomY, 1000);
                Effect.FadeToAsync(0, 1000);
            }
            else if (effectType == "ExplosionInner")
            {
                Effect.Fill = new SolidColorBrush(Colors.Yellow);
                //The random direction the effect goes in
                double randomX = random.Next(-40, 40);
                double randomY = random.Next(-40, 40);

                Effect.WidthRequest = 35;
                Effect.HeightRequest = 35;

                Effect.TranslateToAsync(Effect.TranslationX + randomX, Effect.TranslationY + randomY, 1000);
                Effect.FadeToAsync(0, 1000);
            }

        }

    }
}

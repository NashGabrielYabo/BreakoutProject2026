using Microsoft.Maui.Controls.Shapes;
using static Android.Icu.Text.ListFormatter;

namespace BreakoutProject2026
{
    public class Brick
    {
        public Rectangle brickObj { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 40;
        public double Height { get; private set; } = 10;
        public int Health = 100;
        public bool BreakThrough = false;

        public Brick(double x, double y, double brickWidth, double brickHeight)
        {

            X = x;
            Y = y;

            Width = brickWidth;
            Height = brickHeight;

            brickObj = new Rectangle
            {
                Fill = new SolidColorBrush(Colors.White),
                WidthRequest = Width,
                HeightRequest = Height,
                HorizontalOptions = LayoutOptions.Center
            };

        }
        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

    }
}

using Microsoft.Maui.Controls.Shapes;

namespace BreakoutProject2026
{
    public class Brick
    {
        //Class for the bricks
        public Rectangle brickObj { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 40;
        public double Height { get; private set; } = 10;
        public int Health = 1; //Amount of hits a brick can take
        public bool BreakThrough = false; //Ball can go through if set to true, used for glass bricks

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
        //Hitbox for the brick
        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

    }
}

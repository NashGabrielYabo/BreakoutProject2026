using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace BreakoutProject2026
{
    public class Paddle
    {
        //Class for the players paddle
        public Rectangle paddleObj { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 125;
        public double Height { get; private set; } = 25;

        public Paddle(double x, double y)
        {

            X = x;
            Y = y;

            paddleObj = new Rectangle
            {
                Fill = new SolidColorBrush(Colors.White),
                WidthRequest = Width,
                HeightRequest = Height,
                HorizontalOptions = LayoutOptions.Center
            };

        }

        //Current htibox for the players paddle
        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        public void MovePaddle(int paddleXAdjustment, int _gameSpeed)
        {
            //Instantly move to middle
            X = paddleXAdjustment - (Width/2);

            //X = X + (paddleXAdjustment * _gameSpeed);
        }


    }
}

using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace BreakoutProject2026
{
    public class Paddle
    {

        public Rectangle paddleObj { get; private set; }

        public Paddle()
        {

            paddleObj = new Rectangle
            {
                Fill = new SolidColorBrush(Colors.White),
                WidthRequest = 125,
                HeightRequest = 25,
                HorizontalOptions = LayoutOptions.Center
            };

        }

        public void MovePaddle(int paddleXAdjustment, int _gameSpeed)
        {
            paddleObj.TranslationX = paddleObj.TranslationX + (paddleXAdjustment * _gameSpeed);
            paddleObj.TranslationY = 0;
        }




        public void CheckPaddleCollision(Rectangle PaddleObj, Rectangle BallHitBox)
        {
            
        }

    }
}

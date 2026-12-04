using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace BreakoutProject2026
{
    public class Paddle
    {

        public Rectangle CreatePaddle()
        {

            Rectangle newPaddle = new Rectangle();
            newPaddle.Fill = new SolidColorBrush(Colors.White);
            newPaddle.WidthRequest = 125;
            newPaddle.HeightRequest = 25;
            newPaddle.HorizontalOptions = LayoutOptions.Center;

            return newPaddle;

        }

        public void MovePaddle(Rectangle PaddleObj, int paddleXAdjustment, int _gameSpeed)
        {
            PaddleObj.TranslationX = PaddleObj.TranslationX + (paddleXAdjustment * _gameSpeed);
            PaddleObj.TranslationY = 350;
        }




        public void CheckPaddleCollision(Rectangle PaddleObj, Rectangle BallHitBox)
        {
            
        }

    }
}

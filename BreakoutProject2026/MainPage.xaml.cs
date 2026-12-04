using System;
using System.Runtime.InteropServices;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls;
using System.Threading;

namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {

        int _score = 0;
        int _gameTime = 0;
        int _gameSpeed = 2;
        int velocityX = 10;
        int velocityY = 10;
        int wallsWidth = 680;
        int wallsHeight = 380;
        int paddleXAdjustment;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        bool _setPaddle = false;
        Rectangle CurrentPaddle;
        Paddle paddleHandeller = new Paddle();


        public MainPage()
        {
            InitializeComponent();

            var PaddleObject = paddleHandeller.CreatePaddle();
            CurrentPaddle = PaddleObject;

            GameView.SetLayoutBounds(CurrentPaddle, new Rect(0.5, 0.5, 125, 25));
            GameView.SetLayoutFlags(CurrentPaddle, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.PositionProportional);

            GameView.Children.Add(PaddleObject);
            _setPaddle = true;

            PaddleObject.TranslateToAsync(0, 500, 0);

            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = System.TimeSpan.FromMilliseconds(20);
            _gameTimer.Tick += GameTick;

            StartGame();
        }

        private void StartGame()
        {
            _gameTimer?.Start();
        }

        private void EndGame()
        {

        }

        private void BounceProtoype(String Direction)
        {
            if (Direction == "X")
            {
                velocityX *= -1;
            }
            else if (Direction == "Y")
            {
                velocityY *= -1;
            }
        }

        private void GameTick(object sender, EventArgs e)


        {

            playerPosition.Text = "X: " + playerBall.TranslationX + ", Y: " + playerBall.TranslationY;


            if (playerBall.TranslationX > wallsWidth || playerBall.TranslationX < -wallsWidth)
            {
                BounceProtoype("X");
            }
            else if (playerBall.TranslationY > wallsHeight || playerBall.TranslationY < -wallsHeight)
            {
                BounceProtoype("Y");
            }

            if (_setPaddle)
            {
                paddleHandeller.MovePaddle(CurrentPaddle, paddleXAdjustment, _gameSpeed);

                playerPosition.Text = playerPosition.Text + "/ Paddle X: " + CurrentPaddle.TranslationX + ", Y: " + CurrentPaddle.TranslationY;
            }

            _gameTime += 1;

            playerBall.TranslateToAsync((playerBall.TranslationX + (velocityX * _gameSpeed)), (playerBall.TranslationY + (velocityY * _gameSpeed)), 1);

        }

        

        private void LeftButton_Pressed(object sender, EventArgs e)
        {
            paddleXAdjustment = -25;
        }

        private void Button_Released(object sender, EventArgs e)
        {
            paddleXAdjustment = 0;
        }

        private void RightButton_Pressed(object sender, EventArgs e)
        {
            paddleXAdjustment += 25;
        }

    }
}
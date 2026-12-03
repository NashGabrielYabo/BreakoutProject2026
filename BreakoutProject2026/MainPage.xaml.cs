using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Threading;

namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {

        int _score = 0;
        int _gameTime = 0;
        int _gameSpeed = 2;
        int velocityX = 20;
        int velocityY = 20;
        int paddleXAdjustment;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        public MainPage()
        {
            InitializeComponent();

            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = System.TimeSpan.FromMilliseconds(100);
            _gameTimer.Tick += GameTick;

            Paddle.TranslateToAsync(0, 500, 0);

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


            if (playerBall.TranslationX > 680 || playerBall.TranslationX < -680)
            {
                BounceProtoype("X");
            }
            else if (playerBall.TranslationY > 560 || playerBall.TranslationY < -0)
            {
                BounceProtoype("Y");
            }

            Paddle.TranslationX = paddleXAdjustment;
            Paddle.TranslationY = 500;

            _gameTime += 1;

            playerBall.TranslateToAsync((playerBall.TranslationX + (velocityX * _gameSpeed)), (playerBall.TranslationY + (velocityY * _gameSpeed)), 100);

        }

        private void LeftButton_Clicked(object sender, EventArgs e)
        {
            paddleXAdjustment -= 5;
        }

        private void RightButton_Clicked(object sender, EventArgs e)
        {
            paddleXAdjustment += 5;
        }
    }
}
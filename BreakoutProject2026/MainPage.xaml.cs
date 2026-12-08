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
        Paddle PlayerPaddle;
        Ball playerBall;


        public MainPage()
        {
            InitializeComponent();

            PlayerPaddle = new Paddle();
            playerBall = new Ball();



            GameView.SetLayoutBounds(PlayerPaddle.paddleObj, new Rect(0.5, 0.5, 125, 25));
            GameView.SetLayoutFlags(PlayerPaddle.paddleObj, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.PositionProportional);

            GameView.Children.Add(PlayerPaddle.paddleObj);
            _setPaddle = true;

            PlayerPaddle.paddleObj.TranslateToAsync(0, 0, 0);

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

            playerPosition.Text = "X: " + playerBall.ballImage.TranslationX + ", Y: " + playerBall.ballImage.TranslationY;


            if (playerBall.ballImage.TranslationX > wallsWidth || playerBall.ballImage.TranslationX < -wallsWidth)
            {
                BounceProtoype("X");
            }
            else if (playerBall.ballImage.TranslationY > wallsHeight || playerBall.ballImage.TranslationY < -wallsHeight)
            {
                BounceProtoype("Y");
            }

            if (_setPaddle)
            {

                PlayerPaddle.MovePaddle(paddleXAdjustment, _gameSpeed);

                playerPosition.Text = playerPosition.Text + "/ Paddle X: " + PlayerPaddle.paddleObj.TranslationX + ", Y: " + PlayerPaddle.paddleObj.TranslationY;
            }

            _gameTime += 1;

            playerBall.ballImage.TranslateToAsync((playerBall.ballImage.TranslationX + (velocityX * _gameSpeed)), (playerBall.ballImage.TranslationY + (velocityY * _gameSpeed)), 1);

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
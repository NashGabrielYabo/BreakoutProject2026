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
        int _gameSpeed = 1;
        int wallsWidth = 360;

        int wallsHeight = 480;
        int paddleXAdjustment;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        bool _setPaddle = false;
        Paddle PlayerPaddle;
        Ball playerBall;
        List<Brick> enemyBricks;

        public MainPage()
        {
            InitializeComponent();

            PlayerPaddle = new Paddle(180, 420);
            playerBall = new Ball(180, 190);

            //GameView.SetLayoutBounds(playerBall.ballImage, new Rect(0.5, 0.5, 35, 35));
            //GameView.SetLayoutFlags(playerBall.ballImage, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.PositionProportional);

            //GameView.SetLayoutBounds(PlayerPaddle.paddleObj, new Rect(0.5, 0.5, 125, 25));
            //GameView.SetLayoutFlags(PlayerPaddle.paddleObj, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.PositionProportional);

            GameView.Children.Add(playerBall.ballImage);
            GameView.Children.Add(PlayerPaddle.paddleObj);
            _setPaddle = true;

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

        //private void BounceProtoype(String Direction)
        //{
        //    if (Direction == "X")
        //    {
        //        velocityX *= -1;
        //    }
        //    else if (Direction == "Y")
        //    {
        //        velocityY *= -1;
        //    }
        //}

        private void GameTick(object sender, EventArgs e)


        {

            playerPosition.Text = "X: " + playerBall.X + ", Y: " + playerBall.Y;


            if (playerBall.X > wallsWidth || playerBall.X < 0)
            {
                playerBall.Bounce("X");
            }
            else if (playerBall.Y > wallsHeight || playerBall.Y < 0)
            {
                playerBall.Bounce("Y");
            }

            if (_setPaddle)
            {

                PlayerPaddle.MovePaddle(paddleXAdjustment, _gameSpeed);

                AbsoluteLayout.SetLayoutBounds(PlayerPaddle.paddleObj, PlayerPaddle.CollisionHitbox);

                //playerPosition.Text = playerPosition.Text + "/ Paddle X: " + PlayerPaddle.X + ", Y: " + PlayerPaddle.Y;

                if (playerBall.CollisionHitbox.IntersectsWith(PlayerPaddle.CollisionHitbox)){
                    playerBall.Bounce("Y");
                }

            }

            _gameTime += 1;

            playerBall.Move();

            AbsoluteLayout.SetLayoutBounds(playerBall.ballImage, playerBall.CollisionHitbox);

            // playerBall.ballImage.TranslateToAsync((playerBall.ballImage.TranslationX + (velocityX * _gameSpeed)), (playerBall.ballImage.TranslationY + (velocityY * _gameSpeed)), 1);

        }

        private void createBrickStack(int amountOfBricks, double stackHeight)
        {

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

        private void Player_Tapped(object sender, TappedEventArgs e)
        {
            //Get the position of here the player taps
            Point? relativeToContainerPosition = e.GetPosition((View)sender);
            paddleXAdjustment = ((int)relativeToContainerPosition.Value.X);

        }
    }
}
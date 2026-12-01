namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {

        int _score = 0;
        int _gameTime = 0;
        int velocityX = 10;
        int velocityY = 10;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        public MainPage()
        {
            InitializeComponent();

            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = System.TimeSpan.FromMilliseconds(100);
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
            _gameTime += 1;
            playerBall.TranslateToAsync(playerBall.TranslationX + velocityX, playerBall.TranslationY + velocityY, 100);

            if (playerBall.TranslationX > 500 || playerBall.TranslationX < -500)
            {
                BounceProtoype("X");
            } else if (playerBall.TranslationY > 100 || playerBall.TranslationY < -500)
            {
                BounceProtoype("Y");
            }

        }

    }
}

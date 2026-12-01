namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {

        int _score = 0;
        int _gameTime = 0;
        int velocityX = 100;
        int velocityY = 100;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        public MainPage()
        {
            InitializeComponent();

            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = System.TimeSpan.FromSeconds(1);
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

        private void GameTick(object sender, EventArgs e)
        {
            _gameTime += 1;
            playerBall.TranslateToAsync(playerBall.TranslationX + velocityX, playerBall.TranslationY + velocityY, 1000);
        }

    }
}

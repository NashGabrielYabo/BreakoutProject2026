namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {

        int _score = 0;
        int _gameTime = 0;
        int velocityX = 0;
        int velocityY = 0;
        IDispatcherTimer _gameTimer;
        bool _gameRunning = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private void StartGame()
        {

        }

        private void EndGame()
        {

        }

        private void GameTick(object sender, EventArgs e)
        {
            _gameTime += 1;
        }

    }
}

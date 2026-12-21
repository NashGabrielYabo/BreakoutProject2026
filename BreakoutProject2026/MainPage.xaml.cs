using Java.Util.Logging;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Plugin.Maui.Audio;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace BreakoutProject2026
{
    public partial class MainPage : ContentPage
    {
        private int _score = 0;
        private int _gameSpeed = 1;
        private int _gameLevel = 1;
        private int wallsWidth = 360;

        private int wallsHeight = 480;
        private int paddleXAdjustment;
        IDispatcherTimer _gameTimer;
        private bool _gameRunning = false;
        private bool _gamePaused = false;
        private bool _audioOn = true;
        private IAudioPlayer bounceSound;
        private IAudioPlayer breakSound;
        private IAudioPlayer explodeSound;
        private IAudioPlayer damageSound;
        private IAudioPlayer loseSound;
        private IAudioPlayer winSound;
        private IAudioPlayer soundTrack1;
        private IAudioPlayer soundTrack2;
        private IAudioPlayer soundTrack3;

        private bool _setPaddle = false;
        private Paddle PlayerPaddle;
        private Ball playerBall;
        private List<Brick> enemyBricks;
        private List<BoxEffect> temporaryEffects;
        private Random random = new Random();
        public MainPage()
        {
            InitializeComponent();

            PlayerPaddle = new Paddle(180, 350);
            playerBall = new Ball(180, 190);
            enemyBricks = new List<Brick>();
            temporaryEffects = new List<BoxEffect>();

            GameView.Children.Add(playerBall.ballImage);
            GameView.Children.Add(PlayerPaddle.paddleObj);
            _setPaddle = true;

            _gameTimer = Dispatcher.CreateTimer();
            _gameTimer.Interval = System.TimeSpan.FromMilliseconds(10);
            _gameTimer.Tick += GameTick;

            _audioOn = Preferences.Get("audioOn", true);

            CreateLevelSelect();
            StartGame();
        }

        private void StartGame()
        {
            _gameTimer?.Start();
        }

        private void PauseGame()
        {
            if(!_gamePaused)
            {
                _gamePaused = true;
                gameMessage.Text = "GAME PAUSED";
                gameMessage.IsVisible = true;

                LevelGrid.IsVisible = true;
            } else
            {
                _gamePaused = false;
                gameMessage.IsVisible = false;

                LevelGrid.IsVisible = false;
            }
        }

        //Start a level and adds the bricks
        private void StartLevel(int Level)
        {

            //Disable the clear data button
            ClearDataButton.IsVisible = false;
            ClearDataLabel.IsVisible = false;

            //Clear the level if it exists

            LevelGrid.IsVisible = false;

            List<Brick> destroyedBricks = new List<Brick>();
            foreach (var currentBrick in enemyBricks)
            {

                destroyedBricks.Add(currentBrick);

            }

            foreach (var currentBrick in destroyedBricks)
            {
                GameView.Children.Remove(currentBrick.brickObj);
                enemyBricks.Remove(currentBrick);
            }

            //Reset the score

            _score = 0;

            //Reset the ball starting position and velocity

            playerBall.Reset();

            //Create the brick arrangement for the level

            levelNumber.Text = "Level " + Level;

            if (Level <= 4)
            {

                soundTrack2.Pause();
                soundTrack3.Pause();

                if (!soundTrack1.IsPlaying)
                {
                    PlaySound(soundTrack1);
                }

            }
            else if (Level <= 8)
            {

                soundTrack1.Pause();
                soundTrack3.Pause();

                if (!soundTrack2.IsPlaying)
                {
                    PlaySound(soundTrack2);
                }

            }
            else if (Level <= 12)
            {

                soundTrack1.Pause();
                soundTrack2.Pause();

                if (!soundTrack3.IsPlaying)
                {
                    PlaySound(soundTrack3);
                }

            }

            if (Level == 1)
            {

                createBrickStack(3, 10, "Default");
                createBrickStack(3, 25, "010");
            }
            else if (Level == 2)
            {
                createBrickStack(4, 10, "Default");
                createBrickStack(4, 25, "1001");
                createBrickStack(4, 40, "1001");
                createBrickStack(4, 55, "Default");
            }
            else if (Level == 3)
            {
                createBrickStack(5, 10, "12021");
                createBrickStack(5, 25, "10001");
                createBrickStack(5, 40, "10001");
            }
            else if (Level == 4)
            {
                createBrickStack(6, 30, "001100");
                createBrickStack(6, 60, "012210");
                createBrickStack(6, 90, "001100");
            }
            else if (Level == 5)
            {
                createBrickStack(6, 15, "GGGGGG");
                createBrickStack(6, 30, "G2GG2G");
                createBrickStack(6, 45, "GGGGGG");
            }
            else if (Level == 6)
            {
                createBrickStack(5, 30, "1G1G1");
                createBrickStack(5, 45, "2G2G2");
                createBrickStack(5, 60, "3G3G3");
            }
            else if (Level == 7)
            {
                createBrickStack(7, 15, "001G100");
                createBrickStack(7, 30, "333G333");
                createBrickStack(7, 45, "3E3G3E3");
            }
            else if (Level == 8)
            {
                createBrickStack(7, 15, "001G100");
                createBrickStack(7, 30, "011G110");
                createBrickStack(7, 45, "113G311");
                createBrickStack(7, 60, "11EGE11");
                createBrickStack(7, 75, "013G310");
                createBrickStack(7, 90, "001G100");
            }
            else if (Level == 9)
            {
                createBrickStack(7, 15, "000G000");
                createBrickStack(7, 30, "00G2G00");
                createBrickStack(7, 45, "G12321G");
                createBrickStack(7, 60, "011E110");
                createBrickStack(7, 75, "01G0G10");
                createBrickStack(7, 90, "0G000G0");
            }
            else if (Level == 10)
            {
                createBrickStack(8, 15, "44444444");
                createBrickStack(8, 30, "EEEEEEEE");
                createBrickStack(8, 45, "G333333G");
                createBrickStack(8, 60, "G222222G");
                createBrickStack(8, 75, "G111111G");
            }
            else if (Level == 11)
            {
                createBrickStack(8, 15, "00EEEE00");
                createBrickStack(8, 30, "0EEEEEE0");
                createBrickStack(8, 45, "EEEEEEEE");
                createBrickStack(8, 60, "EEEEEGGG");
                createBrickStack(8, 75, "EEEEEGGG");
                createBrickStack(8, 90, "EEEEEEEE");
                createBrickStack(8, 105, "EEEEEEEE");
                createBrickStack(8, 120, "0EEEEEEE");
                createBrickStack(8, 135, "00EE00EE");
                createBrickStack(8, 150, "00EE00EE");
            }
            else if (Level == 12)
            {
                createBrickStack(13, 15, "GGG00GGG00G0G");
                createBrickStack(13, 30, "G0G000G000G0G");
                createBrickStack(13, 45, "G0G000G000G0G");
                createBrickStack(13, 60, "GGG000G000G0G");
                createBrickStack(13, 75, "G0G000G000G0G");
                createBrickStack(13, 90, "G0G000G000G0G");
                createBrickStack(13, 105, "G0G000G000GGG");
                createBrickStack(13, 120, "0000000000000");
                createBrickStack(13, 135, "4444444444444");
                createBrickStack(13, 150, "EEEEEEEEEEEEE");
            }
        }

        private void EndLevel(String endCondition)
        {
            _gameRunning = false;

            gameMessage.IsVisible = true;

            //Displays differnet text based on the condition the level ended
            if (endCondition == "Fail")
            {
                gameMessage.Text = "The wawa ball reached the bottom! Tap to try again";
            }
            else if(endCondition == "Win")
            {
                if (_gameLevel <= 12)
                {

                    //Using preferences to save unlocked levels
                    Preferences.Set("Level " + _gameLevel, true);
                    //Unlock the next level after beating the previous one
                    Button getButton = (Button)LevelGrid.ElementAt((_gameLevel-1));
                    getButton.IsEnabled = true;
                    getButton.BackgroundColor = Colors.LightBlue;

                    gameMessage.Text = "wawa killed all the bricks! Tap for level " + _gameLevel + "!";
                }
                else
                {
                    _gameLevel = 1;

                    LevelGrid.IsVisible = false;
                    _gamePaused = false;
                    gameMessage.Text = "All stages have been cleared!";
                }
                
            }
            else if (endCondition == "Change")
            {
                LevelGrid.IsVisible = false;
                _gamePaused = false;
                gameMessage.Text = "Manually selected level, Tap for level " + _gameLevel + "!";
            }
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

            if (_gameRunning && !_gamePaused)
            {
                // playerPosition.Text = "X: " + playerBall.X + ", Y: " + playerBall.Y;

                //Collision check ith bricks
                List<Brick> destroyedBricks = new List<Brick>();
                List<BoxEffect> destroyedEffects= new List<BoxEffect>();

                foreach (var currentBrick in enemyBricks)
                {
                    AbsoluteLayout.SetLayoutBounds(currentBrick.brickObj, currentBrick.CollisionHitbox);

                    if (playerBall.GetNextMove.IntersectsWith(currentBrick.CollisionHitbox))
                    {
                        PlaySound(bounceSound);
                        createEffect(playerBall.X, playerBall.Y, "Impact");

                        if (currentBrick.BreakThrough == false)
                        {

                            playerBall.Bounce("Y");

                            //Bounce x direction if hit from the side
                            if (playerBall.GetNextMove.Y <= currentBrick.CollisionHitbox.Y + currentBrick.Height / 2)
                            {
                                playerBall.Bounce("X");
                            } 

                        }
                        currentBrick.Health -= 1;
                        //Check health of brick after damaging it
                        if (currentBrick.Health <= 0)
                        {
                            PlaySound(breakSound);
                            if (currentBrick.Explosive == true)
                            {
                                PlaySound(explodeSound);
                                createEffect(currentBrick.X + currentBrick.Width / 2, currentBrick.Y, "Explode");

                                //For loop in a for loop to check if the bricks explosion intersects ith other brick hitboxes
                                foreach (var brickInExplosionRadius in enemyBricks)
                                {
                                    if (currentBrick.ExplosionHitbox.IntersectsWith(brickInExplosionRadius.ExplosionHitbox))
                                    {
                                        destroyedBricks.Add(brickInExplosionRadius);
                                    }
                                }

                            }

                            destroyedBricks.Add(currentBrick);
                        }
                        //Change brick color if health didnt reach 0
                        else if (currentBrick.Health <= 3)
                        {
                            PlaySound(damageSound);
                            currentBrick.ChangeHealthColor();
                        }

                    }

                }

                //Check if the effects are invisible
                foreach (var currentEffect in temporaryEffects)
                {
                    if (currentEffect.Effect.Opacity <= 0)
                    {
                        destroyedEffects.Add(currentEffect);
                    }
                }

                //Clear the bricks and add score if destroyed
                foreach (var currentBrick in destroyedBricks)
                {
                    _score += 1;
                    GameView.Children.Remove(currentBrick.brickObj);
                    createEffect(currentBrick.X + currentBrick.Width/2, currentBrick.Y, "Shatter");
                    enemyBricks.Remove(currentBrick);
                }

                //Clean up the effects after they are invisible
                foreach (var currentEffect in destroyedEffects)
                {
                    GameView.Children.Remove(currentEffect.Effect);
                    temporaryEffects.Remove(currentEffect);
                }

                if (playerBall.GetNextMove.X > wallsWidth || playerBall.GetNextMove.X < 0)
                {
                    PlaySound(bounceSound);
                    createEffect(playerBall.X, playerBall.Y, "Impact");
                    playerBall.Bounce("X");
                }
                else if (playerBall.GetNextMove.Y < 0)
                {
                    PlaySound(bounceSound);
                    createEffect(playerBall.X, playerBall.Y, "Impact");
                    playerBall.Bounce("Y");
                }

                if (_setPaddle)
                {

                    PlayerPaddle.MovePaddle(paddleXAdjustment, _gameSpeed);

                    AbsoluteLayout.SetLayoutBounds(PlayerPaddle.paddleObj, PlayerPaddle.CollisionHitbox);

                    //playerPosition.Text = playerPosition.Text + "/ Paddle X: " + PlayerPaddle.X + ", Y: " + PlayerPaddle.Y;

                    if (playerBall.GetNextMove.IntersectsWith(PlayerPaddle.CollisionHitbox))
                    {
                        PlaySound(bounceSound);
                        createEffect(playerBall.X, playerBall.Y, "Impact");

                        //Check if hit the side of the paddle
                        if (playerBall.GetNextMove.Y >= (PlayerPaddle.Y - PlayerPaddle.Height / 4))
                        {
                            playerBall.Bounce("X");
                            playerBall.Bounce("Y");
                        }
                        else
                        {
                            double paddleMid = PlayerPaddle.X;
                            double changeX = 4;
                            double changeY = 4;

                            //Get middle of the player ball
                            double collideDistance = (playerBall.X) - (paddleMid);
                            double toMiddleDist = collideDistance / (PlayerPaddle.Width);

                            //Hit left side of paddle
                            if (toMiddleDist <= 0.5)
                            {
                                //Change from 0 - 1 of closeness to middle of the paddle
                                toMiddleDist *= 2;

                                changeY = 4 + (4 * (toMiddleDist));
                                changeX = -4 + (4 * (toMiddleDist));

                            }
                            //Hit right side of paddle
                            else if (toMiddleDist > 0.5)
                            {
                                //Starts from the middle so have to subtract the length of the paddle from the hit distance
                                toMiddleDist = (1 - toMiddleDist) * 2;

                                changeY = 4 + (4 * (toMiddleDist));
                                changeX = 4 - (4 * (toMiddleDist));
                            }

                            //if (toMiddleDist < -0.5)
                            //{
                            //    changeY = 4 + (4 * (-toMiddleDist));
                            //    changeX = -4 + (4 * (-toMiddleDist));
                            //}

                            playerBall.ChangeAngle(changeX, changeY);

                            playerBall.Bounce("Y");

                        }

                    }

                }

                playerBall.Move();
                playerScore.Text = "Score: " + _score;

                AbsoluteLayout.SetLayoutBounds(playerBall.ballImage, playerBall.CollisionHitbox);

                if (playerBall.GetNextMove.Y > wallsHeight)
                {
                    EndLevel("Fail");
                    PlaySound(loseSound);

                }

                if (enemyBricks.Count <= 0)
                {
                    _gameLevel += 1;
                    EndLevel("Win");
                    PlaySound(winSound);
                }

                // playerBall.ballImage.TranslateToAsync((playerBall.ballImage.TranslationX + (velocityX * _gameSpeed)), (playerBall.ballImage.TranslationY + (velocityY * _gameSpeed)), 1);
            }
        }

        private void createBrickStack(int amountOfBricks, double stackYAxis, String stackLayout)
        {

            //Stacklayout describes the types of bricks used in the certain stack
            //Different brick types use different letters and numbers

            //Brick key
            //0 or unused number and key returns no brick
            //1 Normal brick
            //2-4 Stronger bricks that take hits based on their brick number
            //G Glass brick that the ball breaks through

            for (int currentBrick = 0; currentBrick < amountOfBricks; currentBrick++)
            {
                //Used to calculate the spacing and size of the bricks
                double brickWidth = (double)wallsWidth / amountOfBricks;

                //Default gives the entire stack of bricks as 1

                //If statement checking if its a valid brick
                if (stackLayout == "Default" || stackLayout[currentBrick].Equals('1') 
                    || stackLayout[currentBrick].Equals('2') 
                    || stackLayout[currentBrick].Equals('3')
                    || stackLayout[currentBrick].Equals('4')
                    || stackLayout[currentBrick].Equals('G')
                    || stackLayout[currentBrick].Equals('E'))
                {
                    var newBrick = new Brick(10 + (brickWidth * currentBrick), stackYAxis, brickWidth - 5, 10, stackLayout[currentBrick]);
                    enemyBricks.Add(newBrick);
                    GameView.Children.Add(newBrick.brickObj);
                }


            }    

        }

        public void createEffect(double X, double Y, String effectType)
        {
            //Effect for hitting objects and ball impacts
            if (effectType == "Impact")
            {

                int maxEffects = random.Next(3, 5);

                for (int numOfEffects = 0; numOfEffects < maxEffects; numOfEffects++)
                { 
                    var newEffect = new BoxEffect(X, Y, "Scatter");
                    temporaryEffects.Add(newEffect);
                    GameView.Children.Add(newEffect.Effect);
                }
            }
            //Effect for breaking a brick
            else if (effectType == "Shatter")
            {

                int maxEffects = random.Next(5, 7);

                for (int numOfEffects = 0; numOfEffects < maxEffects; numOfEffects++)
                {
                    var newEffect = new BoxEffect(X, Y, "Fall");
                    temporaryEffects.Add(newEffect);
                    GameView.Children.Add(newEffect.Effect);
                }

            }
            //Effect for explosions
            else if (effectType == "Explode")
            {

                int maxEffects = random.Next(8, 10);
                int maxEffects2 = random.Next(4, 6);

                for (int numOfEffects = 0; numOfEffects < maxEffects; numOfEffects++)
                {
                    var newEffect = new BoxEffect(X, Y, "ExplosionOuter");
                    temporaryEffects.Add(newEffect);
                    GameView.Children.Add(newEffect.Effect);
                }

                for (int numOfEffects = 0; numOfEffects < maxEffects2; numOfEffects++)
                {
                    var newEffect = new BoxEffect(X, Y, "ExplosionInner");
                    temporaryEffects.Add(newEffect);
                    GameView.Children.Add(newEffect.Effect);
                }

            }
        }

        private void CreateLevelSelect()
        {
            //Create the level select using the grid
            for (int row = 0; row < 3; row++)
            {
                LevelGrid.RowDefinitions.Add(new RowDefinition());
            }

            for (int row = 0; row < 4; row++)
            {
                LevelGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    Button level = new Button
                    {
                        BackgroundColor = Colors.LightBlue,
                        Text = "Level " + (column+1 + (row * 4))
                        
                    };

                    LevelGrid.Add(level, column, row);

                    level.Pressed += LevelButton_Pressed;

                    //Check if the level is locked or not
                    if (level.Text == "Level 1" || (Preferences.Get(level.Text, false) == true))
                    {
                        level.IsEnabled = true;
                    }
                    else
                    {
                        level.IsEnabled = false;
                        level.BackgroundColor = Colors.DarkBlue;
                    }

                }
            }

        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await Task.Delay(50);
            if (bounceSound == null)
            {
                bounceSound = await LoadSound("bonk.mp3");// https://sounddino.com/en/effects/golf/
                breakSound = await LoadSound("hit.mp3");// Tabble Slam/Hit - u_x83es4hhhd - pixabay
                explodeSound = await LoadSound("explode.mp3");// HQ Explosion - Quaker540 (Freesound) - pixabay
                damageSound = await LoadSound("damage.mp3");// wood block - thomasjaunism (Freesound) - pixabay
                loseSound = await LoadSound("lose.mp3");// ono
                winSound = await LoadSound("success.mp3");// pixabay
                soundTrack1= await LoadSound("Terrorgan.mp3");// getsix - terrorgan
                soundTrack2 = await LoadSound("forestfunk.mp3");// Danny Baranowsky - Forest Funk(Ch 1 Light World)
                soundTrack3 = await LoadSound("stellarlight.mp3");// Yousuke Yasui - STELLAR LIGHT ~Arranged - ESCHATOS OST

                soundTrack1.Loop = true;
                soundTrack1.Volume = 0.5;
                soundTrack2.Loop = true;
                soundTrack2.Volume = 0.5;
                soundTrack3.Loop = true;
                soundTrack3.Volume = 0.5;
            }
        }

        private async Task<IAudioPlayer> LoadSound(string fileName)
        {
            return AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync(fileName));
        }

        private void PlaySound(IAudioPlayer sound)
        {
            if (_audioOn)
            {
                sound?.Play();
            }
        }

        private void LevelButton_Pressed(object? sender, EventArgs e)
        {
            var pressedButton = (Button)sender;
            String buttonNumber = pressedButton.Text;
            String[] splitText = buttonNumber.Split(' ');
            _gameLevel = int.Parse(splitText[1]);
            EndLevel("Change");
        }

        //private void LeftButton_Pressed(object sender, EventArgs e)
        //{
        //    paddleXAdjustment = -25;
        //}

        //private void Button_Released(object sender, EventArgs e)
        //{
        //    paddleXAdjustment = 0;
        //}

        //private void RightButton_Pressed(object sender, EventArgs e)
        //{
        //    paddleXAdjustment += 25;
        //}

        private void Player_Tapped(object sender, TappedEventArgs e)
        {
            //Get the position of here the player taps
            if (_gameRunning && !_gamePaused)
            {
                Point? relativeToContainerPosition = e.GetPosition((View)sender);
                paddleXAdjustment = ((int)relativeToContainerPosition.Value.X);
            } 
            else if (!_gamePaused)
            {
                //Start the game if it is not already started by tapping
                gameMessage.IsVisible = false;
                StartLevel(_gameLevel);
                _gameRunning = true;
            }

        }

        private void PauseButton_Pressed(object sender, EventArgs e)
        {

            //Pauses the game if it is running
            if (_gameRunning)
            {
                PauseGame();
            }

        }

        private void ClearDataButton_Pressed(object sender, EventArgs e)
        {

            //Clear preferences data to check if levels lock
            Preferences.Clear();

            ClearDataButton.IsVisible = false;
            ClearDataLabel.IsVisible = false;

            //Disable every level but level 1
            for (int levelButton = 2; levelButton < 12; levelButton++)
            {
                Button getButton = (Button)LevelGrid.ElementAt((levelButton - 1));
                getButton.IsEnabled = false;
            }

        }

        private void SoundButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            _audioOn = e.Value;
            Preferences.Set("audioOn", _audioOn);
            if (!_audioOn)
            {
                bounceSound?.Stop();
                breakSound?.Stop();
                explodeSound?.Stop();
                loseSound?.Stop();
                winSound?.Stop();

                //Pause the tracks so they continue here they last ended
                soundTrack1?.Pause();
                soundTrack2?.Pause();
                soundTrack3?.Pause();
            } else
            {
                //Resume level themes if the sound is back on
                if (_gameLevel <= 4)
                {

                    PlaySound(soundTrack1);

                }
                else if (_gameLevel <= 8)
                {

                    PlaySound(soundTrack2);

                }
                else if (_gameLevel <= 12)
                {

                    PlaySound(soundTrack3);

                }
            }

        }
    }
}
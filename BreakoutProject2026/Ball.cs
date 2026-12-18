namespace BreakoutProject2026
{
    public class Ball
    {
        //Class for the players ball
        public Image ballImage { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double defaultX { get; private set; }
        public double defaultY { get; private set; }
        public double Width { get; private set; } = 25;
        public double Height { get; private set; } = 25;
        public double velocityX { get; private set; } = 0;
        public double velocityY { get; private set; } = 4;
        public Ball(double x, double y)
        {

            X = x;
            Y = y;

            defaultX = x;
            defaultY = y;

            ballImage = new Image
            {
                Source = "cat.png",
                HeightRequest = Height,
                WidthRequest = Width,
                Aspect = Microsoft.Maui.Aspect.AspectFit,

            };

        }

        //Current hitbox for the ball
        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        //Used to calculate where the ball is in the next tick
        public Rect GetNextMove
        {
            get { return new Rect(X + velocityX, Y + velocityY, Width, Height); }
        }

        public void Move()
        {
            X += velocityX;
            Y += velocityY;
        }

        //Reset to the default position and velocity
        public void Reset()
        {
            X = defaultX;
            Y = defaultY;
            velocityX = 0;
            velocityY = 4;
        }
        //Manually overrides the velocity for x and y
        public void ChangeAngle(double calcX, double calcY)
        {
            velocityX = calcX;
            velocityY = calcY;
        }
        public void Bounce(String Direction)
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

    }

}

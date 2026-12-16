namespace BreakoutProject2026
{
    public class Ball
    {
        public Image ballImage { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 25;
        public double Height { get; private set; } = 25;
        public double velocityX { get; private set; } = 4;
        public double velocityY { get; private set; } = 4;
        public Ball(double x, double y)
        {

            X = x;
            Y = y;

            ballImage = new Image
            {
                Source = "cat.png",
                HeightRequest = Height,
                WidthRequest = Width,
                Aspect = Microsoft.Maui.Aspect.AspectFit,

            };

        }

        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        public Rect GetNextMove
        {
            get { return new Rect(X + velocityX, Y + velocityY, Width, Height); }
        }

        public void Move()
        {
            X += velocityX;
            Y += velocityY;
        }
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

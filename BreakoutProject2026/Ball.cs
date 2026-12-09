namespace BreakoutProject2026
{
    public class Ball
    {
        public Image ballImage { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 35;
        public double Height { get; private set; } = 35;
        public int velocityX = 5;
        public int velocityY = 5;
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

        public void Move()
        {
            X += velocityX;
            Y += velocityY;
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

namespace BreakoutProject2026
{
    public class Ball
    {
        public Image ballImage { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 35;
        public double Height { get; private set; } = 35;
        public Ball(){

            ballImage = new Image
            {
                Source = "cat.png",
                HeightRequest = 32,
                Aspect = Microsoft.Maui.Aspect.AspectFit,

            };

        }

    }
}

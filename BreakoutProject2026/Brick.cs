using Microsoft.Maui.Controls.Shapes;

namespace BreakoutProject2026
{
    public class Brick
    {
        //Class for the bricks
        public Rectangle brickObj { get; private set; }
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 40;
        public double Height { get; private set; } = 10;
        public int Health = 1; //Amount of hits a brick can take
        public bool BreakThrough = false; //Ball can go through if set to true, used for glass bricks
        public bool Explosive = false; //Explodes after being destroyed breaking other bricks near it

        public Brick(double x, double y, double brickWidth, double brickHeight, char brickType)
        {

            X = x;
            Y = y;

            Width = brickWidth;
            Height = brickHeight;

            brickObj = new Rectangle
            {
                Fill = new SolidColorBrush(Colors.White),
                WidthRequest = Width,
                HeightRequest = Height,
                HorizontalOptions = LayoutOptions.Center
            };

            //Change the brick appearance and stats based on the brick type
            if (brickType == '2')
            {
                brickObj.Fill = new SolidColorBrush(Colors.Grey);
                Health = 2;
            }
            else if (brickType == '3')
            {
                brickObj.Fill = new SolidColorBrush(Colors.DimGray);
                Health = 3;
            }
            else if (brickType == '4')
            {
                brickObj.Fill = new SolidColorBrush(Colors.DarkGray);
                Health = 4;
            }
            else if (brickType == 'G')
            {
                brickObj.Fill = new SolidColorBrush(Colors.LightSkyBlue);
                Health = 1;
                BreakThrough = true;
            }
            else if (brickType == 'E')
            {
                brickObj.Fill = new SolidColorBrush(Colors.Red);
                Health = 1;
                Explosive = true;
            }

        }
        //Hitbox for the brick
        public Rect CollisionHitbox
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        //Hitbox for the explosive bricks
        public Rect ExplosionHitbox
        {
            get { return new Rect(X, Y, Width * 2, Height * 2); }
        }

        public void ChangeHealthColor()
        {
            if (Health == 1)
            {
                brickObj.Fill = new SolidColorBrush(Colors.White);
            }
            else if (Health == 2)
            {
                brickObj.Fill = new SolidColorBrush(Colors.Gray);
            }
            else if (Health == 3)
            {
                brickObj.Fill = new SolidColorBrush(Colors.DimGray);
            }
        }

    }
}

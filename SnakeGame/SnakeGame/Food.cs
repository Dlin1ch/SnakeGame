using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGame
{
    public class Food : GameObject
    {
        public Food(int x, int y) : base(x, y) { }

        public override void Draw(Canvas canvas)
        {
            Rectangle rect = new Rectangle
            {
                Width = 20,
                Height = 20,
                Fill = Brushes.Red
            };
            Canvas.SetLeft(rect, Position.X * 20);
            Canvas.SetTop(rect, Position.Y * 20);
            canvas.Children.Add(rect);
        }
    }
}

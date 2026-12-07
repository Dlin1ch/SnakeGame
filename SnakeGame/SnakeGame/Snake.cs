using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGame
{
    public class Snake : GameObject
    {
        public List<Cell> Body { get; private set; }
        public int DirectionX { get; set; }
        public int DirectionY { get; set; }

        public Snake(int startX, int startY) : base(startX, startY)
        {
            Body = new List<Cell>();
            Body.Add(new Cell(startX, startY)); // Начальная длина 1
            DirectionX = 1; // Движение вправо
            DirectionY = 0;
        }

        public override void Draw(Canvas canvas)
        {
            foreach (Cell cell in Body)
            {
                Rectangle rect = new Rectangle
                {
                    Width = 20,
                    Height = 20,
                    Fill = Brushes.Green
                };
                Canvas.SetLeft(rect, cell.X * 20);
                Canvas.SetTop(rect, cell.Y * 20);
                canvas.Children.Add(rect);
            }
        }
    }
}

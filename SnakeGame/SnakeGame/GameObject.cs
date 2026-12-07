using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace SnakeGame
{
    public abstract class GameObject
    {
        // У всех объектов есть позиция
        public Cell Position { get; protected set; }

        protected GameObject(int x, int y)
        {
            Position = new Cell(x, y);
        }

        // Абстрактный метод: каждый объект рисуется по-своему
        public abstract void Draw(Canvas canvas);
    }
}

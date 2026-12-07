using System;
using System.Collections.Generic;
using System.Text;

namespace SnakeGame
{
    public class Cell
    {
        // Инкапсуляция: свойства только для чтения снаружи
        public int X { get; private set; }
        public int Y { get; private set; }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Проверка совпадения координат
        public bool IsEqual(Cell other)
        {
            return this.X == other.X && this.Y == other.Y;
        }
    }
}

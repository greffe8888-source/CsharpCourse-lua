using Csharp核心.Lesson1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp核心.Lesson3
{
    internal class Food : GameObject
    {
        
        public Food(Snake snake)
        {
            RandomPos(snake);
        }
        
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("¤");
        }
        public void RandomPos(Snake snake)
        {
            Random r = new Random();
            int x = r.Next(1, Game.w / 2 - 1)*2;
            int y = r.Next(1, Game.h - 4);
            pos = new Position(x, y);
            if (snake.CheckSamePos(pos))
            {
                RandomPos(snake);
            }
        }
    }
}

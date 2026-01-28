using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp核心.Lesson3
{
    enum E_SnakeBodyType
    {
        Head,
        Body,
    }
    internal class SnakeBody : GameObject
    {

        E_SnakeBodyType type;
        public SnakeBody(E_SnakeBodyType type, int x, int y)
        {
            this.type = type;
            pos = new Position(x, y);
        }
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = type == E_SnakeBodyType.Head ? ConsoleColor.Yellow : ConsoleColor.Green;
            Console.WriteLine(type == E_SnakeBodyType.Head ? "●" : "◎");
        }

    }
}

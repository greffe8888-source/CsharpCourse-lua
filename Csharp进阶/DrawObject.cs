using Csharp进阶;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp进阶
{

    enum E_DrawType
    {
        Wall,
        Cube,
        Line,
        Tank,
        Left_Ladder,
        Right_Ladder,
        Left_LongLadder,
        Right_LongLadder


    }
    class DrawObject : IDraw
    {
        public Position pos;
        public E_DrawType type;
        public DrawObject(E_DrawType type)
        {
            this.type = type;
        }
        public DrawObject(E_DrawType type, int x, int y) : this(type)
        {
            this.pos = new Position(x, y);
        }
        public void Draw()
        {
            if(pos.y < 0)
            {
                return;
            }
            Console.SetCursorPosition(pos.x, pos.y);
            switch (type)
            {
                case E_DrawType.Wall:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case E_DrawType.Cube:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case E_DrawType.Line:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case E_DrawType.Tank:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                case E_DrawType.Left_Ladder:
                   
                case E_DrawType.Right_Ladder:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case E_DrawType.Left_LongLadder:                
                case E_DrawType.Right_LongLadder:
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
                
            }
            Console.Write("■"); 
        }
        public void ClearDraw()
        {

            if (pos.y < 0)
            {
                return;
            }
            Console.SetCursorPosition(pos.x, pos.y);
            Console.Write("  ");
        }
        public void ChangeType(E_DrawType type)
        {
            this.type = type;
        }
    }
}

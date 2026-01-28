using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp核心.Lesson3
{
     enum E_Move
    {
        Up, Down, Left, Right
    }
    internal class Snake : IDraw
    {
       
        SnakeBody[] bodies;
        int nowNum;
        E_Move dir;
        public  Snake(int x, int y)
        {
            
            bodies = new SnakeBody[200];
            bodies[0] = new SnakeBody(E_SnakeBodyType.Head, x, y);
            nowNum = 1;
            dir = E_Move.Right;
        }
        public void Draw()
        {
            for (int i = 0; i < nowNum; i++)
            {
                bodies[i].Draw();
            }
        }
        public  void Move()
        {
            Console.SetCursorPosition(bodies[nowNum - 1].pos.x, bodies[nowNum - 1].pos.y);
            Console.Write("  ");
            for (int i = nowNum - 1; i > 0; i--)
            {
                bodies[i].pos = bodies[i - 1].pos;
            }
            switch (dir)
            {
                case E_Move.Up:
                    
                    bodies[0].pos.y--;
                    break;
                case E_Move.Down:
                    bodies[0].pos.y++;
                    break;
                case E_Move.Left:
                    bodies[0].pos.x -=2;
                    break;
                case E_Move.Right:
                    bodies[0].pos.x += 2;
                    break;
               
            }
        }
        public void ChangeDir(E_Move dir)
        {
            if (dir == this.dir || nowNum >1 && 
                (this.dir == E_Move.Left && dir == E_Move.Right ||
                 this.dir == E_Move.Right && dir == E_Move.Left ||
                 this.dir == E_Move.Up && dir == E_Move.Down ||
                 this.dir == E_Move.Down && dir == E_Move.Up)
                )
            {
                return;
            }
            this.dir = dir;
        }
        public bool CheckEnd(Map map)
        {

            for(int i = 0; i < map.walls.Length; i++)
            {
                if (bodies[0].pos == map.walls[i].pos)
                {
                    return true;
                }
                
            }
            for(int i = 1;i < nowNum; i ++)
            {
                if (bodies[0].pos == bodies[i].pos)
                {
                    return true;
                }
            }
            return false;
        }
        public bool CheckSamePos(Position p)
        {
            for(int i = 0; i < nowNum; i++)
            {
                if (bodies[i].pos == p)
                {
                    return true;
                }
            }
            return false;
        }
        public void CheckEatFood(Food food)
        {
            if(bodies[0].pos == food.pos)
            {
                food.RandomPos(this);
                AddBody();
            }
        }
        private void AddBody()
        {
            SnakeBody front = bodies[nowNum - 1];
            bodies[nowNum] = new SnakeBody(E_SnakeBodyType.Body, front.pos.x, front.pos.y);
            nowNum++;

        }
    }
}

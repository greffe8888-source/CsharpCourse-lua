using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Csharp核心.Lesson1;
using Csharp核心.Lesson3;
namespace Csharp核心.Lesson2
{
    internal class GameScene : ISceneUpdate
    {
        Map map;
        Snake snake;
        Food food;
        int updateIndex = 0;
        public GameScene()
        {
            snake = new Snake(40,10);
            map = new Map();
            food = new Food(snake);
        }
        public void Update()
        {
            
            
            if(updateIndex % 10000 == 0)
            {
                map.Draw();
                food.Draw();
                snake.Move();
                snake.Draw();

                
                if (snake.CheckEnd(map))
                {
                    Game.ChangeScene(E_SceneType.End);  
                }
                snake.CheckEatFood(food);
                updateIndex = 0;
            }
            updateIndex++;
            if (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        snake.ChangeDir(E_Move.Up);
                        break;
                    case ConsoleKey.A:
                        snake.ChangeDir(E_Move.Left);
                        break;
                    case ConsoleKey.S:
                        snake.ChangeDir(E_Move.Down);
                        break;
                    case ConsoleKey.D:
                        snake.ChangeDir(E_Move.Right);
                        break;
                }
            }
            

        }
    }
}

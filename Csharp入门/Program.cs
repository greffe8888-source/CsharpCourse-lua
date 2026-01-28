using System;
using System.Resources;
using System.Text;

namespace _3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int w = 50, h = 30;
            Console.CursorVisible = false;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);
            int nowSceneID = 1;
            string isWin = "";
            while (true)
            { bool isQuiteWhile = false;
                switch (nowSceneID)
                {
                    case 1:
                        Console.Clear();
                        Console.SetCursorPosition(w / 2 - 7, 8);
                        Console.Write("刘煜飞拯救东北雨姐");
                        int nowSelIndex = 0;
                        
                        while(true)
                        {
                            Console.SetCursorPosition(w / 2 - 4, 13);
                            Console.ForegroundColor = nowSelIndex == 0 ? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("开始游戏");
                            Console.SetCursorPosition(w / 2 - 4, 15);
                            Console.ForegroundColor = nowSelIndex == 1 ? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("退出游戏");
                            char input = Console.ReadKey(true).KeyChar;
                            switch (input)
                            {
                                case 'W':
                                case 'w':
                                    nowSelIndex--;
                                    if(nowSelIndex<0)
                                    { 
                                        nowSelIndex = 0;
                                    }

                                    break;
                                case 's':
                                case 'S':
                                    nowSelIndex++;
                                    if(nowSelIndex>1)
                                    {
                                        nowSelIndex = 1;
                                    }
                                    break;
                                case 'j':
                                case 'J':
                                    if (nowSelIndex == 0)
                                    {
                                        nowSceneID = 2;
                                        isQuiteWhile = true;
                                    }
                                    else
                                    {
                                        Environment.Exit(0);
                                    }
                                    break;
                                
                            }
                            if (isQuiteWhile)
                            { break; }
                        }
                        break;
                    case 2:
                        Console.Clear();
                        Random r = new Random();
                        int bossX = 24, bossY = 15, bossHp = 100;
                        int playerX = 4, playerY = 5, playerHp = 100;
                        int princessX = 24, princessY = 5;
                        char playerInput;
                        bool isFight = false, isOver = false;
                        Console.ForegroundColor = ConsoleColor.Red;
                        for (int i = 0; i <= w - 2; i += 2)
                        {
                            Console.SetCursorPosition(i, 0);
                            Console.Write("■");
                            Console.SetCursorPosition(i, h - 6);
                            Console.Write("■");
                            Console.SetCursorPosition(i, h - 1);
                            Console.Write("■");
                        }

                        for (int i = 0; i < h; i++)
                        {
                            Console.SetCursorPosition(0, i);
                            Console.Write("■");
                            Console.SetCursorPosition(w - 2, i);
                            Console.Write("■");
                        }
                        if (bossHp > 0)
                        {
                            Console.SetCursorPosition(bossX, bossY);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("■");
                        }


                        
                        while (true)
                        {
                           
                            Console.SetCursorPosition(playerX, playerY);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("●");

                            playerInput = Console.ReadKey(true).KeyChar;
                            Console.SetCursorPosition(playerX, playerY);

                            Console.Write("  ");
                            if (isFight)
                            {
                                
                                if (playerInput == 'j' ||  playerInput == 'j')
                                {
                                    if (playerHp <= 0)
                                    {
                                        nowSceneID = 3;
                                        break;
                                    }
                                    else if (bossHp <= 0)
                                    {
                                        Console.SetCursorPosition(bossX, bossY);
                                        Console.Write("  ");
                                        Console.SetCursorPosition(princessX, princessY);
                                        Console.ForegroundColor= ConsoleColor.Blue;
                                        Console.Write("◀");
                                        isFight = false;
                                       
                                    }
                                    int atk = r.Next(8,12);
                                   bossHp -= atk;
                                   Console.ForegroundColor= ConsoleColor.Green;
                                    Console.SetCursorPosition(2, h - 4);
                                    Console.Write("                                       ");
                                    Console.SetCursorPosition(2, h - 4);
                                    Console.Write("你对boss造成了{0}点伤害,boss剩余血量为{1}",atk,bossHp);
                                    if(bossHp > 0)
                                    {
                                        atk = r.Next(7,12);
                                        playerHp -= atk;

                                       
                                        if(playerHp <= 0)
                                        {
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("                                      ");
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("很遗憾你战败了");
                                            nowSceneID = 3;
                                            isWin = "游戏失败";
                                            
                                        }
                                        else
                                        {
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("                                       ");
                                            
                                            Console.ForegroundColor = ConsoleColor.Yellow;
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("boss对你造成了{0}点伤害,你剩余血量为{1}", atk, playerHp);
                                        }

                                    }
                                    else
                                    {
                                        Console.SetCursorPosition(2,h - 5);
                                        Console.Write("                                       ");
                                        Console.SetCursorPosition(2, h - 4);
                                        Console.Write("                                       ");
                                        Console.SetCursorPosition(2, h - 3);
                                        Console.Write("                                       ");
                                        Console.SetCursorPosition(2, h - 5);
                                        Console.Write("你战胜了boss，快去营救东北雨姐");
                                        
                                        Console.SetCursorPosition(2, h - 4);
                                        Console.Write("                                         ");
                                        Console.SetCursorPosition(2, h - 4);
                                        Console.Write("前往东北雨姐身边按J继续");
                                        

                                    }


                                }
                            }
                            else
                            {
                                

                                switch (playerInput)
                                {
                                    case 'W':
                                    case 'w':
                                        playerY--;
                                        if (playerY < 1)
                                        {
                                            playerY = 1;

                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerY++;
                                        }
                                        else if(playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {
                                            playerY++;
                                        }
                                        break;
                                    case 'A':
                                    case 'a':
                                        playerX -= 2;

                                        if (playerX < 2)
                                        {
                                            playerX = 2;

                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerX += 2;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {
                                            playerX += 2;
                                        }
                                        break;
                                    case 'S':
                                    case 's':
                                        playerY++;

                                        if (playerY > h - 7)
                                        {
                                            playerY--;

                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerY--;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {
                                            playerY--;
                                        }
                                        break;
                                    case 'D':
                                    case 'd':
                                        playerX += 2;
                                        if (playerX > w - 4)
                                        {
                                            playerX -= 2;

                                        }
                                        else if (playerX == bossX && playerY == bossY && bossHp > 0)
                                        {
                                            playerX -= 2;
                                        }
                                        else if (playerX == princessX && playerY == princessY && bossHp <= 0)
                                        {
                                            playerX -= 2;
                                        }
                                        break;
                                    case 'J':
                                    case 'j':
                                        if ((playerX == bossX && playerY == bossY - 1 ||
                                            playerX == bossX && playerY == bossY + 1 ||
                                            playerX == bossX - 2 && playerY == bossY ||
                                            playerX == bossX + 2 && playerY == bossY) && bossHp > 0)
                                        {
                                            isFight = true;
                                            Console.SetCursorPosition(2, h - 5);
                                            Console.ForegroundColor = ConsoleColor.White;
                                            Console.Write("开始战斗，按J继续");
                                            Console.SetCursorPosition(2, h - 4);
                                            Console.Write("玩家当前血量为{0}", playerHp);
                                            Console.SetCursorPosition(2, h - 3);
                                            Console.Write("boss当前血量为{0}", bossHp);




                                        }
                                        else if ((playerX == princessX && playerY == princessY - 1 ||
                                            playerX == princessX && playerY == princessY + 1 ||
                                            playerX == princessX - 2 && playerY == princessY ||
                                            playerX == princessX + 2 && playerY == princessY) && bossHp <= 0)
                                        {
                                            isWin = "游戏胜利";
                                            nowSceneID = 3;
                                            isOver = true;
                                            break;
                                        }

                                        break;

                                }
                            
                                if (isOver)
                                {
                                    break;
                                }
                            }
                            
                        }
                        break;
                    case 3: 
                        Console.Clear();
                        Console.SetCursorPosition(w / 2 - 4, 5);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("GameOver");
                        Console.SetCursorPosition(w / 2 - 4, 7);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(isWin);
                        int nowSelEndIndex = 0;
                        while (true) {
                             isQuiteWhile = false; 
                            Console.SetCursorPosition(w / 2 - 6, 9);
                            Console.ForegroundColor = nowSelEndIndex == 0? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("回到开始界面");
                            Console.SetCursorPosition(w / 2 - 4, 10);
                            Console.ForegroundColor = nowSelEndIndex ==1 ? ConsoleColor.Red : ConsoleColor.White;
                            Console.Write("退出游戏");
                            char input = Console.ReadKey(true).KeyChar;
                            switch (input) {
                                case 'W':
                                case'w':nowSelEndIndex--;
                                    if(nowSelEndIndex < 0)
                                    {
                                        nowSelEndIndex = 0;
                                    }
                                    break;
                                case 'S':
                                case 's':
                                    nowSelEndIndex++;
                                    if (nowSelEndIndex > 0)
                                    {
                                        nowSelEndIndex = 1;
                                    }
                                    break;
                                case 'J':
                                case 'j':
                                    if (nowSelEndIndex == 0)
                                    {
                                        nowSceneID = 1;
                                        isQuiteWhile = true;

                                       
                                    }
                                    else { 
                                        Environment.Exit(0);
                                       
                                    }
                                    break;
                                    
                             }
                            if (isQuiteWhile)
                            {
                                break;



                            }
                        
                        
                        }


                        break;


                }



            }

        }







    }





}         

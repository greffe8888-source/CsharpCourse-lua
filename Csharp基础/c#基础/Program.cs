namespace c_基础
{
    #region 场景枚举
    enum E_SceneType
    {
        Begin,
        Game,
        End,
    }
    #endregion
    #region 格子结构体和枚举
    enum E_GridType
    {
        Normal,
        Boom,
        Pause,
        Tunnel,
    }
    struct Vector2
    {
        public int x;
        public int y;
        public Vector2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
    struct Grid
    {   
        public E_GridType type;
        public Vector2 pos;
        
        public Grid(E_GridType type, int x, int y)
        {
            pos.x = x;
            pos.y = y;
            this.type = type;

        }
        public void Draw()
        { 
            Console.SetCursorPosition(pos.x, pos.y);
            switch (type)
            {
                case E_GridType.Normal:
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("□");
                    break;
                case E_GridType.Boom:
                    Console.ForegroundColor = ConsoleColor.Red;    
                    Console.Write("●");
                    break;
                case E_GridType.Pause:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("║");
                    break;
                case E_GridType.Tunnel:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("¤");
                    break;
                default:
                    break;
            }
        }
        
    }
    #endregion
    #region 地图结构体
    struct Map
    {
        public Grid[] girds;
        public Map(int x, int y, int num)
        {
            girds = new Grid[num]; 
            int indexX = 0;
            int indexY = 0;
            int stepNum = 2;
            Random r = new Random();
            int randomNum;
            for(int i = 0; i < num; i++)
            {
                randomNum = r.Next(0,101);
                if(randomNum < 85 || i == 0 || i == num - 1)
                {
                    girds[i].type = E_GridType.Normal;
                }
                else if(randomNum >= 85 &&  randomNum < 90)
                {
                    girds[i].type = E_GridType.Boom;
                }
                else if(randomNum >= 90 && randomNum < 95)
                {
                    girds[i].type = E_GridType.Pause;
                }
                else
                {
                    girds[i].type= E_GridType.Tunnel;
                }

               
                girds[i].pos = new Vector2 (x, y); 
                if( indexX == 10)
                {
                    y += 1;
                    indexY++;
                    if( indexY == 2)
                    {
                        indexX = 0;
                        indexY = 0;
                        stepNum = -stepNum;
                    }
                }
                else
                {
                    x += stepNum;
                    indexX++;
                }
            }
        }
        public void Draw()
        {
            for(int i = 0; i < girds.Length; i++)
            {
                girds[i].Draw();
            }
        }
    }
    #endregion
    #region 玩家结构体和枚举
    enum E_PlayerType
    {   
        Player,
        Computer,

    }
    struct Player
    {
        public E_PlayerType type;
        public int nowIndex;
        public bool isPause;
        public Player(int index, E_PlayerType type)
        {
            nowIndex = index;
            this.type = type;
            isPause = false;

        }
        public void Draw(Map mapInfo)
        {
            Grid grid = mapInfo.girds[nowIndex];

            Console.SetCursorPosition(grid.pos.x, grid.pos.y);
            switch (type)
            {
                case E_PlayerType.Player:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("★");
                    break;
                case E_PlayerType.Computer:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write("▲");
                    break;
                
            }


        }
    }
        

    

    #endregion
    internal class Program
    {
        #region 控制台初始化
        static void Window(int w, int h)
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);
        }
        #endregion
        #region 绘制玩家
        static void DrawPlayer(Player player, Player computer, Map map)
        {
            if(player.nowIndex == computer.nowIndex)
            { 
                Grid grid = map.girds[player.nowIndex];
                Console.SetCursorPosition(grid.pos.x, grid.pos.y);
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("◎");

            }
            else
            {
                player.Draw(map);
                computer.Draw(map);
            }
        }       
        #endregion
        #region 开始场景
        static void BeginScene(int w, int h, ref E_SceneType sceneType)
        {
            Console.SetCursorPosition(sceneType == E_SceneType.Begin ?  w / 2 - 3 : w / 2 - 4, 8);
            Console.Write(sceneType == E_SceneType.Begin? "飞行棋" : "游戏结束");
            int nowSelIndex = 0;
            bool isQuite = false;
            while (true)
            {
                Console.SetCursorPosition(sceneType == E_SceneType.Begin ? w / 2 - 4 : w / 2 - 5, 13);
                Console.ForegroundColor = nowSelIndex == 0 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write(sceneType == E_SceneType.Begin ? "开始游戏" : "回到主菜单");
                Console.SetCursorPosition(w / 2 - 4, 15);
                Console.ForegroundColor = nowSelIndex == 1 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("退出游戏");
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        nowSelIndex--;
                        if (nowSelIndex < 0)
                        {
                            nowSelIndex = 0;
                        }
                        break;
                    case ConsoleKey.S:
                        nowSelIndex++;
                        if (nowSelIndex > 1)
                        {
                            nowSelIndex = 1;
                        }
                        break;
                    case ConsoleKey.J:
                        if (nowSelIndex == 0)
                        {
                            sceneType = sceneType == E_SceneType.Begin ? E_SceneType.Game : E_SceneType.Begin;
                            isQuite = true;
                        }
                        else
                        {
                            Environment.Exit(0);
                        }
                       
                        break;
                }
                if (isQuite)
                {
                    break;
                }
            }

        }
        #endregion
        #region 游戏场景
        static void GameScene(int w, int h, ref E_SceneType sceneType )
        {
            Console.ForegroundColor = ConsoleColor.Red;
            for(int i = 0; i < w ; i+=2)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write("■");
                Console.SetCursorPosition(i, h - 1);
                Console.Write("■");
                Console.SetCursorPosition(i, h - 6);
                Console.Write("■");
                Console.SetCursorPosition(i, h - 11);
                Console.Write("■");
            }
            for(int i = 0; i < h; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("■");
                Console.SetCursorPosition(w - 2, i);
                Console.Write("■");
            }
            Console.ForegroundColor= ConsoleColor.White;
            Console.SetCursorPosition(2, h - 10);
            Console.Write("□:普通格子");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(2, h - 9);
            Console.Write("║:暂停,一回合不动");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(26, h - 9);
            Console.Write("●:炸弹，倒退五格");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(2, h - 8);
            Console.Write("¤:时空隧道，随机倒退，暂停，换位置");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(2, h - 7);
            Console.Write("★:玩家");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.SetCursorPosition(12, h - 7);
            Console.Write("▲:电脑");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.SetCursorPosition(22, h - 7);
            Console.Write("◎:玩家电脑重合");
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, h - 5);
            Console.Write("按任意键开始扔色子");

            Map map = new Map(14 , 3, 80);
            map.Draw();
            Player player = new Player(0, E_PlayerType.Player);
            Player computer = new Player(0, E_PlayerType.Computer);
            DrawPlayer(player, computer,map);
            bool isGameOver;
            while (true)
            {
                Console.ReadKey(true);
                isGameOver = RandomMove(w, h, ref player, ref computer, ref map);
                map.Draw();
                DrawPlayer(player, computer,map); 
                if (isGameOver)
                {
                    Console.ReadKey(true);
                    sceneType = E_SceneType.End;
                    break;
                }
                Console.ReadKey(true);
                isGameOver = RandomMove(w, h, ref computer, ref player, ref map);
                map.Draw();
                DrawPlayer(player, computer, map);
                if (isGameOver)
                {
                    Console.ReadKey(true);
                    sceneType = E_SceneType.End;
                    break;
                }

            }

        }
        static bool RandomMove(int w,int h, ref Player p,  ref Player otherp , ref Map map)
        {
            Console.SetCursorPosition(2, h - 5);
            Console.Write("                                           ");
            Console.SetCursorPosition(2, h - 4);
            Console.Write("                                           ");
            Console.SetCursorPosition(2, h - 3);
            Console.Write("                                           ");
            Console.SetCursorPosition(2, h - 2);
            Console.Write("                                           ");
            Console.ForegroundColor = p.type == E_PlayerType.Player ? ConsoleColor.Cyan : ConsoleColor.Magenta;

            if (p.isPause)
            {
                Console.SetCursorPosition(2, h - 5);
                Console.Write("处于暂停点，{0}需要暂停一回合", p.type == E_PlayerType.Player ? "你" : "电脑");
                Console.SetCursorPosition(2, h - 4);
                Console.Write("请按任意键，让{0}开始扔色子", p.type == E_PlayerType.Player ? "电脑" : "你");
                p.isPause = false;
                return false;
            }
            Random r = new Random();
            int randomNum = r.Next(1,7);
            p.nowIndex += randomNum;
            Console.SetCursorPosition(2, h - 5);
            Console.Write("{0}扔出的点数为：{1}", p.type == E_PlayerType.Player ? "你" : "电脑",randomNum);
            if(p.nowIndex >= map.girds.Length - 1)
            {
                p.nowIndex = map.girds.Length - 1;
                Console.SetCursorPosition(2, h - 4);
                if (p.type == E_PlayerType.Player)
                {
                    Console.Write("恭喜你，率先到达终点");

                }
                else
                {
                    Console.Write("很遗憾，电脑率先到达终点");
                }
                Console.SetCursorPosition(2, h - 3);
                Console.Write("请按任意键结束游戏");
                return true;
            }
            else
            {
                Grid grid = map.girds[p.nowIndex];
                switch (grid.type)
                {
                    case E_GridType.Normal:
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}到了一个安全位置", p.type == E_PlayerType.Player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键，让{0}开始扔色子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                    case E_GridType.Boom:
                        p.nowIndex -= 5;
                        if(p.nowIndex < 0)
                        {
                            p.nowIndex = 0;
                        }
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了炸弹，退后五格", p.type == E_PlayerType.Player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键，让{0}开始扔色子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                    case E_GridType.Pause:
                        p.isPause = true;
                        break;
                    case E_GridType.Tunnel:
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了时空隧道", p.type == E_PlayerType.Player ? "你" : "电脑");
                        
                        randomNum = r.Next(1,91);
                        if(randomNum <= 30)
                        {
                            p.nowIndex -= 5;
                            if (p.nowIndex < 0)
                            {
                                p.nowIndex = 0;
                            }
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("触发倒退五格");
                        }
                        else if(randomNum <=60)
                        {
                            p.isPause = true;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("触发暂停一回合");
                        }
                        else if(randomNum <= 90)
                        {
                            int temp = p.nowIndex;
                            p.nowIndex = otherp.nowIndex;
                            otherp.nowIndex = temp;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("双方交换位置");
                        }
                        Console.SetCursorPosition(2, h - 2);
                        Console.Write("请按任意键，让{0}开始扔色子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                   
                }
            }
            return false;
        }
        #endregion
        #region 结束场景

        #endregion

        static void Main(string[] args)
        {
            
            int w = 50, h = 30;
            Window(w, h);
            E_SceneType sceneType = E_SceneType.Begin;
            while (true)
            {
                switch (sceneType)
                {
                    case E_SceneType.Begin:
                        Console.Clear();
                        BeginScene(w, h, ref sceneType);
                        break;
                    case E_SceneType.Game:
                        Console.Clear();

                        GameScene(w, h, ref sceneType);
                        break;
                    case E_SceneType.End:
                        Console.Clear();
                        BeginScene(w, h, ref sceneType);
                        break;

                }



            }
        }
    }
}

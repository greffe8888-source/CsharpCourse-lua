using Csharp进阶;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_进阶
{
    enum E_ChangeType
    {
        Left,
        Right
    }
    class BlockWorker : IDraw
    {
        private List<DrawObject> blocks;
        private Dictionary<E_DrawType, BlockInfo> blockInfoDic;
        private BlockInfo nowBlockInfo;
        private int nowInforIndex;
        public BlockWorker()
        {
            blockInfoDic = new Dictionary<E_DrawType, BlockInfo>()
            {
                { E_DrawType.Cube, new BlockInfo(E_DrawType.Cube) },
                { E_DrawType.Line, new BlockInfo(E_DrawType.Line) },
                { E_DrawType.Tank, new BlockInfo(E_DrawType.Tank) },
                { E_DrawType.Left_Ladder, new BlockInfo(E_DrawType.Left_Ladder) },
                { E_DrawType.Right_Ladder, new BlockInfo(E_DrawType.Right_Ladder) },
                { E_DrawType.Left_LongLadder, new BlockInfo(E_DrawType.Left_LongLadder) },
                { E_DrawType.Right_LongLadder, new BlockInfo(E_DrawType.Right_LongLadder) }

                
            };
            RandomCreateBlock();
        }

        public void Draw()
        {
            for (int i = 0; i < blocks.Count; i++)
            {
                blocks[i].Draw();
            }
        }

        public void RandomCreateBlock()
        {
            Random random = new Random();
            E_DrawType type = (E_DrawType)random.Next(1, 8);
            blocks = new List<DrawObject>()
            {
                new DrawObject(type),
                new DrawObject(type),
                new DrawObject(type),
                new DrawObject(type)
            };
            blocks[0].pos = new Position(24, -5);
            nowBlockInfo = blockInfoDic[type];
            nowInforIndex = random.Next(0, nowBlockInfo.Count);
            Position[] pos = nowBlockInfo[nowInforIndex];
            for(int i = 0; i < pos.Length; i++)
            {
               blocks[i + 1].pos = pos[i] + blocks[0].pos;
            }
        }
        public void ClearDraw()
        {
            for(int i = 0;i < blocks.Count; i++)
            {
                blocks[i].ClearDraw();
            }
        }
        public void Change(E_ChangeType type)
        {
            ClearDraw();
            switch (type)
            {
                case E_ChangeType.Left:
                    nowInforIndex--;
                    if(nowInforIndex < 0)
                    {
                        nowInforIndex = nowBlockInfo.Count - 1;
                    }
                    break;
                case E_ChangeType.Right:
                    nowInforIndex++;
                    if(nowInforIndex > nowBlockInfo.Count - 1)
                    {
                        nowInforIndex = 0;
                    }
                    break;
                
            }
            Position[] pos = nowBlockInfo[nowInforIndex];
            for (int i = 0; i < pos.Length; i++)
            {
                blocks[i + 1].pos = pos[i] + blocks[0].pos;
            }
            
        }
        public bool CanChange(E_ChangeType type, Map map)
        {
            int nowIndex = nowInforIndex;
            switch (type)
            {
                case E_ChangeType.Left:
                    nowIndex--;
                    if (nowIndex < 0)
                    {
                        nowIndex = nowBlockInfo.Count - 1;
                    }
                    break;
                case E_ChangeType.Right:
                    nowIndex++;
                    if (nowIndex > nowBlockInfo.Count - 1)
                    {
                        nowIndex = 0;
                    }
                    break;

            }
            Position[] nowPos =nowBlockInfo[nowIndex];
            Position temPos;
            for(int i = 0;i < nowPos.Length; i++)
            {
                temPos = nowPos[i] + blocks[0].pos;
                if (temPos.x < 2 || temPos.x >= Game.w - 2 || temPos.y >= Game.h - 6)
                {
                    return false;
                }
            }
            for (int i = 0; i < nowPos.Length; i++)
            {
                temPos = nowPos[i] + blocks[0].pos;
                for(int j = 0; j < map.dynamicWalls.Count; j++)
                {
                    if(temPos == map.dynamicWalls[j].pos)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        public void Move(E_ChangeType type)
        {
           ClearDraw();
            Position pos = new Position(type == E_ChangeType.Left ? -2 : 2, 0);
            
            for(int i = 0; i < blocks.Count; i++)
            {
               blocks[i].pos += pos;
            }
        }
        public bool CanMove(E_ChangeType type, Map map)
        {
            Position movePos = new Position(type == E_ChangeType.Left ? -2 : 2, 0);
            Position pos;

            for (int i = 0; i < blocks.Count; i++)
            {
                pos = blocks[i].pos + movePos;
                if(pos.x < 2 || pos.x >= Game.w - 2)
                {
                    return false ;
                }
                
            }
            for (int i = 0; i < blocks.Count; i++)
            {
                pos = blocks[i].pos + movePos;
               for(int j = 0; j < map.dynamicWalls.Count; j++)
                {
                    if(pos == map.dynamicWalls[j].pos)
                    {
                        return false;
                    }
                }

            }
            return true;

        }
        public void AutoMove()
        {
            ClearDraw();
            Position downMove = new Position(0, 1);
            for(int i = 0;i < blocks.Count;i++)
            {
                blocks[i].pos += downMove;
            }
            Draw();
        }
        public bool CanMove(Map map)
        {
            Position pos;
            Position movePos = new Position(0, 1);  
            for(int i = 0; i < blocks.Count; i++)
            {
                pos = blocks[i].pos + movePos;
                if(pos.y >= Game.h - 6)
                {
                    map.AddWalls(blocks);
                    RandomCreateBlock();
                    return false;
                }
            }
            for(int i = 0; i < blocks.Count; i++)
            {
                pos = blocks[i].pos + movePos;
                for (int j = 0; j < map.dynamicWalls.Count; j++)
                {
                    if (pos == map.dynamicWalls[j].pos)
                    {
                        map.AddWalls(blocks);
                        RandomCreateBlock();
                        return false; 
                    }
                }

            }
            return true;
        }
    }
}

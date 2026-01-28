using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Csharp进阶
{
    class Map : IDraw
    {
        private GameScene scene;
        private List<DrawObject> walls = new List<DrawObject>();
        public List<DrawObject> dynamicWalls = new List<DrawObject>();
        private int[] recordInfo;
        private int w;
        public Map(GameScene scene)
        {
            this.scene = scene;
            recordInfo = new int[Game.h - 6];
            for (int i = 0; i < Game.w; i+=2)
            {
                walls.Add(new DrawObject(E_DrawType.Wall, i, Game.h - 6));
                w++;
            }
            w -= 2;
            for (int i = 0; i < Game.h - 5; i ++)
            {
                walls.Add(new DrawObject(E_DrawType.Wall, 0, i));

            }
            for (int i = 0; i < Game.h - 5; i++)
            {
                walls.Add(new DrawObject(E_DrawType.Wall, Game.w - 2, i));

            }
        }

        public void Draw()
        {
            for(int i = 0;i < walls.Count; i++)
            {
                walls[i].Draw();
            }
            for(int i = 0; i < dynamicWalls.Count; i++)
            {
                dynamicWalls[i].Draw();
            }
        }
        public void CheakClear()
        {
            List<DrawObject> delList = new List<DrawObject>();
            for(int i = 0; i < recordInfo.Length; i++)
            {
                if (recordInfo[i] == w)
                {
                    for(int j = 0; j < dynamicWalls.Count; j++)
                    {
                        if( i == Game.h - 7 - dynamicWalls[j].pos.y)
                        {
                            delList.Add(dynamicWalls[j]);
                        }
                        else if ( i < Game.h - 7 - dynamicWalls[j].pos.y)
                        {
                            dynamicWalls[j].pos.y++;
                        }
                    }
                    for(int j = 0; j < delList.Count; j++)
                    {
                        dynamicWalls.Remove(delList[j]);
                    }
                    for(int j = i; j < recordInfo.Length - 1; j++)
                    {
                        recordInfo[j] = recordInfo[j + 1];
                    }
                    recordInfo[recordInfo.Length - 1] = 0;
                    CheakClear();
                    break;
                }
            }
        }
        public void ClearDraw()
        {
            for (int i = 0; i < dynamicWalls.Count; i++)
            {
                dynamicWalls[i].ClearDraw();
            }
        }
        public void AddWalls(List<DrawObject> walls)
        {
            for(int i =0;i<walls.Count;i++)
            {
                walls[i].ChangeType(E_DrawType.Wall);
                dynamicWalls.Add(walls[i]);
                if(walls[i].pos.y <= 0)
                {
                    scene.StopThread();
                    Game.ChangeScene(E_SceneType.End);
                    return;
                }
                recordInfo[Game.h - 7 - walls[i].pos.y] += 1;

            }
            ClearDraw();
            CheakClear();
            Draw();
        }
    }
}

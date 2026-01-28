using Csharp进阶;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C_进阶
{
    class BlockInfo
    {
        private List<Position[]> list;
        public BlockInfo(E_DrawType type)
        {
            list = new List<Position[]>();
            switch (type)
            {

                case E_DrawType.Cube:
                    list.Add(new Position[3]
                    {
                        new Position(2, 0),
                         new Position(0, 1),
                          new Position(2, 1)
                    });

                    break;
                case E_DrawType.Line:
                    list.Add(new Position[3]
                   {
                        new Position(0, -1),
                         new Position(0, 1),
                          new Position(0, 2)
                   });
                    list.Add(new Position[3]
                 {
                        new Position(-4, 0),
                         new Position(-2, 0),
                          new Position(2, 0)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(0, -2),
                         new Position(0, -1),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(2, 0),
                          new Position(4, 0)
                 });
                    break;
                case E_DrawType.Tank:
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(2, 0),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(-2, 0),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(-2, 0),
                          new Position(2, 0)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(2, 0),
                          new Position(0, 1)
                 });
                    break;
                case E_DrawType.Right_Ladder:
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(2, 0),
                          new Position(2, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(2, 0),
                         new Position(-2, 1),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, -1),
                         new Position(-2, 0),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(0, -1),
                          new Position(2, -1)
                 });
                    break;
                case E_DrawType.Left_Ladder:
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(-2, 0),
                          new Position(-2, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, -1),
                         new Position(0, -1),
                          new Position(2, 0)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(2, -1),
                         new Position(2, 0),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(0, 1),
                          new Position(2, 1)
                 });
                    break;
                case E_DrawType.Left_LongLadder:
                    list.Add(new Position[3]
                 {
                        new Position(-2, -1),
                         new Position(0, -1),
                          new Position(0, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(2, 1),
                          new Position(2, 0)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(0, -1),
                         new Position(0, 1),
                          new Position(2, 1)
                 });
                    list.Add(new Position[3]
                 {
                        new Position(-2, 0),
                         new Position(-2, 1),
                          new Position(2, 0)
                 });
                    break;
                case E_DrawType.Right_LongLadder:
                    list.Add(new Position[3]{
                        new Position(0,-1),
                        new Position(0,1),
                        new Position(2,-1)
                    });
                    list.Add(new Position[3]{
                        new Position(2,0),
                        new Position(-2,0),
                        new Position(2,1)
                    });
                    list.Add(new Position[3]{
                        new Position(0,-1),
                        new Position(-2,1),
                        new Position(0,1)
                    });
                    list.Add(new Position[3]{
                        new Position(-2,-1),
                        new Position(-2,0),
                        new Position(2,0)
                    });
                    break;


            }

        }
        public Position[] this[int index]
        {
            get
            {
                if(index < 0)
                {
                    return list[0];

                }
                else if(index >= list.Count)
                {
                    return list[list.Count-1];
                }
                else
                {
                    return list[index];
                }
            }
        }
        public int Count
        {
            get => list.Count;
        }

    }
}

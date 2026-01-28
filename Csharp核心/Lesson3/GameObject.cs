using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp核心.Lesson3
{
    internal abstract class GameObject : IDraw
    {
        public abstract void Draw();
        public Position pos;

       
    }
}

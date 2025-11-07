using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalloweenProject
{
    internal abstract class Sprite
    {
        protected int x, y;
        protected int width, height;

        protected static Random random = new Random();

        public Sprite(int width, int height)
        {
            x = random.Next(0, Console.WindowWidth - width);
            y = random.Next(0, Console.WindowHeight - height);

            this.width = width;
            this.height = height;
        }



        public abstract void Draw();

        public abstract void Move();

    }
}

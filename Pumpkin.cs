using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalloweenProject
{
    internal class Pumpkin : Sprite
    {
        int vx = 2;
        int vy = 1;

        public Pumpkin() : base(5, 3)
        {

        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.SetCursorPosition(x, y); Console.Write(@" _/_");
            Console.SetCursorPosition(x, y + 1); Console.Write(@"/0 0\");
            Console.SetCursorPosition(x, y + 2); Console.Write(@"\\_//");
        }

        public override void Move()
        {
            x += vx;

            if (x >= Console.WindowWidth - width - 1)
            {
                vx = -vx;
            }

            if (x <= 1)
            {
                vx = -vx;
            }


            y += vy;

            if (y >= Console.WindowHeight - height - 1)
            {
                vy = -vy;
            }

            if (y <= 1)
            {
                vy = -vy;
            }
        }
    }
}

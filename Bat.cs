using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalloweenProject
{
    internal class Bat : Sprite
    {
        int vx = 1;
        int vy = 2;

        public Bat() : base(4, 6)
        {
        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.SetCursorPosition(x, y); Console.Write(@"  _   ,_,   _");
            Console.SetCursorPosition(x, y + 1); Console.Write(@" / `'=) (='` \");
            Console.SetCursorPosition(x, y + 2); Console.Write(@"/.-.-.\ /.-.-.\ ");
            Console.SetCursorPosition(x, y + 3); Console.Write(@"`      ""      `");
        }

        public override void Move()
        {
            x += vx;

            if (x >= Console.WindowWidth - width - 13)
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

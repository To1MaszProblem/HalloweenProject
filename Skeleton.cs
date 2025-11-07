using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalloweenProject
{
    internal class Skeleton : Sprite
    {
        int vx = 2;

        public Skeleton() : base(0, 13)
        {
        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(x, y); Console.Write(@"      .-.");
            Console.SetCursorPosition(x, y + 1); Console.Write(@"     (o.o)");
            Console.SetCursorPosition(x, y + 2); Console.Write(@"      |=|");
            Console.SetCursorPosition(x, y + 3); Console.Write(@"     __|__");
            Console.SetCursorPosition(x, y + 4); Console.Write(@"   //.=|=.\\");
            Console.SetCursorPosition(x, y + 5); Console.Write(@"  // .=|=. \\");
            Console.SetCursorPosition(x, y + 6); Console.Write(@"  \\ .=|=. //");
            Console.SetCursorPosition(x, y + 7); Console.Write(@"   \\(_=_)//");
            Console.SetCursorPosition(x, y + 8); Console.Write(@"    (:| |:)");
            Console.SetCursorPosition(x, y + 9); Console.Write(@"     || ||");
            Console.SetCursorPosition(x, y + 10); Console.Write(@"     () ()");
            Console.SetCursorPosition(x, y + 11); Console.Write(@"     || ||");
            Console.SetCursorPosition(x, y + 12); Console.Write(@"     || ||");
            Console.SetCursorPosition(x, y + 13); Console.Write(@"    ==' '==");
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

            y = 15;
        }
    }
}

using System;

namespace Loops
{
    // For Loop
    // Used when the number of iterations is known.

    public class ForLoop
    {
        public static void Run()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Number : " + i);
            }
        }
    }
}
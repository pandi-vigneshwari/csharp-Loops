using System;

namespace Loops
{
    // Break and Continue
    // Break exits the loop.
    // Continue skips the current iteration.

    public class BreakContinue
    {
        public static void Run()
        {
            Console.WriteLine("Break Example");

            for (int i = 1; i <= 5; i++)
            {
                if (i == 4)
                    break;

                Console.WriteLine(i);
            }

            Console.WriteLine();

            Console.WriteLine("Continue Example");

            for (int i = 1; i <= 5; i++)
            {
                if (i == 3)
                    continue;

                Console.WriteLine(i);
            }
        }
    }
}
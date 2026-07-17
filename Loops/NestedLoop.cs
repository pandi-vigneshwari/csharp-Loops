using System;

namespace Loops
{
    // Nested Loop
    // A loop inside another loop.

    public class NestedLoop
    {
        public static void Run()
        {
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Console.Write(j + " ");
                }

                Console.WriteLine();
            }
        }
    }
}
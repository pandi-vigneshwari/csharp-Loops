using System;

namespace Loops
{
    // While Loop
    // Executes while the condition is true.

    public class WhileLoop
    {
        public static void Run()
        {
            int i = 1;

            while (i <= 5)
            {
                Console.WriteLine("Number : " + i);
                i++;
            }
        }
    }
}
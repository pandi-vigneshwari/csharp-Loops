using System;

namespace Loops
{
    // Do While Loop
    // Executes at least once before checking the condition.

    public class DoWhileLoop
    {
        public static void Run()
        {
            int i = 1;

            do
            {
                Console.WriteLine("Number : " + i);
                i++;
            }
            while (i <= 5);
        }
    }
}
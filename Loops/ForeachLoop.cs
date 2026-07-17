using System;

namespace Loops
{
    // Foreach Loop
    // Used to iterate through arrays or collections.

    public class ForeachLoop
    {
        public static void Run()
        {
            string[] fruits = { "Apple", "Banana", "Orange", "Grapes" };

            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
        }
    }
}
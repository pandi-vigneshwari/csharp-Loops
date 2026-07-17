using System;

namespace Loops
{
    // Loops in C#
    // This program demonstrates different types of loops.

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== LOOPS IN C# =====");

            Console.WriteLine("\n1. For Loop");
            ForLoop.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\n2. While Loop");
            WhileLoop.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\n3. Do While Loop");
            DoWhileLoop.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\n4. Foreach Loop");
            ForeachLoop.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\n5. Nested Loop");
            NestedLoop.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\n6. Break and Continue");
            BreakContinue.Run();

            Console.WriteLine("\n--------------------------");

            Console.WriteLine("\nProgram Completed Successfully.");

            Console.ReadKey();
        }
    }
}
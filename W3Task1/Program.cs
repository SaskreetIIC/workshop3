using System;

namespace W3Tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();

            op.Add(15, 10);
            op.Subtract(8, 5);
            op.Multiply(8, 5);
            op.Divide(5, 5);

            op.OddEvenFinder(7);
            op.OddEvenFinder(8);

            Console.WriteLine();
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();

            Console.WriteLine();
            if_else_and_switch.Age();

            Console.WriteLine();
            day_of_the_week.Days();

            Console.WriteLine();
            Loops.SumN();
            Console.WriteLine();
            Loops.WhileCheck();
            Console.WriteLine();
            Loops.ForEach();

            Console.WriteLine();
            try_catch_finally.NumCheck();
            Console.WriteLine();
            try_catch_finally.PasswordCheck();
            Console.ReadLine(); 
        }

        
  
    }
}

using System;

namespace TheBugBusters
{
    class Program
    {
        static void Main(string[] args)
        {

            int number = 3;

            if (number > 3)
            {
                Console.WriteLine("Talet är större än tre");
            }
            /* 
            The initial code had just an 'else if {}', without condition.
            An else if (1st) needs a condition and (2nd) needs an else block.
            In this case the code is similar to the original,
            with a condition for else if, and an else for the case when number = 3 */
            else if (number < 3)
            {
                Console.WriteLine("Talet är mindre än tre");
            }
            else
            {
                Console.WriteLine("Talet är lika med tre");
            }
        }
    }
}
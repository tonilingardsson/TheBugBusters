using System;

namespace TheBugBusters
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== Case 1 =====
            // Uncomment this block to run bug fix for case 1
            // int number = 3;

            // if (number > 3)
            // {
            //     Console.WriteLine("Talet är större än tre");
            // }
            // /* 
            // The initial code had just an 'else if {}', without condition.
            // An else if (1st) needs a condition and (2nd) needs an else block.
            // In this case the code is similar to the original,
            // with a condition for else if, and an else for the case when number = 3 */
            // else if (number < 3)
            // {
            //     Console.WriteLine("Talet är mindre än tre");
            // }
            // else
            // {
            //     Console.WriteLine("Talet är lika med tre");
            // }

            // ===== Case 2 =====
            // Uncomment this block to run bug fix for case 2
            // for(int i=1; i<101; i++)
            // {
            // Console.WriteLine(i);
            // }
            // }
            // }
            
            // ===== Case 3 =====
            // Uncomment this block to run bug fix for case 3
            // The outer loop was missing the incremental value on i
            // for (int i = 1; i <= 5; i++)
            // {
            //     // the inner loop was missing the incremental value on j as well
            //     for (int j = 1; j <= i; j++)
            //     {
            //         Console.Write(j + " ");
            //         }
            //         Console.WriteLine();
            //         }

            // ===== Case 4 =====
            // Uncomment this block to run bug fix for case 4
            // int i = 1;
            // while (i <= 5)
            // {
            //     for (int j = 1; j <= i; j++)
            //     {
            //         // If you don't add any argument to the Write method you get nothing :)
            //         Console.Write("@");
            //     }

            //     Console.WriteLine();
            //     i++;
            //     }

            // ===== Case 5 =====
            // Uncomment this block to run bug fix for case 5
            // int i = 1;

            // switch (i)
            // {
            //     // If you leave case 1 without code block it will
            //     // add it to the following case with a code block inside.
            //     // In this case, case 1 and case 2 will print "Two".
            //     // Adding the same code in case 2 inside case 1 and changing the input
            //     // to "One" will return "One" when i = 1
            //     case 1:
            //         Console.WriteLine("One");
            //         break;
            //     case 2:
            //         Console.WriteLine("Two");
            //         break;
            //     default:
            //         Console.WriteLine("Other");
            //         break;
            // }

            // ===== Case 6 =====
            // Uncomment this block to run bug fix for case 6
            // This one may be tricky... 
            int i = 10;

            // The code block will only run if i = 5. The line above is set to 10
            // And the if codition must contain double =, 
            // if it is only one = tries to conver an int into a boolean. It displays: error CS0029
            i = 5;
            if(i == 5)
            {
                Console.WriteLine("i är 5");
            }
    }
}
}
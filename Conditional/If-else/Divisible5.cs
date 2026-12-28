using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class Divisible5
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Enter the number: ");
            n=int.Parse(Console.ReadLine());

            if(n % 5 == 0)
            {
                Console.WriteLine("Divisible by 5");
            }
            else
            {
                Console.WriteLine("Not Divisible by 5");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.If_else

{
    internal class PositiveNegative
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write("Enter a Number: ");
            num=int.Parse(Console.ReadLine());

            if(num > 0)
            {
                Console.WriteLine("Number is Positive");
            }
            else if(num < 0)
            {
                Console.WriteLine("Number is Negative");
            }
            else
            {
                Console.WriteLine("Number is zero");

            Console.Write("Enter the Number: ");
            num=int.Parse(Console.ReadLine());

            if (num > 0)
            {
                Console.WriteLine("Positive");
            }
            else if (num < 0)
            {
                Console.WriteLine("Negative");
            }
            else
            {
                Console.WriteLine("Zero");
            }
        }
    }
}

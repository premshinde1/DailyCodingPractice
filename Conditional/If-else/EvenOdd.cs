using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class EvenOdd
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write("Enter the Number: ");
            num=int.Parse(Console.ReadLine());

            if(num % 2== 0)
            {
                Console.WriteLine("Number is Even");
            }
            else
            {
                Console.WriteLine("Number is Odd");
            }
        }
    }
}

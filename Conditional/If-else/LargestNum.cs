using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class LargestNum
    {
        static void Main(string[] args)
        {
            int num1, num2;
            Console.Write("Enter two numbers:  ");
            num1=int.Parse(Console.ReadLine());
            num2=int.Parse(Console.ReadLine());

            if (num1 > num2)
            {
                Console.WriteLine("First is Large");
            }
            else if(num1 < num2) 
            {
                Console.WriteLine("Second is Large");
            }
            else
            {
                Console.WriteLine("Both's are Equal");
            }
        }
    }
}

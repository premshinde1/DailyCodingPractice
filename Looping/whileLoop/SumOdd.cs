using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class SumOdd
    {
        static void Main(string[] args)
        {
            int i = 1, sum = 0;
            while(i <=20 )
            {
                if(i % 2 != 0)
                {
                    sum += i;
                }
                i++;
            }
            Console.WriteLine("Sum of odd numbers = " +sum);
        }
    }
}

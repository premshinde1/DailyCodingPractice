using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class SumFirstTenNum
    {
        static void Main(string[] args)
        {
            int i = 1, sum=0;
            while (i <= 10)
            {
                sum += i;
                i++;
            }
            Console.WriteLine("Sum of First 10 Number is: " +sum);
        }
    }
}

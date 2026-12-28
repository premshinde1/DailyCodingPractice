using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class MultiNum
    {
        static void Main(string[] args)
        {
            int i = 1;
            while (i <= 10)
            {
                int num = 5;
                num *= i;
                i++;
            Console.WriteLine(num);
            }
        }
    }
}

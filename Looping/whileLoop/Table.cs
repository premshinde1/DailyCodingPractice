using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class Table
    {
        static void Main(string[] args)
        {
            int i = 1, n=7;
            while (i <= 10)
            {
                Console.WriteLine($"{n} * {i} = {n*i}");
                i++;
            }
        }
    }
}

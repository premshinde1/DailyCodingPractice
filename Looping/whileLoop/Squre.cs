using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class Squre
    {
        static void Main(string[] args)
        {
            int i = 1, sq=1;
            while (i <= 10)
            {
                sq = i * i;
                i++;
            Console.WriteLine(sq);
            }
        }
    }
}

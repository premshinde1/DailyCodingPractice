using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class PrintPrimeNum
    {
        static void Main(string[] args)
        {
            for (int i = 2; i <= 50; i++)
            {
                int count = 0;
                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0)
                    {
                        count++;
                    }
                  
                }
                if (count == 2)
                {
                    Console.Write(i + " ");
                }
            }
        }
    }
}

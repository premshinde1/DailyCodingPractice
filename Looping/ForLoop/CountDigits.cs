using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice
{
    internal class CountDigits
    {
        static void Main(string[] args)
        {
            {
                int n, count = 0;
                Console.Write("Enter the number: ");
                n = int.Parse(Console.ReadLine());
                for (; n > 0; n /= 10)
                {
                    count++;
                }
                Console.WriteLine($"in that  {count}  digits.");
            }
        }
    }
}

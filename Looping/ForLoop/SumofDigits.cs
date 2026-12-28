using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class SumofDigits
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number(minimum 3 digits): ");
            int num=int.Parse(Console.ReadLine());
            int sum = 0;
            for (; num > 0; num = num / 10)
            {
                int rem = num % 10;
                sum = sum + rem;

            }
            Console.WriteLine(sum + " ");
        }
    }
}

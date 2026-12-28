using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.dowhile
{
    internal class CountDig
    {
        static void Main(string[] args)
        {
            int num, count = 0,  rem = 0;
            Console.Write("Enter the number: ");
            num = int.Parse(Console.ReadLine());

            do
            {
                rem = num % 10;
                num /= 10;
                count++;
            }
            while (num > 0);
            Console.WriteLine("Count: "+count);
        }
    }
}

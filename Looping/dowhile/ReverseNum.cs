using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.dowhile
{
    internal class ReverseNum
    {
        static void Main(string[] args)
        {
            int n, rev = 0,rem=0;
            Console.Write("Enter a number: ");
            n=int.Parse(Console.ReadLine());

            do
            {
                rem = n % 10;
                rev = rev * 10 + rem;
                n /= 10;

            }
            while (n > 0);
            Console.WriteLine("rev: "+ rev);
        }
    }
}

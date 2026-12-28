using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class EvenOdd
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the starting number: ");
            int start=int.Parse(Console.ReadLine());

            Console.Write("Enter the ending number: ");
            int end=int.Parse(Console.ReadLine());

            int evencount=0;
            int oddcount=0;

            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    evencount++;
                }
                else
                {
                    oddcount++;
                }
            }

            Console.WriteLine("Number of Even numbers: " +evencount);
            Console.WriteLine("Number of Odd nubers: " + oddcount);
        }
    }
}

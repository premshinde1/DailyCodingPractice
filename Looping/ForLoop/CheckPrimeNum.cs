using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class Primeno
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number");
            int n=int.Parse(Console.ReadLine());
            int count = 0;
            for (int i = 1; i < 50; i++)
            {
                if(n%i==0)
                {
                    count++;
                }
            }
            if (count == 1)
            {
                Console.WriteLine("prime");
            }
            else
            {
                Console.WriteLine("not a prime");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.dowhile
{
    internal class Table
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Enter a number: ");
            n=int.Parse(Console.ReadLine());
            int i = 1;
            do
            {
                Console.WriteLine($"{n} * {i} = {n*i}");
                i++;
            }
            while (i <=10 );
        }
    }
}

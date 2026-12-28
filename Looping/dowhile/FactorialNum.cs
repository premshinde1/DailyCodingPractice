using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.dowhile
{
    internal class FactorialNum
    {
        static void Main(string[] args)
        {
            int n, fact=1;
            Console.Write("Entert a number: ");
            n=int.Parse(Console.ReadLine());
            int i = 1;
            do
            {
                fact *= i;
                i++;
            }
            while (i<=n);
            Console.WriteLine(fact);
        }
    }
}

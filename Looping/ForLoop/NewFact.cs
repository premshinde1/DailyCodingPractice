using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class NewFact
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 100; i++)
            {
            BigInteger fact = 1;
                for (int j=1; j<=i; j++)
                {
                    fact *= j;
                }
                Console.WriteLine(i+"! ="+fact);
            }
        }
    }
}

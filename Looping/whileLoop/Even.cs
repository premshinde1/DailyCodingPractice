using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.whileLoop
{
    internal class Even
    {
        static void Main(string[] args)
        {
            int n = 1;
            while (n <= 20)
            {
                if(n%2==0)
                {
                    Console.WriteLine(n);
                }
                n++;
            }
        }
    }
}

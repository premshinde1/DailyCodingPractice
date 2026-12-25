using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;



                //1 to 100
namespace DailyCodingPractice.ForLoop
{
    internal class Factorial
    {
        static void Main(string[] args)
        {
            int num, fact=1;
            Console.WriteLine("Enter the number: ");
            num = int.Parse(Console.ReadLine());
            if (num == 0 || num == 1)
            {
                Console.WriteLine(1);
            }
            else
            {
                for(int i=num; i>=1; i--)
                {
                    fact*=i;
                }
            Console.WriteLine(fact);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class ArmstrongNum
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int num, armNum = 0, rem = 0, temp, sum;

                Console.WriteLine("Enter the number");
                num = int.Parse(Console.ReadLine());
                temp = num;
                for (; num > 0; num /= 10)
                {
                    rem = num % 10;
                    armNum += rem * rem * rem;
                }
                if (armNum == temp)
                {
                    Console.WriteLine("Armstrong Number");
                }
                else
                    Console.WriteLine("Not Armstrong Number");
            }
        }
    }
}
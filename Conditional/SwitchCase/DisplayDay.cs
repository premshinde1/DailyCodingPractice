using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class DisplayDay
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Enter the Number: ");
            n=int.Parse(Console.ReadLine());

            switch(n)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;

                case 2:
                    Console.WriteLine("Tuesday");
                    break;

                case 3:
                    Console.WriteLine("Wednesday");
                    break;

                case 4:
                    Console.WriteLine("Thrusday");
                    break;

                case 5:
                    Console.WriteLine("Friday");
                    break;

                case 6:
                    Console.WriteLine("Saturday");
                    break;

                case 7:
                    Console.WriteLine("Sunday");
                    break;

                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }
        }
    }
}

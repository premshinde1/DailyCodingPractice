using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class GradePerf
    {
        static void Main(string[] args)
        {
            char grade;
            Console.Write("Enter your Gradte (A, B, C, D or F) :  ");
            grade=char.Parse(Console.ReadLine());

            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent!!");
                    break;

                case 'B':
                    Console.WriteLine("Good");
                    break;

                case 'C':
                    Console.WriteLine("Average");
                    break;

                case 'D':
                    Console.WriteLine("Poor");
                    break;

                case 'F':
                    Console.WriteLine("Fail");
                    break;

                default:
                    Console.WriteLine("Invalid Grade");
                    break;
            }

        }
    }
}

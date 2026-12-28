using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class GradeCal
    {
        static void Main(string[] args)
        {
                int marks;
                Console.Write("Enter Your Marks(0 to 100): ");
                marks = int.Parse(Console.ReadLine());

                if (marks >= 75)
                {
                    Console.WriteLine("Grade A");
                }
                else if (marks >= 60)
                {
                    Console.WriteLine("Grade B");
                }
                else if (marks >= 35)
                {
                    Console.WriteLine("Grade C");
                }
                else
                {
                    Console.WriteLine("Fail");
                }
        }
    }
}

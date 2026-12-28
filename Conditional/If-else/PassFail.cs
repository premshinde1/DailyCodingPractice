using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class PassFail
    {
        static void Main(string[] args)
        {
            int marks;
            Console.Write("Enter Your Marks: ");
            marks = int.Parse(Console.ReadLine());

            if(marks >= 35)
            {
                Console.WriteLine("Pass");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }
    }
}

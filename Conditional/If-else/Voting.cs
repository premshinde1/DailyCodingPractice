using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.If_else
{
    internal class Voting
    {
        static void Main(string[] args)
        {
            int age;
            Console.Write("Enter your Age: ");
            age = int.Parse(Console.ReadLine());

            if(age >= 18)
            {
                Console.WriteLine("Eligibile to Vote");
            }
            else
            {
                Console.WriteLine("Not eligibile to Vote");
            }
        }
    }
}

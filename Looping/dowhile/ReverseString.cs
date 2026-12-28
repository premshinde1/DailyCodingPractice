using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.dowhile
{
    internal class ReverseString
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter String: ");
            string s = Console.ReadLine();

            string rev ="";
            Console.WriteLine(rev);
            for (int i = s.Length - 1; i >= 0; i--)
            {
                rev += s[i];
            }
            if (s == rev)
            {
                Console.WriteLine(rev +" is "+ s);
            }
            else
            {
                Console.WriteLine($"{rev} is not {s}");
            }
        }
    }
}

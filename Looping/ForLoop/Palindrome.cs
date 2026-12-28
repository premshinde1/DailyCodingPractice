using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Looping.ForLoop
{
    internal class Palindrome
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the Number: ");
            int num=int.Parse(Console.ReadLine());

            int temp = num;
            int rev = 0;

            for(; num>0; num/=10)
            {
                int rem=num%10;
                rev = rev * 10 + rem;
            }
            if(temp==rev)
            {
                Console.WriteLine("Palindrome Number");
            }
            else
            {
                Console.WriteLine("Not Palindrome Number");
            }
        }
    }
}

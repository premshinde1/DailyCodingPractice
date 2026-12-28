using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.dowhile
{
    internal class PalindromeNum
    {
        static void Main(string[] args)
        {
            int n, rev=0, rem=0;
            Console.Write("Enter the number: ");
            n=int.Parse(Console.ReadLine());
            int temp = n;
            do
            {
                rem = n % 10;
                rev = rev * 10 + rem;
                n /= 10;
            }
        while (n > 0);
            if(temp == rev)
            {
                Console.WriteLine("Number is Palindrome");
            }
            else
            {
                Console.WriteLine("Number is Not Palindrome");
            }
        }
    }
}

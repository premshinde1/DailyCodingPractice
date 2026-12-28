using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class VowelCons
    {
        static void Main(string[] args)
        {
            char ch;
            Console.Write("Enter Alphabet: ");
            ch=char.Parse(Console.ReadLine());

            switch(ch)
            {
                case 'a': case 'e': case 'i': case 'o': case 'u': case 'A': case 'E': case 'I': case 'O': case 'U':
                    Console.WriteLine("Vowel");
                    break;

                default:
                    Console.WriteLine("Consonant");
                    break;
            }

        }
    }
}

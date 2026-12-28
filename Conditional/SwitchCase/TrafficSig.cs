using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class TrafficSig
    {
        static void Main(string[] args)
        {
            string sig;
            Console.Write("Enter a Colour: ");
            sig= Console.ReadLine();

            switch (sig)
            {
                case "Red":
                    Console.WriteLine("Stop!!");
                    break;

                case "Yellow":
                    Console.WriteLine("Ready!!");
                    break;

                case "Green":
                    Console.WriteLine("Go!!");
                    break;

                default:
                    Console.WriteLine("Invaild input");
                    break;
            }
        }
    }
}

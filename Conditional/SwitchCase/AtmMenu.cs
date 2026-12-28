using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class AtmMenu
    {
        static void Main(string[] args)       
        {     
            Console.WriteLine("1 = Check Balance");
            Console.WriteLine("2 = Deposite");
            Console.WriteLine("3 = Withdraw");
            Console.WriteLine("4 = Exit");
            int n, bal=10000;
            Console.Write("Enter your Choice: ");
            n=int.Parse(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        Console.WriteLine("Current Balance: " + bal);
                        break;

                    case 2:
                        Console.Write("Entert Deposite Amount: ");
                        int dbal = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your total Balance: " + (dbal + bal));
                        break;

                    case 3:
                        Console.Write("Enter Withdraw Amount: ");
                        int wbal = int.Parse(Console.ReadLine());
                        if (wbal <= bal)
                            Console.WriteLine("Remaining Balance: " + (bal - wbal));
                        else
                            Console.WriteLine("Insufficent balance");
                        break;

                    case 4:
                        Console.WriteLine("Existed!!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
        }
    }
}

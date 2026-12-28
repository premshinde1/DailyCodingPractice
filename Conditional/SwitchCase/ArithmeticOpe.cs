using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Conditional.SwitchCase
{
    internal class ArithmeticOpe
    {
        static void Main(string[] args)
        {
            char op;
            int num1, num2;
            Console.Write("Enter Two Numbers: ");
            num1=int.Parse(Console.ReadLine());
            num2=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your Operator (+, -, *,  / or %)");
            op=char.Parse(Console.ReadLine());

            switch(op)
            {
                case '+':
                    Console.WriteLine("Addition is: " + (num1+num2));
                    break;

                case '-':
                    Console.WriteLine("Subtraction is: " + (num1-num2));
                    break;

                case '*':
                    Console.WriteLine("Multiplication is: " + (num1*num2));
                    break;

                case '/':
                    Console.WriteLine("Division is: " + (num1/num2));
                    break;

                case '%':
                    Console.WriteLine("Modules is: " + (num1%num2));
                    break;

                default:
                    Console.WriteLine("Invalid Operator");
                    break;
            }
        }
    }
}

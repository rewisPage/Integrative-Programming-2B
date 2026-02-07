using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathApp
{
    internal class MathProgram
    {
        static void Main (string[] args)
        {
            // Variable declarations
            double number;
            int exponent;

            // User inputs
            Console.Write("Enter number: ");
            number = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter exponent: ");
            exponent = Convert.ToInt32(Console.ReadLine());

            // Mathematical operations using Sytems.Math
            double exponentResult = Math.Pow(number, exponent);
            double sqrtResult = Math.Sqrt(number);
            double logResult = Math.Log(number);
            double absResult = Math.Abs(exponentResult);
            double roundResult = Math.Round(sqrtResult);

            // Display results
            Console.WriteLine("\nResults:");
            Console.WriteLine(number + " raised to the power of " + exponent + " is: " + exponentResult);
            Console.WriteLine("Absolute value of " + exponentResult + " is: " + absResult);
            Console.WriteLine("Square root of " + number + " is: " + roundResult);
            Console.WriteLine("Rounded square root of " + number + " is: " + roundResult);
            Console.WriteLine("Natural logarithm of " + number + " is: " + logResult);




        }
    }
}

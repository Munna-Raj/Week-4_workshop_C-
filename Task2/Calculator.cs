using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Calculator
    {
        // Method 1: Print welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: Add two integers and return their sum
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: Multiply with optional parameter (default value = 1)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}

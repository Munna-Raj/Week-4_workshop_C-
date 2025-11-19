using System;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int sum = calc.Add(5, 3);
            Console.WriteLine("Addition: " + sum);

            int product1 = calc.Multiply(4, 2);
            Console.WriteLine("Multiplication (4 * 2): " + product1);

            int product2 = calc.Multiply(4);
            Console.WriteLine("Multiplication (4 * default 1): " + product2);
        }
    }
}

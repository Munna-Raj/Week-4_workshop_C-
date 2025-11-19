using System;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo demo = new ParameterDemo();

            // ref example
            int num = 5;
            Console.WriteLine("Before Increase: " + num);
            demo.Increase(ref num);
            Console.WriteLine("After Increase: " + num);

            // out example
            demo.GetFullName(out string fullname);
            Console.WriteLine("Full Name: " + fullname);

            // params example
            int total = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine("Sum of all numbers: " + total);
        }
    }
}

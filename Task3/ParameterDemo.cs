using System;

namespace Task3
{
    internal class ParameterDemo
    {
        // Method using ref keyword
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method using out keyword
        public void GetFullName(out string fullname)
        {
            fullname = "Munna Raj Yadav"; // Replace with your full name
        }

        // Method using params keyword
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}

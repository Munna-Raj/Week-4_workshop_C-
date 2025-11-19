using System;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object using default constructor
            Player player1 = new Player();
            Console.WriteLine("\nPlayer 1 Details:");
            Console.WriteLine("Name: " + player1.playerName);
            Console.WriteLine("Level: " + player1.level);
            Console.WriteLine("Health: " + player1.health);

            // Object using parameterized constructor
            Player player2 = new Player("Munna Raj Yadav", 10, 100);
            Console.WriteLine("\nPlayer 2 Details:");
            Console.WriteLine("Name: " + player2.playerName);
            Console.WriteLine("Level: " + player2.level);
            Console.WriteLine("Health: " + player2.health);
        }
    }
}

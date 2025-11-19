using System;

namespace Task5
{
    
    enum DayType
    {
        Weekday,
        Weekend
    }


    public record Book(string title, string author, double price);

    internal class Program
    {
        static void Main(string[] args)
        {
            // ======= Enum Example =======
            Console.Write("Enter the day: ");
            string day = Console.ReadLine().Trim().ToLower();

            DayType type;

            if (day == "friday" || day == "saturday")
            {
                type = DayType.Weekend;
            }
            else
            {
                type = DayType.Weekday;
            }

            Console.WriteLine($"It is: {type}");

            Book book1 = new Book("The Alchemist", "Paulo Coelho", 15.99);
            Console.WriteLine($"\nBook 1 Details:\nTitle: {book1.title}, Author: {book1.author}, Price: ${book1.price}");

           
            var (title, author, price) = book1;
            Console.WriteLine($"\nDeconstructed Values:\nTitle: {title}, Author: {author}, Price: ${price}");
        }
    }
}

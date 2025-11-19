//using System;

//namespace Week__4__Workshop
//{
//    internal class Student
//    {
//        // Instance fields
//        public int id;
//        public string name;
//        public int age;

//        // Static field
//        public static string CollegeName = "Itahari International College";
//    }
//}



using System;

namespace Week__4__Workshop
{
    internal class Student
    {
        // 3 instance fields
        public int id;
        public string name;
        public int age;

        // 1 static field
        public static string collegeName = "Itahari International College";

        // Method to display details
        public void Display()
        {
            Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
        }
    }
}

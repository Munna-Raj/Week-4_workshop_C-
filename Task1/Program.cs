// See https://aka.ms/new-console-template for more information
using Week__4__Workshop;

Console.WriteLine("Hello, World!");
static void Main(string[] args)
{
    Student.student student1 = new Student.student();
    Student.student student2 = new Student.student();
    student1.id = 1;
    student1.name = "Rup";
    student1.age = 21;

    student1.id = 2;
    student1.name = "Raj";
    student1.age = 20;

    Console.WriteLine($"ID: {student1.id}, Name: {student1.name}, Age: {student1.age}");
    Console.WriteLine($"ID: {student2.id}, Name: {student2.name}, Age: {student2.age}");

    Console.WriteLine($"\nCollege: {Student.collegeName}");

}


using StudentEf.Data;
using StudentEf.Models;
using StudentEf.Data;
using System;

class Program
{
    static void Main()
    {
        using var context = new StudentData();
        context.Database.EnsureCreated();

        Console.Write("How many students do you want to insert? ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number. Exiting...");
            return;
        }

        var students = new List<Student>();

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nEnter details for student {i + 1}:");
            var student = GetStudentFromUser();

            if (ValidateStudent(student))
                students.Add(student);
            else
                Console.WriteLine("⚠️ Invalid student data. Skipping entry.");
        }

        InsertStudents(context, students);
    }
    static Student GetStudentFromUser()
    {
        string? name;
        do
        {
            Console.Write("Name: ");
            name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                Console.WriteLine("Name cannot be empty.");
        } while (string.IsNullOrWhiteSpace(name));

        int age;
        while (true)
        {
            Console.Write("Age: ");
            if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                break;
            Console.WriteLine(" Invalid age. Please enter a positive number.");
        }

        return new Student { Name = name, Age = age };
    }

    static bool ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
            return false;
        if (student.Age <= 0)
            return false;

        return true;
    }
    static void InsertStudents(StudentData context, List<Student> students)
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No valid students to insert.");
            return;
        }

        context.Students.AddRange(students);
        context.SaveChanges();

        Console.WriteLine("\n Students inserted successfully!");
        Console.WriteLine("Inserted students: " + string.Join(", ", students.Select(s => s.Name)));
        Console.WriteLine("Total students in DB: " + context.Students.Count());
    }
}
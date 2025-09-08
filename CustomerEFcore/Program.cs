using CustomerEFcore;
using System;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();

        var service = new CustomerService(context);

        Console.WriteLine("Enter customer details:");

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Age: ");
        int age;
        while (!int.TryParse(Console.ReadLine(), out age))
        {
            Console.Write("Please enter a valid number for Age: ");
        }

        var customer = new Customer
        {
            Name = name,
            Email = email,
            Age = age
        };

        service.AddCustomer(customer);
    }
}

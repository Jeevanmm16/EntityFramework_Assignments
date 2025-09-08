using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace CustomerEFcore
{
    public class CustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public void AddCustomer(Customer customer)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(customer);

            if (!Validator.TryValidateObject(customer, context, results, true))
            {
                Console.WriteLine("Validation failed:");
                foreach (var error in results)
                {
                    Console.WriteLine($"- {error.ErrorMessage}");
                }
            }
            else
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                Console.WriteLine("Customer added successfully.");
            }
        }
    }
}

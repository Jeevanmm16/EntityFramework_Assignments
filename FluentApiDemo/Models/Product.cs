namespace FluentApiDemo.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string? Name { get; set; }   // Required by Fluent API

        public decimal Price { get; set; }
    }
}

namespace TransactionsDemo.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // For soft-delete demo (ignored if you don’t use global filter here)
    public bool IsDeleted { get; set; }
}

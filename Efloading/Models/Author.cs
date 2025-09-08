namespace Efloading.Models;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation property
    public virtual List<Book> Books { get; set; } = new();
}

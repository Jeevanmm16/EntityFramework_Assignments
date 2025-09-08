using System.Collections.Generic;

namespace EfLoadingDemo.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Navigation
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

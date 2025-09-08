namespace EfLoadingDemo.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public int AuthorId { get; set; }
        public virtual Author Author { get; set; } = null!;
    }
}

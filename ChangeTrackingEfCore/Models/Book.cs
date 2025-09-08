namespace ChangeTrackingEfCore.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;

        public string Description { get; set; } 
    }
}

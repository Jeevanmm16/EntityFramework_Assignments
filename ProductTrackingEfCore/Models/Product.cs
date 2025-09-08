using System.ComponentModel.DataAnnotations;

namespace ProductTrackingEfCore.Models
{
    public class Product
    {
        
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        public decimal Price { get; set; }
    }
}

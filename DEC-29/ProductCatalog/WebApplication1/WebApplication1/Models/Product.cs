using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Title { get; set; } = "";

        [MaxLength(1000)]
        public string Description { get; set; } = "";

        [Required]
        [MaxLength(80)]
        public string Category { get; set; } = "";

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock must be 0 or greater.")]
        public int Stock { get; set; }

        [Required]
        [Url]
        [MaxLength(500)]
        public string Thumbnail { get; set; } = "";
    }
}
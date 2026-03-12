using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteThuVien.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tác giả không được để trống")]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal? OriginalPrice { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [Range(0, 5)]
        public double Rating { get; set; } = 0;

        public int RatingCount { get; set; } = 0;

        public bool IsFeatured { get; set; } = false;
        public bool IsNewRelease { get; set; } = false;
        public bool IsBestSeller { get; set; } = false;

        public int StockQuantity { get; set; } = 100;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}

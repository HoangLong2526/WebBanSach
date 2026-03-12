using System.ComponentModel.DataAnnotations;

namespace WebsiteThuVien.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Icon { get; set; } // Font Awesome icon class

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

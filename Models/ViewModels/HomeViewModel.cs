namespace WebsiteThuVien.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Book> FeaturedBooks { get; set; } = new();
        public List<Book> NewReleases { get; set; } = new();
        public List<Book> BestSellers { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}

using Microsoft.EntityFrameworkCore;
using WebsiteThuVien.Models;

namespace WebsiteThuVien.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Văn học Việt Nam", Description = "Tiểu thuyết, truyện ngắn, thơ Việt Nam", Icon = "fa-feather-pointed" },
                new Category { Id = 2, Name = "Văn học nước ngoài", Description = "Tiểu thuyết, truyện dịch từ nước ngoài", Icon = "fa-globe" },
                new Category { Id = 3, Name = "Kinh tế - Kỹ năng sống", Description = "Sách kinh doanh, phát triển bản thân", Icon = "fa-chart-line" },
                new Category { Id = 4, Name = "Khoa học - Công nghệ", Description = "Sách khoa học, lập trình, công nghệ", Icon = "fa-microchip" },
                new Category { Id = 5, Name = "Thiếu nhi", Description = "Sách dành cho trẻ em và thanh thiếu niên", Icon = "fa-child-reaching" }
            );

            // Seed Books
            modelBuilder.Entity<Book>().HasData(
                // Văn học Việt Nam
                new Book
                {
                    Id = 1, Title = "Dế Mèn Phiêu Lưu Ký", Author = "Tô Hoài",
                    Description = "Tác phẩm nổi tiếng nhất của nhà văn Tô Hoài, kể về cuộc phiêu lưu của chú Dế Mèn qua nhiều vùng đất, gặp gỡ nhiều loài vật khác nhau. Qua đó, Dế Mèn đã trưởng thành và nhận ra nhiều bài học quý giá về tình bạn, lòng dũng cảm và sự khiêm tốn.",
                    Price = 65000, OriginalPrice = 85000, ImageUrl = "https://picsum.photos/seed/book1/400/550",
                    CategoryId = 1, Rating = 4.8, RatingCount = 245, IsFeatured = true, IsBestSeller = true,
                    StockQuantity = 150, CreatedAt = new DateTime(2025, 1, 15)
                },
                new Book
                {
                    Id = 2, Title = "Số Đỏ", Author = "Vũ Trọng Phụng",
                    Description = "Cuốn tiểu thuyết trào phúng xuất sắc nhất của văn học Việt Nam, phơi bày xã hội thực dân nửa phong kiến đương thời qua nhân vật Xuân Tóc Đỏ - kẻ bất tài nhưng gặp may mắn liên tiếp.",
                    Price = 78000, OriginalPrice = 95000, ImageUrl = "https://picsum.photos/seed/book2/400/550",
                    CategoryId = 1, Rating = 4.7, RatingCount = 189, IsFeatured = true,
                    StockQuantity = 120, CreatedAt = new DateTime(2025, 2, 10)
                },
                new Book
                {
                    Id = 3, Title = "Tắt Đèn", Author = "Ngô Tất Tố",
                    Description = "Tác phẩm hiện thực phê phán xuất sắc, phản ánh số phận bi thảm của người nông dân Việt Nam trước Cách mạng qua nhân vật chị Dậu - người phụ nữ nghèo khổ nhưng giàu lòng tự trọng.",
                    Price = 55000, ImageUrl = "https://picsum.photos/seed/book3/400/550",
                    CategoryId = 1, Rating = 4.6, RatingCount = 167, IsNewRelease = false, IsBestSeller = true,
                    StockQuantity = 90, CreatedAt = new DateTime(2025, 3, 5)
                },

                // Văn học nước ngoài
                new Book
                {
                    Id = 4, Title = "Nhà Giả Kim", Author = "Paulo Coelho",
                    Description = "Câu chuyện về chàng chăn cừu Santiago trong hành trình theo đuổi giấc mơ tìm kho báu. Cuốn sách truyền cảm hứng về việc lắng nghe tiếng nói con tim và theo đuổi ước mơ của mình.",
                    Price = 69000, OriginalPrice = 79000, ImageUrl = "https://picsum.photos/seed/book4/400/550",
                    CategoryId = 2, Rating = 4.9, RatingCount = 523, IsFeatured = true, IsBestSeller = true, IsNewRelease = true,
                    StockQuantity = 200, CreatedAt = new DateTime(2025, 6, 1)
                },
                new Book
                {
                    Id = 5, Title = "Hoàng Tử Bé", Author = "Antoine de Saint-Exupéry",
                    Description = "Câu chuyện cổ tích dành cho người lớn, kể về cuộc gặp gỡ giữa phi công và hoàng tử bé đến từ tiểu hành tinh B612. Tác phẩm mang những triết lý sâu sắc về tình yêu, tình bạn và ý nghĩa cuộc sống.",
                    Price = 52000, OriginalPrice = 65000, ImageUrl = "https://picsum.photos/seed/book5/400/550",
                    CategoryId = 2, Rating = 4.8, RatingCount = 412, IsFeatured = true,
                    StockQuantity = 180, CreatedAt = new DateTime(2025, 5, 20)
                },
                new Book
                {
                    Id = 6, Title = "1984", Author = "George Orwell",
                    Description = "Tiểu thuyết phản địa đàng kinh điển về một xã hội toàn trị nơi mọi hành vi, suy nghĩ của con người đều bị kiểm soát. Tác phẩm cảnh báo về sự nguy hiểm của chế độ độc tài và tầm quan trọng của tự do.",
                    Price = 89000, OriginalPrice = 110000, ImageUrl = "https://picsum.photos/seed/book6/400/550",
                    CategoryId = 2, Rating = 4.7, RatingCount = 356, IsNewRelease = true,
                    StockQuantity = 95, CreatedAt = new DateTime(2025, 7, 10)
                },

                // Kinh tế - Kỹ năng sống
                new Book
                {
                    Id = 7, Title = "Đắc Nhân Tâm", Author = "Dale Carnegie",
                    Description = "Cuốn sách kinh điển về nghệ thuật giao tiếp và xử thế, giúp bạn tạo ấn tượng tốt, thuyết phục người khác và xây dựng mối quan hệ bền vững. Đây là cuốn sách self-help bán chạy nhất mọi thời đại.",
                    Price = 76000, OriginalPrice = 86000, ImageUrl = "https://picsum.photos/seed/book7/400/550",
                    CategoryId = 3, Rating = 4.6, RatingCount = 678, IsBestSeller = true, IsFeatured = true,
                    StockQuantity = 250, CreatedAt = new DateTime(2025, 4, 1)
                },
                new Book
                {
                    Id = 8, Title = "Nghĩ Giàu Làm Giàu", Author = "Napoleon Hill",
                    Description = "Tác phẩm đúc kết 20 năm nghiên cứu về bí quyết thành công của những người giàu nhất nước Mỹ. Cuốn sách hướng dẫn cách tư duy tích cực và lên kế hoạch để đạt được mục tiêu tài chính.",
                    Price = 95000, OriginalPrice = 120000, ImageUrl = "https://picsum.photos/seed/book8/400/550",
                    CategoryId = 3, Rating = 4.5, RatingCount = 234, IsNewRelease = true,
                    StockQuantity = 110, CreatedAt = new DateTime(2025, 8, 15)
                },

                // Khoa học - Công nghệ
                new Book
                {
                    Id = 9, Title = "Lược Sử Thời Gian", Author = "Stephen Hawking",
                    Description = "Cuốn sách phổ biến khoa học nổi tiếng nhất, giải thích các khái niệm phức tạp về vũ trụ, Big Bang, lỗ đen và thời gian theo cách dễ hiểu. Tác phẩm đã truyền cảm hứng cho hàng triệu người yêu khoa học.",
                    Price = 115000, OriginalPrice = 135000, ImageUrl = "https://picsum.photos/seed/book9/400/550",
                    CategoryId = 4, Rating = 4.8, RatingCount = 312, IsFeatured = true, IsNewRelease = true,
                    StockQuantity = 85, CreatedAt = new DateTime(2025, 9, 1)
                },
                new Book
                {
                    Id = 10, Title = "Clean Code", Author = "Robert C. Martin",
                    Description = "Cuốn sách kinh điển dành cho lập trình viên, hướng dẫn cách viết code sạch, dễ đọc và dễ bảo trì. Tác phẩm bao gồm các nguyên tắc, pattern và best practices trong phát triển phần mềm.",
                    Price = 299000, OriginalPrice = 350000, ImageUrl = "https://picsum.photos/seed/book10/400/550",
                    CategoryId = 4, Rating = 4.9, RatingCount = 445, IsBestSeller = true,
                    StockQuantity = 70, CreatedAt = new DateTime(2025, 7, 20)
                },

                // Thiếu nhi
                new Book
                {
                    Id = 11, Title = "Doraemon - Tập 1", Author = "Fujiko F. Fujio",
                    Description = "Tập đầu tiên của bộ truyện tranh nổi tiếng nhất Nhật Bản, kể về chú mèo máy Doraemon đến từ tương lai và những bảo bối thần kỳ giúp đỡ cậu bé Nobita.",
                    Price = 25000, ImageUrl = "https://picsum.photos/seed/book11/400/550",
                    CategoryId = 5, Rating = 4.7, RatingCount = 890, IsBestSeller = true, IsNewRelease = true,
                    StockQuantity = 500, CreatedAt = new DateTime(2025, 10, 1)
                },
                new Book
                {
                    Id = 12, Title = "Harry Potter và Hòn Đá Phù Thủy", Author = "J.K. Rowling",
                    Description = "Tập đầu tiên của series Harry Potter, kể về cậu bé mồ côi phát hiện mình là phù thủy và được nhận vào trường Hogwarts. Câu chuyện phiêu lưu kỳ thú đầy phép thuật và tình bạn.",
                    Price = 120000, OriginalPrice = 150000, ImageUrl = "https://picsum.photos/seed/book12/400/550",
                    CategoryId = 5, Rating = 4.9, RatingCount = 567, IsFeatured = true,
                    StockQuantity = 160, CreatedAt = new DateTime(2025, 11, 5)
                }
            );

        }
    }
}

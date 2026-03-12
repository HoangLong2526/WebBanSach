using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteThuVien.Data;
using WebsiteThuVien.Models;
using System.Security.Cryptography;
using System.Text;

namespace WebsiteThuVien.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        // =========== DASHBOARD ===========
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => (double)o.TotalAmount);
            ViewBag.RecentOrders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();
            ViewBag.TopBooks = await _context.Books
                .OrderByDescending(b => (double)b.Rating)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // =========== BOOK MANAGEMENT ===========
        public async Task<IActionResult> Books(string? searchString, int? categoryId)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var query = _context.Books.Include(b => b.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            var books = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentCategory = categoryId;

            return View(books);
        }

        [HttpGet]
        public async Task<IActionResult> BookCreate()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookCreate(Book book)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            book.CreatedAt = DateTime.Now;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm sách thành công!";
            return RedirectToAction("Books");
        }

        [HttpGet]
        public async Task<IActionResult> BookEdit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookEdit(int id, Book book)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existing = await _context.Books.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Description = book.Description;
            existing.Price = book.Price;
            existing.OriginalPrice = book.OriginalPrice;
            existing.ImageUrl = book.ImageUrl;
            existing.CategoryId = book.CategoryId;
            existing.StockQuantity = book.StockQuantity;
            existing.IsFeatured = book.IsFeatured;
            existing.IsNewRelease = book.IsNewRelease;
            existing.IsBestSeller = book.IsBestSeller;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật sách thành công!";
            return RedirectToAction("Books");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookDelete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book != null)
                {
                    var relatedReviews = await _context.Reviews.Where(r => r.BookId == id).ToListAsync();
                    if (relatedReviews.Any()) _context.Reviews.RemoveRange(relatedReviews);

                    var relatedOrderItems = await _context.OrderItems.Where(oi => oi.BookId == id).ToListAsync();
                    if (relatedOrderItems.Any()) _context.OrderItems.RemoveRange(relatedOrderItems);

                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa sách!";
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy sách để xóa!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể xóa sách do có dữ liệu liên quan (Giỏ hàng, Đánh giá...). Hãy xóa các dữ liệu liên quan trước.";
            }

            return RedirectToAction("Books");
        }

        // =========== ORDER MANAGEMENT ===========
        public async Task<IActionResult> Orders()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> OrderDetail(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật trạng thái đơn hàng #{id}!";
            }

            return RedirectToAction("OrderDetail", new { id });
        }

        // =========== USER MANAGEMENT ===========
        public async Task<IActionResult> Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(users);
        }

        public IActionResult UserCreate()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserCreate(User user)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            // Simple validation to prevent duplicate email
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                user.PasswordHash = HashPassword(user.PasswordHash);
                user.CreatedAt = DateTime.Now;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã thêm người dùng mới!";
                return RedirectToAction("Users");
            }

            return View(user);
        }

        public async Task<IActionResult> UserEdit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
                return RedirectToAction("Users");
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserEdit(int id, User user)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existing = await _context.Users.FindAsync(id);
            if (existing == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
                return RedirectToAction("Users");
            }

            // check duplicate email
            if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.Id != id))
            {
                ModelState.AddModelError("Email", "Email này đã được sử dụng bởi người khác");
                return View(user);
            }
            
            // if an admin tries to change their own role to Customer, prevent it
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == id && user.Role != "Admin")
            {
                ModelState.AddModelError("Role", "Bạn không thể tự gỡ bỏ quyền Admin của chính mình!");
                return View(user);
            }

            // We don't require password hash to be filled in Edit (only if they want to change it)
            ModelState.Remove("PasswordHash");

            if (ModelState.IsValid)
            {
                existing.FullName = user.FullName;
                existing.Email = user.Email;
                existing.Phone = user.Phone;
                existing.Address = user.Address;
                existing.Role = user.Role; // Customer or Admin

                // If password was provided, update it
                if (!string.IsNullOrEmpty(user.PasswordHash))
                {
                    existing.PasswordHash = HashPassword(user.PasswordHash);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật thông tin người dùng!";
                return RedirectToAction("Users");
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserDelete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == id)
            {
                TempData["Error"] = "Bạn không thể tự xóa tài khoản của chính mình!";
                return RedirectToAction("Users");
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                // Cascade delete for Reviews
                var relatedReviews = await _context.Reviews.Where(r => r.UserId == id).ToListAsync();
                if (relatedReviews.Any()) _context.Reviews.RemoveRange(relatedReviews);

                // For Orders, we might not want to delete the order history.
                // Depending on requirements, we can anonymize the order or just let EF fail if restrict is on.
                // Assuming EF restrict is on, we'll just try removing and catch.
                try
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa tài khoản thành công!";
                }
                catch (Exception)
                {
                    TempData["Error"] = "Không thể xóa người dùng này vì họ đã có phát sinh Đơn Hàng trong hệ thống.";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
            }

            return RedirectToAction("Users");
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}

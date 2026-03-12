using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteThuVien.Data;
using WebsiteThuVien.Models;

namespace WebsiteThuVien.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search, string? sort)
        {
            var query = _context.Books.Include(b => b.Category).AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
                ViewBag.CurrentCategory = await _context.Categories.FindAsync(categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
                ViewBag.SearchTerm = search;
            }

            query = sort switch
            {
                "price_asc" => query.OrderBy(b => (double)b.Price),
                "price_desc" => query.OrderByDescending(b => (double)b.Price),
                "name" => query.OrderBy(b => b.Title),
                "rating" => query.OrderByDescending(b => (double)b.Rating),
                "newest" => query.OrderByDescending(b => b.CreatedAt),
                _ => query.OrderByDescending(b => b.CreatedAt)
            };

            ViewBag.CurrentSort = sort;
            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews.OrderByDescending(r => r.CreatedAt))
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            ViewBag.RelatedBooks = await _context.Books
                .Where(b => b.CategoryId == book.CategoryId && b.Id != book.Id)
                .Take(4)
                .ToListAsync();

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int bookId, int rating, string comment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = $"/Book/Details/{bookId}" });
            }

            var book = await _context.Books.Include(b => b.Reviews).FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null) return NotFound();

            var review = new Review
            {
                UserId = userId.Value,
                BookId = bookId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);

            // Update average rating and total counts
            book.RatingCount += 1;
            // Recalculate average directly or approximate (for sum)
            var allReviewsRatingSum = book.Reviews.Sum(r => r.Rating) + rating;
            book.Rating = Math.Round((double)allReviewsRatingSum / book.RatingCount, 1);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn bạn đã gửi đánh giá!";
            return RedirectToAction("Details", new { id = bookId });
        }
    }
}

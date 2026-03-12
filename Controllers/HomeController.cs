using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteThuVien.Data;
using WebsiteThuVien.Models;
using WebsiteThuVien.Models.ViewModels;

namespace WebsiteThuVien.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                FeaturedBooks = await _context.Books
                    .Include(b => b.Category)
                    .Where(b => b.IsFeatured)
                    .Take(8)
                    .ToListAsync(),

                NewReleases = await _context.Books
                    .Include(b => b.Category)
                    .Where(b => b.IsNewRelease)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(8)
                    .ToListAsync(),

                BestSellers = await _context.Books
                    .Include(b => b.Category)
                    .Where(b => b.IsBestSeller)
                    .Take(8)
                    .ToListAsync(),

                Categories = await _context.Categories.ToListAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

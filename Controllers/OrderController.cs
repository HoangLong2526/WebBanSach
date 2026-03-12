using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteThuVien.Data;
using WebsiteThuVien.Models;
using WebsiteThuVien.Models.ViewModels;

namespace WebsiteThuVien.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private const string CartSessionKey = "ShoppingCart";

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng trống! Vui lòng thêm sách trước khi thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            // Pre-fill from session if logged in
            var model = new CheckoutViewModel
            {
                CartItems = cart,
                TotalAmount = cart.Sum(c => c.Total)
            };

            var userName = HttpContext.Session.GetString("UserName");
            if (!string.IsNullOrEmpty(userName))
            {
                model.CustomerName = userName;
                model.Email = HttpContext.Session.GetString("UserEmail") ?? "";
                model.Phone = HttpContext.Session.GetString("UserPhone") ?? "";
                model.Address = HttpContext.Session.GetString("UserAddress") ?? "";
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            model.CartItems = cart;
            model.TotalAmount = cart.Sum(c => c.Total);

            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            var order = new Order
            {
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                Note = model.Note,
                TotalAmount = model.TotalAmount,
                OrderDate = DateTime.Now,
                Status = "Chờ xác nhận"
            };

            // Link to user if logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                order.UserId = userId.Value;
            }

            foreach (var item in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Clear cart
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }
    }
}

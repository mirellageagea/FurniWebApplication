using FurniWebApplication.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminOrderController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminOrderController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = await _db.Carts
                .Include(c => c.Product)
                .Where(c => c.StatusId == 2)
                .ToListAsync();

            
            var orders = cartItems
                .GroupBy(c => new { c.UserId, c.CompletedAt, c.FirstName, c.LastName, c.Email, c.CouponCode })
                .Select(g => new
                {
                    UserId = g.Key.UserId,
                    FirstName = g.Key.FirstName,
                    LastName = g.Key.LastName,
                    Email = g.Key.Email,
                    CompletedAt = g.Key.CompletedAt,
                    CouponCode = g.Key.CouponCode,
                    Items = g.ToList(),
                    SubTotal = Math.Round(g.Sum(x => x.Product.Price * x.Quantity), 2),
                    Discount = g.FirstOrDefault()?.DiscountAmount ?? 0,
                    Total = Math.Round(
                        g.Sum(x => x.Product.Price * x.Quantity) -
                        (g.FirstOrDefault()?.DiscountAmount ?? 0), 2)
                })
                .OrderByDescending(x => x.CompletedAt)
                .ToList();

            ViewBag.Orders = orders;
            return View();
        }
    }
}
using FurniWebApplication.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ApplicationDbContext db,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            
            var totalOrders = _db.Carts
                .Where(c => c.StatusId == 2)
                .AsEnumerable()
                .GroupBy(c => new { c.UserId, c.CompletedAt?.Date })
                .Count();

            
            var totalUsers = await _userManager.Users.CountAsync();

            
            var cartItems = await _db.Carts
                .Include(c => c.Product)
                .Where(c => c.StatusId == 2)
                .ToListAsync();

            double totalRevenue = cartItems
                .Sum(c => c.Product.Price * c.Quantity);

            
            double totalDiscount = cartItems
                .GroupBy(c => c.CompletedAt)
                .Sum(g => g.FirstOrDefault()?.DiscountAmount ?? 0);

            double finalRevenue = Math.Round(totalRevenue - totalDiscount, 2);

            
            var totalProducts = await _db.Products.CountAsync();

            
            var totalCoupons = await _db.Coupons.CountAsync();

            
            var dailySummary = cartItems
                .Where(c => c.CompletedAt >= DateTime.Now.AddDays(-7))
                .GroupBy(c => c.CompletedAt?.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Orders = g.Select(x => new { x.UserId, x.CompletedAt })
                              .Distinct().Count(),
                    Revenue = Math.Round(
                        g.Sum(x => x.Product.Price * x.Quantity) -
                        (g.FirstOrDefault()?.DiscountAmount ?? 0), 2)
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalRevenue = finalRevenue;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCoupons = totalCoupons;
            ViewBag.DailySummary = dailySummary;

            return View();
        }
    }
}
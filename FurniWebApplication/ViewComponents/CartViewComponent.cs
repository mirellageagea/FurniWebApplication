using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurniWebApplication.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;

        public CartViewComponent(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return View(new List<Cart>());
            }

            List<Cart> cartItems = await _db.Carts
                .Include(c => c.Product)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToListAsync();

            double total = cartItems.Sum(c => c.Product.Price * c.Quantity);
            ViewBag.Total = total;

            return View(cartItems);
        }
    }
}
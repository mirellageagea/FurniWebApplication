using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurniWebApplication.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ShopController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string? category)
        {
            List<Product> products;

            if (!string.IsNullOrEmpty(category))
            {
                products = _db.Products.Where(p => p.Category == category).ToList();
            }
            else
            {
                products = _db.Products.ToList();
            }

            ViewBag.CurrentCategory = category;
            return View(products);
        }
    }
}
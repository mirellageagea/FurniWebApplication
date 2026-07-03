using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FurniWebApplication.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

       
        public IActionResult Index()
        {
            string userId = GetUserId();

            List<Cart> cartItems = _db.Carts
                .Include(c => c.Product)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToList();

            double total = cartItems.Sum(c => c.Product.Price * c.Quantity);
            ViewBag.Total = total;
            ViewBag.FinalTotal = total;

            return View(cartItems);
        }

       
        public IActionResult Add(int id)
        {
            string userId = GetUserId();

            Product product = _db.Products.Find(id);
            if (product == null) return NotFound();

            
            if (product.Stock <= 0)
            {
                TempData["Error"] = "Sorry, this product is out of stock.";
                return RedirectToAction("Index", "Shop");
            }

            
            Cart existingItem = _db.Carts
                .FirstOrDefault(c => c.UserId == userId
                    && c.ProductId == id
                    && c.StatusId == 1);

            if (existingItem != null)
            {
                if (existingItem.Quantity >= product.Stock)
                {
                    TempData["Error"] = $"Sorry, only {product.Stock} items available in stock.";
                    return RedirectToAction("Index");
                }

                existingItem.Quantity++;
                _db.Carts.Update(existingItem);
            }
            else
            {
                Cart cartItem = new Cart
                {
                    UserId = userId,
                    ProductId = id,
                    Quantity = 1,
                    StatusId = 1, 
                    CreatedAt = DateTime.Now
                };
                _db.Carts.Add(cartItem);
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        
        public IActionResult Increase(int id)
        {
            Cart cartItem = _db.Carts
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == id);

            if (cartItem != null)
            {
                if (cartItem.Quantity >= cartItem.Product.Stock)
                {
                    TempData["Error"] = $"Sorry, only {cartItem.Product.Stock} items available in stock.";
                    return RedirectToAction("Index");
                }

                cartItem.Quantity++;
                _db.Carts.Update(cartItem);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        public IActionResult Decrease(int id)
        {
            Cart cartItem = _db.Carts.Find(id);
            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    _db.Carts.Update(cartItem);
                }
                else
                {
                    _db.Carts.Remove(cartItem);
                }
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        
        public IActionResult Remove(int id)
        {
            Cart cartItem = _db.Carts.Find(id);
            if (cartItem != null)
            {
                _db.Carts.Remove(cartItem);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            string userId = GetUserId();

            List<Cart> cartItems = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            double total = Math.Round(
                cartItems.Sum(c => c.Product.Price * c.Quantity), 2);
            double discount = 0;
            double finalTotal = total;
            string couponCode = "";

            
            string sessionCoupon = HttpContext.Session.GetString("CouponCode");

            if (!string.IsNullOrEmpty(sessionCoupon))
            {
                
                Coupon coupon = _db.Coupons.FirstOrDefault(c =>
                    c.Code == sessionCoupon &&
                    c.IsActive &&
                    c.ExpiryDate >= DateTime.Now);

                if (coupon != null)
                {
                    couponCode = sessionCoupon;
                    discount = Math.Round(total * coupon.DiscountPercent / 100, 2);
                    finalTotal = Math.Round(total - discount, 2);
                    ViewBag.CouponMessage = $"Coupon '{couponCode}' applied! You save ${discount}";
                    ViewBag.CouponValid = true;
                    ViewBag.CouponCode = couponCode;
                }
                else
                {
                   
                    HttpContext.Session.Remove("CouponCode");
                }
            }

            ViewBag.CartItems = cartItems;
            ViewBag.Total = total;
            ViewBag.Discount = discount;
            ViewBag.FinalTotal = finalTotal;

            return View();
        }


        [HttpGet]
        public IActionResult ValidateCoupon(string couponCode)
        {
            string userId = GetUserId();

            List<Cart> cartItems = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToList();

           
            double total = Math.Round(
                cartItems.Sum(c => c.Product.Price * c.Quantity), 2);

            Coupon coupon = _db.Coupons.FirstOrDefault(c =>
                c.Code == couponCode &&
                c.IsActive &&
                c.ExpiryDate >= DateTime.Now);

            if (coupon != null)
            {
                
                double discount = Math.Round(total * coupon.DiscountPercent / 100, 2);
                double finalTotal = Math.Round(total - discount, 2);

               
                HttpContext.Session.SetString("CouponCode", couponCode);

                return Json(new
                {
                    valid = true,
                    discount = discount,
                    finalTotal = finalTotal,
                    originalTotal = total,
                    message = "Coupon applied!"
                });
            }
            else
            {
                HttpContext.Session.Remove("CouponCode");
                HttpContext.Session.Remove("Discount");

                return Json(new
                {
                    valid = false,
                    discount = 0,
                    finalTotal = total,
                    originalTotal = total,
                    message = "Invalid or expired coupon code."
                });
            }
        }


        [HttpPost]
        public IActionResult PlaceOrder(string FirstName, string LastName,
         string Address, string Email, string Phone,
         string? CouponCode, string? OrderNotes, string? Country)
        {
            string userId = GetUserId();

            List<Cart> cartItems = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            
            double total = Math.Round(
                cartItems.Sum(c => c.Product.Price * c.Quantity), 2);
            double discount = 0;
            double finalTotal = total;
            string appliedCoupon = "";

            
            string sessionCoupon = HttpContext.Session.GetString("CouponCode");
            string couponToUse = !string.IsNullOrEmpty(sessionCoupon)
                ? sessionCoupon : CouponCode;

            if (!string.IsNullOrEmpty(couponToUse))
            {
                Coupon coupon = _db.Coupons.FirstOrDefault(c =>
                    c.Code == couponToUse &&
                    c.IsActive &&
                    c.ExpiryDate >= DateTime.Now);

                if (coupon != null)
                {
                    
                    discount = Math.Round(total * coupon.DiscountPercent / 100, 2);
                    finalTotal = Math.Round(total - discount, 2);
                    appliedCoupon = couponToUse;
                }
            }

            var completedAt = DateTime.Now;

            foreach (var item in cartItems)
            {
                item.StatusId = 2;
                item.CompletedAt = completedAt;
                item.FirstName = FirstName;
                item.LastName = LastName;
                item.Address = Address;
                item.Email = Email;
                item.Phone = Phone;
                item.Country = Country;
                item.CouponCode = string.IsNullOrEmpty(appliedCoupon) ? null : appliedCoupon;
                item.DiscountAmount = discount;

                item.Product.Stock -= item.Quantity;
                _db.Products.Update(item.Product);
                _db.Carts.Update(item);
            }

            _db.SaveChanges();

            
            HttpContext.Session.Remove("CouponCode");
            HttpContext.Session.Remove("Discount");

            return RedirectToAction("OrderConfirmation",
                new { completedAt = completedAt.ToString("o") });
        }


        public IActionResult OrderConfirmation(string completedAt)
        {
            string userId = GetUserId();

            DateTime orderTime = DateTime.Parse(completedAt);

            
            List<Cart> completedItems = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId
                    && c.StatusId == 2
                    && c.CompletedAt == orderTime)
                .ToList();

            double total = completedItems.Sum(c => c.Product.Price * c.Quantity);
            double discount = completedItems.FirstOrDefault()?.DiscountAmount ?? 0;

            ViewBag.Total = total;
            ViewBag.Discount = discount;
            ViewBag.FinalTotal = Math.Round(total - discount, 2);
            ViewBag.FirstName = completedItems.FirstOrDefault()?.FirstName;

            return View(completedItems);
        }

        
        public IActionResult CartPartial()
        {
            return ViewComponent("Cart");
        }

        
        [HttpPost]
        public IActionResult UpdateCart(int itemId, string action)
        {
            string userId = GetUserId();

            Cart cartItem = _db.Carts
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == itemId && c.UserId == userId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Item not found." });
            }

            switch (action)
            {
                case "increase":
                    if (cartItem.Quantity >= cartItem.Product.Stock)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Sorry, only {cartItem.Product.Stock} items available."
                        });
                    }
                    cartItem.Quantity++;
                    _db.Carts.Update(cartItem);
                    break;

                case "decrease":
                    if (cartItem.Quantity > 1)
                    {
                        cartItem.Quantity--;
                        _db.Carts.Update(cartItem);
                    }
                    else
                    {
                        _db.Carts.Remove(cartItem);
                    }
                    break;

                case "remove":
                    _db.Carts.Remove(cartItem);
                    break;
            }

            _db.SaveChanges();

            
            int cartCount = _db.Carts
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Quantity);

            return Json(new { success = true, cartCount = cartCount });
        }


        [HttpGet]
        public IActionResult AjaxIncrease(int id)
        {
            string userId = GetUserId();
            Cart cartItem = _db.Carts
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (cartItem == null)
                return Json(new { success = false, message = "Item not found." });

            if (cartItem.Quantity >= cartItem.Product.Stock)
            {
                
                return Json(new
                {
                    success = false,
                    message = $"Sorry, only {cartItem.Product.Stock} items available.",
                    currentQuantity = cartItem.Quantity 
                });
            }

            cartItem.Quantity++;
            _db.Carts.Update(cartItem);
            _db.SaveChanges();

            int cartCount = _db.Carts
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Quantity);

            double newSubtotal = cartItem.Product.Price * cartItem.Quantity;
            double newTotal = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Product.Price * c.Quantity);

            return Json(new
            {
                success = true,
                cartCount = cartCount,
                newQuantity = cartItem.Quantity,
                newSubtotal = newSubtotal,
                newTotal = newTotal,
                itemId = id
            });
        }


        [HttpGet]
        public IActionResult AjaxDecrease(int id)
        {
            string userId = GetUserId();
            Cart cartItem = _db.Carts
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            bool removed = false;
            double newSubtotal = 0;

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    _db.Carts.Update(cartItem);
                    newSubtotal = cartItem.Product.Price * cartItem.Quantity;
                }
                else
                {
                    _db.Carts.Remove(cartItem);
                    removed = true;
                }
                _db.SaveChanges();
            }

            int cartCount = _db.Carts
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Quantity);

            double newTotal = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Product.Price * c.Quantity);

            return Json(new
            {
                success = true,
                cartCount = cartCount,
                newQuantity = removed ? 0 : cartItem.Quantity,
                newSubtotal = newSubtotal,
                newTotal = newTotal,
                itemId = id,
                removed = removed
            });
        }

        
        [HttpGet]
        public IActionResult AjaxRemove(int id)
        {
            string userId = GetUserId();
            Cart cartItem = _db.Carts
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (cartItem != null)
            {
                _db.Carts.Remove(cartItem);
                _db.SaveChanges();
            }

            int cartCount = _db.Carts
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .Sum(c => c.Quantity);

            double newTotal = _db.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && c.StatusId == 1)
                .ToList()
                .Sum(c => c.Product.Price * c.Quantity);

            return Json(new
            {
                success = true,
                cartCount = cartCount,
                newTotal = newTotal,
                itemId = id,
                removed = true
            });
        }
    }
}
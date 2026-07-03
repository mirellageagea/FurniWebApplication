using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurniWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminCouponController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminCouponController(ApplicationDbContext db)
        {
            _db = db;
        }

        
        public IActionResult Index()
        {
            List<Coupon> couponList = _db.Coupons.ToList();
            return View(couponList);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Coupon obj)
        {
            bool codeExists = _db.Coupons.Any(c => c.Code == obj.Code);
            if (codeExists)
            {
                ModelState.AddModelError("Code", "This coupon code already exists.");
            }

            if (ModelState.IsValid)
            {
                _db.Coupons.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();
            Coupon couponFromDb = _db.Coupons.Find(id);
            if (couponFromDb == null) return NotFound();
            return View(couponFromDb);
        }

       
        [HttpPost]
        public IActionResult Edit(Coupon obj)
        {
            if (ModelState.IsValid)
            {
                _db.Coupons.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();
            Coupon couponFromDb = _db.Coupons.Find(id);
            if (couponFromDb == null) return NotFound();
            return View(couponFromDb);
        }

        
        [HttpPost]
        public IActionResult DeletePost(int? id)
        {
            Coupon obj = _db.Coupons.Find(id);
            if (obj == null) return NotFound();
            _db.Coupons.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
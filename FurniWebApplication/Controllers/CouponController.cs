using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurniWebApplication.Controllers
{
    public class CouponController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CouponController(ApplicationDbContext db)
        {
            _db = db;
        }

        //INDEX: List all coupons
        public IActionResult Index()
        {
            List<Coupon> couponList = _db.Coupons.ToList();
            return View(couponList);
        }

        //GET: CREATE
        public IActionResult Create()
        {
            return View();
        }

        //POST: CREATE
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

        //GET: EDIT
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) 
                return NotFound();

            Coupon couponFromDb = _db.Coupons.Find(id);
            if (couponFromDb == null)
                return NotFound();

            return View(couponFromDb);
        }

        //POST: EDIT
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

        //GET: DELETE
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            Coupon couponFromDb = _db.Coupons.Find(id);
            if (couponFromDb == null) return NotFound();

            return View(couponFromDb);
        }

        //POST: DELETE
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
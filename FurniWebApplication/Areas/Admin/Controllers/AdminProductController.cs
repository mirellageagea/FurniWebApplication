using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurniWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminProductController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminProductController(ApplicationDbContext db,
            IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        
        public IActionResult Index()
        {
            List<Product> productList = _db.Products.ToList();
            return View(productList);
        }

     
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Product obj, IFormFile? imageFile,
            string? selectedImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() +
                        Path.GetExtension(imageFile.FileName);
                    string productPath = Path.Combine(wwwRootPath, "images", "products");

                    if (!Directory.Exists(productPath))
                        Directory.CreateDirectory(productPath);

                    using (var fileStream = new FileStream(
                        Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }
                    obj.ImageUrl = "/images/products/" + fileName;
                }
                else if (!string.IsNullOrEmpty(selectedImageUrl))
                {
                    obj.ImageUrl = selectedImageUrl;
                }

                _db.Products.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();
            Product productFromDb = _db.Products.Find(id);
            if (productFromDb == null) return NotFound();
            return View(productFromDb);
        }

        
        [HttpPost]
        public IActionResult Edit(Product obj, IFormFile? imageFile,
            string? selectedImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() +
                        Path.GetExtension(imageFile.FileName);
                    string productPath = Path.Combine(wwwRootPath, "images", "products");

                    if (!Directory.Exists(productPath))
                        Directory.CreateDirectory(productPath);

                    if (!string.IsNullOrEmpty(obj.ImageUrl))
                    {
                        string oldImagePath = Path.Combine(wwwRootPath,
                            obj.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(
                        Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }
                    obj.ImageUrl = "/images/products/" + fileName;
                }
                else if (!string.IsNullOrEmpty(selectedImageUrl))
                {
                    obj.ImageUrl = selectedImageUrl;
                }

                _db.Products.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();
            Product productFromDb = _db.Products.Find(id);
            if (productFromDb == null) return NotFound();
            return View(productFromDb);
        }

       
        [HttpPost]
        public IActionResult DeletePost(int? id)
        {
            Product obj = _db.Products.Find(id);
            if (obj == null) return NotFound();

            if (!string.IsNullOrEmpty(obj.ImageUrl))
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string oldImagePath = Path.Combine(wwwRootPath,
                    obj.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            _db.Products.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using FurniWebApplication.Data;
using FurniWebApplication.Models;
using Microsoft.AspNetCore.Authorization;

namespace FurniWebApplication.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        //INDEX: List all products
        public IActionResult Index()
        {
            List<Product> productList = _db.Products.ToList();
            return View(productList);
        }

        //GET: CREATE
        public IActionResult Create()
        {
            return View();
        }

        //POST: CREATE
        [HttpPost]
        public IActionResult Create(Product obj, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                
                if (imageFile != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string productPath = Path.Combine(wwwRootPath, "images", "products");

                    if (!Directory.Exists(productPath))
                        Directory.CreateDirectory(productPath);

                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }

                    obj.ImageUrl = "/images/products/" + fileName;
                }

                _db.Products.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        //GET: EDIT
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0) return NotFound();

            Product productFromDb = _db.Products.Find(id);
            if (productFromDb == null) return NotFound();

            return View(productFromDb);
        }

        //POST: EDIT
        [HttpPost]
        public IActionResult Edit(Product obj, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string productPath = Path.Combine(wwwRootPath, "images", "products");

                    if (!Directory.Exists(productPath))
                        Directory.CreateDirectory(productPath);

                    
                    if (!string.IsNullOrEmpty(obj.ImageUrl))
                    {
                        string oldImagePath = Path.Combine(wwwRootPath, obj.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        imageFile.CopyTo(fileStream);
                    }

                    obj.ImageUrl = "/images/products/" + fileName;
                }

                _db.Products.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        //GET: DELETE
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            Product productFromDb = _db.Products.Find(id);
            if (productFromDb == null) return NotFound();

            return View(productFromDb);
        }

        //POST: DELETE
        [HttpPost]
        public IActionResult DeletePost(int? id)
        {
            Product obj = _db.Products.Find(id);
            if (obj == null) return NotFound();

            
            if (!string.IsNullOrEmpty(obj.ImageUrl))
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string oldImagePath = Path.Combine(wwwRootPath, obj.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            _db.Products.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
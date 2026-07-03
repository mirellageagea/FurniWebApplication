using Microsoft.AspNetCore.Mvc;

namespace FurniWebApplication.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
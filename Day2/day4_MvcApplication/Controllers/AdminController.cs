using Microsoft.AspNetCore.Mvc;

namespace day10_MvcApplication.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

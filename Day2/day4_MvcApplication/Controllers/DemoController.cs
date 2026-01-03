using Microsoft.AspNetCore.Mvc;

namespace day10_MvcApplication.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

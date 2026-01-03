using Microsoft.AspNetCore.Mvc;

namespace day10_MvcApplication.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public ActionResult<string> usercredentials(string username, string password)
        {
            return $"username:{username} password : {password}";
        }
    }
}

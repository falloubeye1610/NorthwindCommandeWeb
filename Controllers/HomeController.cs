using Microsoft.AspNetCore.Mvc;

namespace NorthwindCommandeWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
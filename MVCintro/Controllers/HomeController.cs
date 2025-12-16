using Microsoft.AspNetCore.Mvc;

namespace MVCintro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<string> brands = new List<string>()
            {
                "Gucci",
                "Louis Vuitton",
                "Zara",
                "Lacoste"
            };
            return View(brands);
        }
    }
}

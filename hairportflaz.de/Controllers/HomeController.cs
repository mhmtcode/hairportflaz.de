using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

       
    }
}

using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

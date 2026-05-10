using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Controllers
{
    public class TeamsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

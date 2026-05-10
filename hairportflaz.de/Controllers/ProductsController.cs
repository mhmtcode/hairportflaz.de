using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

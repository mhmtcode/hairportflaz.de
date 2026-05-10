using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Controllers
{
    public class PhotogalleryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

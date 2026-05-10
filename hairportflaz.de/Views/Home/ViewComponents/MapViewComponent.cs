using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Home.ViewComponents
{
    public class MapViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

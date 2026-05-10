using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Home.ViewComponents
{
    public class ServicesViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

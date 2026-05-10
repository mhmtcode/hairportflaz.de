using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Home.ViewComponents
{
    public class TeamsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

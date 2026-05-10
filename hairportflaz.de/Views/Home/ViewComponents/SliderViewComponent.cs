using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Home.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

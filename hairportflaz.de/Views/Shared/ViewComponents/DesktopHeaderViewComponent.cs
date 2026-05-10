using Microsoft.AspNetCore.Mvc;
namespace hairportflaz.de.Views.Shared.ViewComponents
{
    public class DesktopHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

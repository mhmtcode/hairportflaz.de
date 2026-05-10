using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Home.ViewComponents
{
    public class PacketViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

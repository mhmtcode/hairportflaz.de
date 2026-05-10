using Microsoft.AspNetCore.Mvc;

namespace hairportflaz.de.Views.Photogallery.ViewComponents
{
    public class PhotoCategoryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

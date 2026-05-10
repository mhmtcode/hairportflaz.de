using Microsoft.AspNetCore.Mvc;
namespace hairportflaz.de.Views.Shared.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            ViewBag.Map = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d155.47039920366296!2d7.07746580724491!3d51.43012618341562!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x47b8ddacfdd23de5%3A0x1930defd97200365!2sHairport%20Flanz!5e0!3m2!1str!2sde!4v1718914275858!5m2!1str!2sde";
            ViewBag.Email = "info@hairportflaz.de";
            ViewBag.Adress = "Schulte-Hinsel-Straße 21,<br />\n  45277, ESSEN";
            return View();
        }
    }
}

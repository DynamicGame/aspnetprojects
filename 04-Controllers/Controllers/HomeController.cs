using Microsoft.AspNetCore.Mvc;

namespace _04_Controllers.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Home()
        {
            return Content("Welcome to the Best Bank");
        }

        [Route("/statement-of-account")]
        public IActionResult RedirectToAccountStatement()
        
        {
            return RedirectToActionPermanent("GetAccountStatement", "Bank");
        }
    }
}

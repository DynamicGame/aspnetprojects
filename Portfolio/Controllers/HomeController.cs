using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index(int? id)
        {
            ViewBag.Title = "Abdulbasit Soliu | Portfolio";
            return View();
            
        }

        [Route("/projects")]
        public IActionResult Projects()
        {
            
            return View();
        }




    }
}

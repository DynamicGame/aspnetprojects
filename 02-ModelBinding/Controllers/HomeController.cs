using _02_ModelBinding.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02_ModelBinding.Controllers
{
    public class HomeController : Controller
    {
        [Route("home")]
        [Route("/")]
        public IActionResult Index()
        {
           ViewBag.Title = "Home Page";
            ViewData["book"] = new Book() { Id=20};
            var book2 = new Book() { Id =30};
            return View(book2);
        }

        [Route("/contact-us")]
        public IActionResult ContactUs()
        {
            ViewBag.Title = "Contact Us";
            return View();
        }
    }
}

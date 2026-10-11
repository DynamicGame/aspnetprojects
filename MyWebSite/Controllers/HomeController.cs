using Microsoft.AspNetCore.Mvc;
using MyWebSite.Models;
using MyWebSite.Services.EmailServices;

namespace MyWebSite.Controllers
{
    public class HomeController : Controller
    {
      
        [Route("/")]
        public IActionResult Index( )
        {
            
            return View();
        }

       
           
    }
}

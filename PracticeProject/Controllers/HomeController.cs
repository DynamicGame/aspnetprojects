using Microsoft.AspNetCore.Mvc;

namespace PracticeProject.Controllers
{
    public class HomeController : Controller
    {
        [Route("/{id?}")]
        public  IActionResult Index([FromRoute] int? id)
        {

            return Content("Hello", "text/plain");
        }




    
    }
}

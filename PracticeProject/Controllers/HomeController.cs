using Microsoft.AspNetCore.Mvc;
using PracticeProject.Models;

namespace PracticeProject.Controllers
{
    public class HomeController : Controller
    {
        [Route("/{id?}")]
        public IActionResult Index(Student student)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(x => x.Errors).
                    Select(x => x.ErrorMessage).ToList();
                   
               var result = string.Join(Environment.NewLine, errors);
                return Content(result, "text/plain");
            }
            return Content("Hello", "text/plain");
        }





    }
}

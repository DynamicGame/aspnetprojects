using _05_E_Commerce.CustomModelBinders;
using _05_E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05_E_Commerce.Controllers
{
    public class HomeController : Controller
    {
        [HttpPost]
        [Route("/order")]
        public IActionResult Index( Order order)
        {
            var randomNumber = new Random().Next(1, 99999 + 1);
            order.OrderNo = randomNumber;
            if (!ModelState.IsValid)
            {
               var errorMessages = ModelState.Values.SelectMany(value => value.Errors).
                    Select(error => error.ErrorMessage);
                var errorMessage = string.Join(Environment.NewLine, errorMessages);
                return BadRequest(errorMessage);
            }
            return Content($"New Order Number: {order.OrderNo}");
        }
    }
}

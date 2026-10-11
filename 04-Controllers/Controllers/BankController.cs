using _04_Controllers.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _04_Controllers.Controllers
{
    public class BankController : Controller 
    {
        private readonly BankDetails bankDeatils = new BankDetails()
        {
            accountHolderName = Resource.Name,
            AccountNumber = 1001,
            CurrentBalance = 500
        };
        [Route("/account-details")]
        public IActionResult GetBankDetails()
        {
             
            return Json(bankDeatils);
        }

        [Route("/account-statement")]
        public IActionResult GetAccountStatement()
        {
            return File("/Invoice.pdf", "application/pdf");
        }

        [Route("/get-current-balance/{accountNumber:min(2)}")]
        
        public IActionResult GetCurrentBalance(int? accountNumber)
        {
            if (accountNumber.HasValue)
            {
                if (accountNumber == 1001)
                {
                    return RedirectToAction("Home", "Home");
                    return Content($"{bankDeatils.CurrentBalance}", "text/plain");
                }
                return BadRequest("Account Number should be 1001");
            }
            else
            {
                return NotFound("Account Number should be supplied");
            }

        }
    }
}

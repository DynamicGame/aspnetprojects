using Microsoft.AspNetCore.Mvc;
using MyWebSite.Models;
using MyWebSite.Services.EmailServices;

namespace MyWebSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailSender _emailSender;
        public HomeController(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }
        [Route("/")]
        public IActionResult Index( )
        {
            
            return View();
        }

        [Route("/send-email")]
        public async Task<IActionResult> SendEmail([FromForm] MailInfo mailInfo)
        {
            await _emailSender.SendAsync(mailInfo.Email, mailInfo.Subject, mailInfo.Message);
            return RedirectToAction("Index");
        }

        [Route("countries")]
        public IActionResult Countries()
        {
            var model = new List<string>
            {
                "Nigeria",
                "Ghana",
                "South Africa",
                "Kenya",
                "Egypt"
            };

            return ViewComponent("Countries", new { Countries = model });
        }
    }
}

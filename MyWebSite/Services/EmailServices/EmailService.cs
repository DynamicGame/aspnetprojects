using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Http.Json;

namespace MyWebSite.Services.EmailServices
{
    public class EmailService : IEmailSender
    {



      


        public async Task SendAsync(
            string to,
            string subject,
            string html)
        {
            var client = new HttpClient();
            var payload = new
            {
                from = "soliuabdulbasit03@gmail.com",
                to,
                subject,
                html
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://sendlib.samueltuoyo.com/api/send");

            request.Headers.Authorization = new AuthenticationHeaderValue(
                "Bearer", "sl_1c54e38c_9ebbac2ff823262acf0da4153fcc0a076f25d333bf1d5de82381310c"

                    ?? throw new InvalidOperationException("Sendlib API key is missing."));

            // This puts your email data into the request body.
            request.Content = JsonContent.Create(payload);

            using var response = await client.SendAsync(
                request, cancellationToken:default);

            response.EnsureSuccessStatusCode();
        }
    
}
}

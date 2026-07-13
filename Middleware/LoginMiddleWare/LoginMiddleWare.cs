using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using System.Threading.Tasks;

namespace Middleware.LoginMiddleWare
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class LoginMiddleWare
    {
        private readonly RequestDelegate _next;

        public LoginMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var body = new StreamReader(context.Request.Body);
            if (body == null)
            {
                await context.Response.WriteAsync("Invalid input for 'email'");
                await context.Response.WriteAsync("");
                await context.Response.WriteAsync("Invalid input for 'password'");

            }
            else
            {
                var requestBody = await body.ReadToEndAsync();
                var queryDict = QueryHelpers.ParseQuery(requestBody);

                if (queryDict.ContainsKey("email") && queryDict.ContainsKey("password"))
                {
                    var email = queryDict["email"][0];
                    var password = queryDict["password"][0];
                    if (email == "admin@example.com" && password == "admin1234")
                    {
                        context.Response.StatusCode = 200;
                        await context.Response.WriteAsync("Successful login");
                        return;
                    }
                    else if (password != "admin1234")
                    {
                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync("Invalid Password");
                        return;
                    }
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync("Invalid login");
                    return;
                }

                if (!queryDict.ContainsKey("email"))
                {
                    await context.Response.WriteAsync("Invalid input for 'email'");
                }
                if (!queryDict.ContainsKey("password"))
                {
                    await context.Response.WriteAsync("Invalid input for 'password'");
                }
            }


            await _next(context);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class LoginMiddleWareExtensions
    {
        public static IApplicationBuilder UseLoginMiddleWare(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoginMiddleWare>();
        }
    }
}

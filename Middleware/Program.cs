using Microsoft.AspNetCore.WebUtilities;
using Middleware.LoginMiddleWare;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseWhen(context => context.Request.Method == "POST" && context.Request.Path == "/", app =>
{
    app.UseLoginMiddleWare();

});


app.Run(async context =>
{
    await context.Response.WriteAsync("No Response");
});

app.Run();

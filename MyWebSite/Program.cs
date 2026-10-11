

using Microsoft.AspNetCore.Identity.UI.Services;
using MyWebSite.Services.EmailServices;
using IEmailSender = MyWebSite.Services.EmailServices.IEmailSender;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IEmailSender, EmailService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();

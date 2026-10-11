 using FixTrack.Services.RepairJobDataServices;
using FixTrack.Services.RepairJobDataServices.interfaces;
using FixTrack.Services.RepairServices;
using FixTrack.Services.RepairServices.interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IRepairJobsDataRepository, RepairJobsDataRepository>();
builder.Services.AddSingleton<IRepairService, RepairService>();
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();

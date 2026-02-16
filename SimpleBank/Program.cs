using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.Service.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<SimpleBankContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SimpleBankConnectionString")
    ));
#region
// Service
builder.Services.AddTransient<IUserService, UserService>();
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

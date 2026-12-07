using Menu.Data;
using Menu.Service;
using Microsoft.EntityFrameworkCore;

namespace Menu;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var menuConnectionString = builder.Configuration.GetConnectionString("Menu");
        builder.Services.AddDbContext<AppDbContext>(opt=>opt.UseNpgsql(menuConnectionString));
        builder.Services.AddScoped<FoodService>();

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
        }
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}

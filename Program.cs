using CinemaMvc.Data;
using CinemaMvc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!).LogTo(Console.WriteLine));
builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection2")!).LogTo(Console.WriteLine));
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ReviewService>();
builder.Services.AddScoped<RentalService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.Run();


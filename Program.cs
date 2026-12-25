using CinemaMvc.Repositories;
using CinemaMvc.Data;
using CinemaMvc.Models;
using CinemaMvc.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);
var identityConnection = builder.Configuration.GetConnectionString("IdentityConnection");
if (string.IsNullOrWhiteSpace(identityConnection))
{
    var catalogConnection = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required to configure IdentityDB.");
    identityConnection = new MySqlConnectionStringBuilder(catalogConnection)
    {
        Database = "IdentityDB"
    }.ConnectionString;
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!).LogTo(Console.WriteLine));
builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection2")!).LogTo(Console.WriteLine));
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseMySQL(identityConnection).LogTo(Console.WriteLine));
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(CatalogRepository<>));
builder.Services.AddScoped(typeof(IRentalRepository<>), typeof(RentalRepository<>));
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();
builder.Services.AddSingleton<IReviewService, ReviewService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IRentalService, RentalService>();

var app = builder.Build();
await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.MapRazorPages();
app.Run();



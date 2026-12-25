using CinemaMvc.Models;
using Microsoft.AspNetCore.Identity;

namespace CinemaMvc.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Admin", "Customer"];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles)
        {
            if (await roleManager.RoleExistsAsync(role)) continue;
            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (!result.Succeeded)
                throw new InvalidOperationException($"Could not create the {role} role: {FormatErrors(result)}");
        }

        var email = configuration["AdminUser:Email"];
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Configure AdminUser:Email in User Secrets or environment variables.");

        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            var password = configuration["AdminUser:Password"];
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Configure AdminUser:Password in User Secrets or environment variables.");

            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Could not create the admin account: {FormatErrors(result)}");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");
            if (!result.Succeeded)
                throw new InvalidOperationException($"Could not assign the Admin role: {FormatErrors(result)}");
        }
    }

    private static string FormatErrors(IdentityResult result) =>
        string.Join("; ", result.Errors.Select(error => error.Description));
}

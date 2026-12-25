using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CinemaMvc.Data;

public class AppIdentityDbContextFactory : IDesignTimeDbContextFactory<AppIdentityDbContext>
{
    public AppIdentityDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddUserSecrets<AppIdentityDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connection = configuration.GetConnectionString("IdentityConnection");
        if (string.IsNullOrWhiteSpace(connection))
        {
            var catalogConnection = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required to configure IdentityDB.");
            connection = new MySqlConnectionStringBuilder(catalogConnection)
            {
                Database = "IdentityDB"
            }.ConnectionString;
        }

        var options = new DbContextOptionsBuilder<AppIdentityDbContext>()
            .UseMySQL(connection)
            .Options;
        return new AppIdentityDbContext(options);
    }
}

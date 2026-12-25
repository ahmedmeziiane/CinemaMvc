using System.Text.Json;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
        if (!File.Exists(seedPath))
            seedPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Seed", "genres.json");

        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(seedPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Genre>();
        modelBuilder.Entity<Genre>().HasData(genres);

        var actionId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");
        var scienceFictionId = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c");
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception", GenreId = scienceFictionId, IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator", GenreId = actionId, IsAvailable = true },
            new Movie { Id = 3, Name = "Interstellar", GenreId = scienceFictionId, IsAvailable = true });
    }
}

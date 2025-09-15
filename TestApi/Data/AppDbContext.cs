using Microsoft.EntityFrameworkCore;

namespace MyAwesomeApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<WeatherForecast> Forecasts => Set<WeatherForecast>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<WeatherForecast>().HasData(
    new WeatherForecast { Id = 1, Date = DateTime.SpecifyKind(new DateTime(2025, 1, 1), DateTimeKind.Utc), TemperatureC = 25, Summary = "Hot" },
    new WeatherForecast { Id = 2, Date = DateTime.SpecifyKind(new DateTime(2025, 1, 2), DateTimeKind.Utc), TemperatureC = 20, Summary = "Warm" },
    new WeatherForecast { Id = 3, Date = DateTime.SpecifyKind(new DateTime(2025, 1, 3), DateTimeKind.Utc), TemperatureC = 10, Summary = "Cool" }
    );
}
}
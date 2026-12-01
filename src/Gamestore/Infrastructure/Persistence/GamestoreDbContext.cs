using System.Reflection;
using Domain.Games;
using Domain.Genres;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class GamestoreDbContext(DbContextOptions<GamestoreDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genre> Genres => Set<Genre>();

    public DbSet<GameGenre> GameGenres => Set<GameGenre>();

    public DbSet<GameImage> GameImages => Set<GameImage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<DateTimeUtcConverter>();

        configurationBuilder.Properties<GameId>()
            .HaveConversion<GameIdConverter>();

        configurationBuilder.Properties<GenreId>()
            .HaveConversion<GenreIdConverter>();

        configurationBuilder.Properties<GameImageId>()
            .HaveConversion<GameImageIdConverter>();

        base.ConfigureConventions(configurationBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}

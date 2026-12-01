using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<GamestoreDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(GamestoreDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<GamestoreDbContextInitialiser>();

        services.AddScoped<GenreRepository>();
        services.AddScoped<IGenreRepository>(provider => provider.GetRequiredService<GenreRepository>());
        services.AddScoped<IGenreQueries>(provider => provider.GetRequiredService<GenreRepository>());

        services.AddScoped<GameRepository>();
        services.AddScoped<IGameRepository>(provider => provider.GetRequiredService<GameRepository>());
        services.AddScoped<IGameQueries>(provider => provider.GetRequiredService<GameRepository>());

        services.AddScoped<IGameGenreRepository, GameGenreRepository>();
        services.AddScoped<IGameImageRepository, GameImageRepository>();

        services.AddScoped<IEmailSendingService, EmailSendingService>();
        services.AddScoped<IFileStorage, FileStorageService>();

        return services;
    }
}

using Application.Common.Interfaces;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Tests.Common.TestDoubles;
using Xunit;

namespace Tests.Common;

public class IntegrationTestWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:latest")
        .WithDatabase("gamestore-test-db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public FakeEmailSendingService EmailService { get; } = new();

    public Task InitializeAsync() => _dbContainer.StartAsync();

    public new Task DisposeAsync() => _dbContainer.DisposeAsync().AsTask();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .ConfigureTestServices(services =>
            {
                RegisterDatabase(services);
                RegisterTestDoubles(services);
            })
            .ConfigureAppConfiguration((_, config) =>
            {
                config
                    .AddJsonFile("appsettings.Test.json")
                    .AddEnvironmentVariables();
            });
    }

    private void RegisterDatabase(IServiceCollection services)
    {
        services.RemoveServiceByType(typeof(DbContextOptions<GamestoreDbContext>));
        services.RemoveServiceByType(typeof(IDbContextOptionsConfiguration<GamestoreDbContext>));

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(_dbContainer.GetConnectionString());
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<GamestoreDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(GamestoreDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w =>
            {
                w.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                w.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));
    }

    private void RegisterTestDoubles(IServiceCollection services)
    {
        services.RemoveServiceByType(typeof(IEmailSendingService));
        services.AddSingleton<IEmailSendingService>(EmailService);
    }
}

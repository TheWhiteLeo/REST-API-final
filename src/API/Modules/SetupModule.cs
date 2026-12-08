using API.Filters;
using API.Settings;

namespace API.Modules;

public static class SetupModule
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settingsSection = configuration.GetSection(ApplicationSettings.SectionName);
        services.Configure<ApplicationSettings>(settingsSection);

        var settings = settingsSection.Get<ApplicationSettings>() ?? new ApplicationSettings();

        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddProblemDetails();

        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        services.AddOpenApi();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                if (settings.AllowedCorsOrigins.Contains("*"))
                {
                    policy.AllowAnyOrigin();
                }
                else
                {
                    policy.WithOrigins(settings.AllowedCorsOrigins);
                }

                policy.AllowAnyHeader();
                policy.AllowAnyMethod();
            });
        });

        return services;
    }
}

using Asp.Versioning;
using GuruGateway.Settings.Interfaces;

namespace GuruGateway.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureAllApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenApi();
        services.AddControllers();

        services.ConfigureCors();
        services.ConfigureLogging();
        services.ConfigureVersioning();
        services.ConfigureAuthentication();
        services.ConfigureYarp(configuration);
        services.ConfigureSettings(configuration);

        return services;
    }

    private static void ConfigureVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(
            options => {
                options.ReportApiVersions = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
            }
        );
    }

    private static void ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(
            options => options.AddPolicy(
                "CorsPolicy",
                builder => builder.WithOrigins("http://localhost:5173")
                                  .AllowAnyMethod()
                                  .AllowAnyHeader()
                                  .AllowCredentials())
        );
    }

    private static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {

    }

    private static void ConfigureYarp(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddReverseProxy()
                .LoadFromConfig(configuration.GetSection("ReverseProxy"));
    }

    private static void AddSettings<T>(this IServiceCollection services, IConfiguration configuration) where T : class, ISettings
    {
        services.Configure<T>(configuration.GetSection(T.SectionName));
    }

    private static void ConfigureLogging(this IServiceCollection services)
    {
        services.AddLogging();
    }

    private static void ConfigureAuthentication(this IServiceCollection services)
    {
        services.AddAuthorization();
        services.AddAuthentication();
    }
}

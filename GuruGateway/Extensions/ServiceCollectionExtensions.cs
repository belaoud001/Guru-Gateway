using Asp.Versioning;
using GuruGateway.Settings;
using GuruGateway.Settings.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
        services.ConfigureAuthentication(configuration);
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

    private static void ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var authSettings = configuration.GetSection(AuthSettings.SectionName)
                                                   .Get<AuthSettings>();

        if (authSettings is null)
        {
            throw new InvalidOperationException("AuthSettings configuration is missing or invalid.");
        }

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }
        )
        .AddJwtBearer(
            options =>
            {
                options.Authority = authSettings.Authority;
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidAudience = authSettings.Audience,
                    ValidIssuers = authSettings.ValidIssuers,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception is SecurityTokenExpiredException)
                            context.Response.Headers["Token-Expired"] = "true";

                        return Task.CompletedTask;
                    }
                };
            }
        );

        services.AddAuthorization();
    }
}

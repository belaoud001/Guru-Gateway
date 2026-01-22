using GuruGateway.Middlewares;
using Scalar.AspNetCore;

namespace GuruGateway.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigureMiddlewarePipeline(this WebApplication app)
    {
        app.UseHttpsRedirection();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseCors("CorsPolicy");

        app.MapReverseProxy();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static WebApplication ConfigureEndpoints(this WebApplication app, IWebHostEnvironment env)
    {
        app.MapControllers();

        if (env.IsDevelopment())
        {
            app.MapOpenApi("/openapi/{documentName}.json");
            app.MapScalarApiReference(options =>
            {
                options.WithTitle("GuruPR API")
                       .WithTheme(ScalarTheme.Purple)
                       .WithOpenApiRoutePattern("/openapi/{documentName}.json")
                       .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            });
        }

        return app;
    }
}

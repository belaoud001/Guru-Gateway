using GuruGateway.Extensions;

namespace GuruGateway;

public class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.ConfigureApplication();
            builder.Services.ConfigureAllApplicationServices(builder.Configuration);

            var app = builder.Build();

            app.ConfigureMiddlewarePipeline();
            app.ConfigureEndpoints(builder.Environment);

            await app.RunAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }
}
namespace vohnisca_api_gateway.Core.Extensions.Middleware;

public static class AppServices
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                // MVC stops at 32; a campaign card holds a whole catalog record inside, and Wand of Wonder's alone is 30 deep.
                options.JsonSerializerOptions.MaxDepth = 64;
            });
        services.AddEndpointsApiExplorer();

        return services;
    }
}
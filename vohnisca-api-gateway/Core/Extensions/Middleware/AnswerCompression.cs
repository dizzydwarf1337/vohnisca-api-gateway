using Microsoft.AspNetCore.ResponseCompression;

namespace vohnisca_api_gateway.Core.Extensions.Middleware;

// A session, a scene or a character is hundreds of KB of JSON, a tenth of it compressed.
public static class AnswerCompression
{
    public static IServiceCollection AddAnswerCompression(this IServiceCollection services)
        => services.AddResponseCompression(o =>
        {
            o.EnableForHttps = true;
            // Not Brotli, the default's first: as fast, it leaves such JSON twice as big.
            o.Providers.Add<GzipCompressionProvider>();
        });

    // Not the auth answers: a compressed secret can be guessed by its length (BREACH).
    public static void UseAnswerCompression(this WebApplication app)
        => app.UseWhen(context => !context.Request.Path.StartsWithSegments("/public/auth"), rest => rest.UseResponseCompression());
}

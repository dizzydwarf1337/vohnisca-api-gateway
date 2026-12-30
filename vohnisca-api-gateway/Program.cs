using Application.Interfaces.Behavior;
using Microsoft.AspNetCore.Http.Features;
using Application.Core.ApiResponse;
using vohnisca_api_gateway.Core.Requests;
using vohnisca_api_gateway.Core.Extensions.Cors;
using vohnisca_api_gateway.Core.Extensions.Middleware;
using vohnisca_api_gateway.Core.ServicesConfiguration.Infrastructure;
using vohnisca_api_gateway.Core.ServicesConfiguration.Proxy;
using vohnisca_api_gateway.Core.ServicesConfiguration.rpcClient;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services
    .AddAppServices()
    .AddHttpRpcClients()
    .AddCorsPolicy()
    .AddCoreServices()
    .AddApplicationServices()
    .AddHubProxy(builder.Configuration)
    .AddAnswerCompression();

var app = builder.Build();

app.UseClientAddress();
app.UseAnswerCompression();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("CorsPolicy");

// Stage 10.5: a preview only reads; a call that would write may not carry one.
app.Use(async (context, next) =>
{
    if (context.Request.Headers.ContainsKey("X-Preview-As")
        && !HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsOptions(context.Request.Method))
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsJsonAsync(ApiResponse<bool>.Failure(Errors.PreviewDenied, 403));
        return;
    }
    await next(context);
});

app.Use(async (context, next) =>
{
    try
    {
        if (context.Request.HasFormContentType &&
            context.Request.ContentType!.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrEmpty(context.RequestServices.GetRequiredService<ICurrentUserService>().Token))
                throw new PictureException(Errors.Unauthorized.Saying("Sign in to upload a picture."), 401);
            const int limit = GetFileContent.MultipartLimit;
            if (context.Request.ContentLength > limit)
                throw new PictureException(Errors.ImageTooLarge, 413);
            if (context.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } size)
                size.MaxRequestBodySize = limit;
        }
        await next(context);
    }
    catch (PictureException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = ex.Status;
        await context.Response.WriteAsJsonAsync(ApiResponse<bool>.Failure(ex.Error, ex.Status));
    }
});

app.MapControllers();
app.MapReverseProxy();

app.Run();

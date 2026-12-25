using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using vohnisca_api_gateway.Controllers;
using vohnisca_api_gateway.Core.Extensions.Middleware;
using vohnisca_api_gateway.Core.ServicesConfiguration.Infrastructure;
using vohnisca_api_gateway.Core.ServicesConfiguration.rpcClient;

namespace Tests;

// The gateway's own routes over HTTP, with one stand-in for every service: Answers has a method's result (a delegate is run),
// Asked what the methods were called with.
public sealed class GatewayHost : IAsyncDisposable
{
    public readonly ConcurrentDictionary<string, Func<CancellationToken, Task<string>>> Answers = new();
    public readonly ConcurrentQueue<(string Method, JsonObject Params)> Asked = new();
    private readonly List<WebApplication> _apps = [];
    public HttpClient Client { get; private set; } = null!;

    public static async Task<GatewayHost> Start()
    {
        var host = new GatewayHost();
        var services = host.Build(WebApplication.CreateSlimBuilder());
        services.MapPost("/{**rest}", async (HttpRequest request) =>
        {
            var call = (await JsonNode.ParseAsync(request.Body))!;
            var method = (string)call["method"]!;
            var given = call["params"] as JsonObject ?? new JsonObject();
            host.Asked.Enqueue((method, given["request"] as JsonObject ?? given));
            return Results.Text(host.Answers.TryGetValue(method, out var answer)
                ? $$"""{"jsonrpc":"2.0","id":1,"result":{{await answer(request.HttpContext.RequestAborted)}}}"""
                : """{"jsonrpc":"2.0","id":1,"error":{"code":-32601,"message":"No such method"}}""", "application/json");
        });
        await services.StartAsync();

        var builder = WebApplication.CreateBuilder();
        foreach (var service in new[] { "Mail", "Auth", "User", "Campaign", "Character", "Session", "Workshop" })
            builder.Configuration[$"RpcServices:{service}Service"] = services.Urls.Single();
        builder.Services.AddAppServices().AddHttpRpcClients().AddCoreServices().AddAnswerCompression();
        builder.Services.AddControllers().AddApplicationPart(typeof(BaseController).Assembly);
        var gateway = host.Build(builder);
        gateway.UseAnswerCompression();
        gateway.MapControllers();
        await gateway.StartAsync();
        host.Client = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.None, UseProxy = false })
        { BaseAddress = new Uri(gateway.Urls.Single()), DefaultRequestHeaders = { { "Authorization", "Bearer token" } } };
        return host;
    }

    private WebApplication Build(WebApplicationBuilder builder)
    {
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        var app = builder.Build();
        _apps.Add(app);
        return app;
    }

    public void Answer(string method, string result) => Answers[method] = _ => Task.FromResult(result);

    // A .NET service's answer, in its envelope.
    public void AnswerData(string method, string data) => Answer(method, $$"""{"IsSuccess":true,"Data":{{data}},"Error":null,"StatusCode":200}""");

    public async Task<JsonElement> Get(string path)
    {
        using var answer = await Client.GetAsync(path);
        var text = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.IsSuccessStatusCode, $"{path}: {(int)answer.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("value");
    }

    public JsonObject? Given(string method) => Asked.LastOrDefault(a => a.Method == method).Params;

    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        foreach (var app in _apps) await app.DisposeAsync();
    }
}

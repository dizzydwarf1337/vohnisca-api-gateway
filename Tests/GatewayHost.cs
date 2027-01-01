using System.Collections.Concurrent;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using vohnisca_api_gateway.Controllers;
using vohnisca_api_gateway.Core.Extensions.Middleware;
using vohnisca_api_gateway.Core.ServicesConfiguration.Infrastructure;
using vohnisca_api_gateway.Core.ServicesConfiguration.rpcClient;

// The gateway's start looks through every loaded assembly (AddMediatR), and fails on the one a DispatchProxy of a test beside
// it is still being built in.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Tests;

// The gateway's own routes over HTTP, with one stand-in for every service: Answers has a method's result (a delegate is run),
// Refused a JSON-RPC error's, Asked what the methods were called with, Log what the gateway wrote to its journal.
public sealed class GatewayHost : IAsyncDisposable
{
    public readonly ConcurrentDictionary<string, Func<CancellationToken, Task<string>>> Answers = new();
    public readonly ConcurrentDictionary<string, string> Refused = new();
    public readonly ConcurrentQueue<(string Method, JsonObject Params)> Asked = new();
    // The methods called with no parameters at all, not even an empty request.
    public readonly ConcurrentBag<string> AskedBare = new();
    public readonly ConcurrentQueue<(LogLevel Level, string Text)> Log = new();
    private readonly List<WebApplication> _apps = [];
    public HttpClient Client { get; private set; } = null!;
    public IReadOnlyList<Endpoint> Endpoints { get; private set; } = [];
    public IServiceProvider Services { get; private set; } = null!;
    // What a method without an answer of its own says; null: that there is no such method.
    public string? AnyAnswer;
    // Whose token it is; null: not said.
    public string? UserId;

    // down: the service whose address nobody listens on.
    public static async Task<GatewayHost> Start(string? down = null)
    {
        var host = new GatewayHost();
        var services = host.Build(WebApplication.CreateSlimBuilder());
        services.MapPost("/{**rest}", async (HttpRequest request) =>
        {
            var call = (await JsonNode.ParseAsync(request.Body))!;
            var method = (string)call["method"]!;
            var given = call["params"] as JsonObject ?? new JsonObject();
            if (call["params"] is null or JsonArray { Count: 0 }) host.AskedBare.Add(method);
            host.Asked.Enqueue((method, given["request"] as JsonObject ?? given));
            if (host.Refused.TryGetValue(method, out var error))
                return Results.Text($$"""{"jsonrpc":"2.0","id":1,"error":{{error}}}""", "application/json");
            return Results.Text(host.Answers.TryGetValue(method, out var answer)
                ? $$"""{"jsonrpc":"2.0","id":1,"result":{{await answer(request.HttpContext.RequestAborted)}}}"""
                : host.AnyAnswer is { } any ? $$"""{"jsonrpc":"2.0","id":1,"result":{{any}}}"""
                : """{"jsonrpc":"2.0","id":1,"error":{"code":-32601,"message":"No such method"}}""", "application/json");
        });
        await services.StartAsync();

        var builder = WebApplication.CreateBuilder();
        foreach (var service in new[] { "Mail", "Auth", "User", "Campaign", "Character", "Session", "Workshop" })
            builder.Configuration[$"RpcServices:{service}Service"] = service == down ? Nowhere : services.Urls.Single();
        builder.Services.AddAppServices().AddHttpRpcClients().AddCoreServices().AddAnswerCompression();
        builder.Services.AddControllers().AddApplicationPart(typeof(BaseController).Assembly);
        var gateway = host.Build(builder, new Journal(host.Log));
        gateway.UseClientAddress();
        gateway.UseAnswerCompression();
        gateway.Use((context, next) =>
        {
            if (host.UserId is { } id) context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", id)]));
            return next(context);
        });
        gateway.MapControllers();
        await gateway.StartAsync();
        host.Services = gateway.Services;
        host.Endpoints = gateway.Services.GetRequiredService<EndpointDataSource>().Endpoints;
        host.Client = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.None, UseProxy = false })
        { BaseAddress = new Uri(gateway.Urls.Single()), DefaultRequestHeaders = { { "Authorization", "Bearer token" } } };
        return host;
    }

    public const string Nowhere = "http://127.0.0.1:1/";

    private WebApplication Build(WebApplicationBuilder builder, ILoggerProvider? journal = null)
    {
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        if (journal is not null) builder.Logging.AddProvider(journal);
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

    // The whole answer as the browser gets it, whatever its status.
    public async Task<(int Status, string Text, JsonElement Body)> Send(HttpMethod method, string path, object? body = null, string? key = null)
    {
        using var request = new HttpRequestMessage(method, path) { Content = body is null ? null : System.Net.Http.Json.JsonContent.Create(body) };
        if (key is not null) request.Headers.Add("Idempotency-Key", key);
        using var answer = await Client.SendAsync(request);
        var text = await answer.Content.ReadAsStringAsync();
        return ((int)answer.StatusCode, text, JsonDocument.Parse(text).RootElement);
    }

    // Whoever isn't signed in.
    public HttpClient Anonymous() => new(new HttpClientHandler { UseProxy = false }) { BaseAddress = Client.BaseAddress };

    public JsonObject? Given(string method) => Asked.LastOrDefault(a => a.Method == method).Params;

    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        foreach (var app in _apps) await app.DisposeAsync();
    }
}

internal sealed class Journal(ConcurrentQueue<(LogLevel, string)> lines) : ILoggerProvider, ILogger
{
    public ILogger CreateLogger(string category) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => true;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> text)
        => lines.Enqueue((level, $"{text(state, exception)} {exception?.Message}"));
    public void Dispose() { }
}

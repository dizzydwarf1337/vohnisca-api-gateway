using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using vohnisca_api_gateway.Core.Extensions.Middleware;

namespace Tests;

public class AnswerCompressionTests
{
    [Theory]
    [InlineData("/sessions/1", true)]
    [InlineData("/public/auth/login", false)]
    public async Task AnswersAreCompressed_ButNotTheAuthOnes(string path, bool compressed)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddAnswerCompression();
        await using var app = builder.Build();
        app.UseAnswerCompression();
        app.Map("/{**rest}", () => Results.Json(new { text = new string('a', 5000) }));
        await app.StartAsync();

        using var client = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.None, UseProxy = false });
        using var request = new HttpRequestMessage(HttpMethod.Get, app.Urls.Single() + path) { Headers = { { "Accept-Encoding", "gzip" } } };
        using var answer = await client.SendAsync(request);

        Assert.Equal(compressed, answer.Content.Headers.ContentEncoding.Contains("gzip"));
        Assert.Equal(compressed, (await answer.Content.ReadAsByteArrayAsync()).Length < 1000);
    }
}

using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Routing;

namespace Tests;

public class RouteTests
{
    // Two actions of one route build and start: only a request to it fails.
    [Fact]
    public async Task No_route_is_taken_twice()
    {
        await using var host = await GatewayHost.Start();
        var routes = host.Endpoints.OfType<RouteEndpoint>()
            .SelectMany(e => (e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["*"])
                .Select(verb => (Route: $"{verb} {Shape(e.RoutePattern.RawText!)}", e.DisplayName)))
            .ToList();
        Assert.True(routes.Count > 100, $"{routes.Count} routes");
        Assert.Contains(routes, r => r.Route == "PUT notifications/{:guid}/read");
        Assert.Empty(routes.GroupBy(r => r.Route).Where(g => g.Count() > 1).Select(g => $"{g.Key}: {string.Join(", ", g.Select(r => r.DisplayName))}"));
    }

    // The names of parameters tell nothing apart, their constraints do.
    private static string Shape(string template) => Regex.Replace(template.Trim('/').ToLowerInvariant(), @"\{(\**)[^{}:?=]+", "{$1");
}

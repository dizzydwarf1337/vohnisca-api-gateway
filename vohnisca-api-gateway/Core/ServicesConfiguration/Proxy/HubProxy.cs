using Yarp.ReverseProxy.Configuration;

namespace vohnisca_api_gateway.Core.ServicesConfiguration.Proxy;

// Real-time hubs are proxied as they are (SignalR negotiate + WebSocket), so the frontend
// still talks only to the gateway. /hubs/session -> the session service, /hubs/user -> the user service.
public static class HubProxy
{
    public static IServiceCollection AddHubProxy(this IServiceCollection services, IConfiguration configuration)
    {
        (string Hub, string Service)[] hubs = [("session", "SessionService"), ("user", "UserService")];

        services.AddReverseProxy().LoadFromMemory(
            hubs.Select(h => new RouteConfig
            {
                RouteId = $"{h.Hub}-hub",
                ClusterId = $"{h.Hub}-service",
                CorsPolicy = "CorsPolicy",
                Match = new RouteMatch { Path = $"/hubs/{h.Hub}/{{**rest}}" },
            }).ToList(),
            hubs.Select(h => new ClusterConfig
            {
                ClusterId = $"{h.Hub}-service",
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    [$"{h.Hub}-service"] = new() { Address = configuration[$"RpcServices:{h.Service}"] ?? throw new Exception($"{h.Service} URI not set") },
                },
            }).ToList());
        return services;
    }
}

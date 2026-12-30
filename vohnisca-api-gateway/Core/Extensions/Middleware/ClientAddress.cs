using Infrastructure.Core.Services;
using Microsoft.AspNetCore.HttpOverrides;

namespace vohnisca_api_gateway.Core.Extensions.Middleware;

// Behind a proxy a request comes from the proxy, and X-Forwarded-For says whose it is. It is read from its end, and only as far
// as our own proxies wrote it: what a client put there itself stands before its own address and is never reached.
public static class ClientAddress
{
    public static void UseClientAddress(this WebApplication app)
    {
        var options = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor, ForwardLimit = null };
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
        foreach (var network in OwnNetworks.All)
            options.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(network.BaseAddress, network.PrefixLength));
        app.UseForwardedHeaders(options);
    }
}

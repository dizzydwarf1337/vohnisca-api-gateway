using System.Net;

namespace Infrastructure.Core.Services;

// The addresses that are never a visitor's from the internet: this machine, the cluster and docker. Our proxies live there.
public static class OwnNetworks
{
    public static readonly IReadOnlyList<IPNetwork> All =
    [
        IPNetwork.Parse("127.0.0.0/8"), IPNetwork.Parse("10.0.0.0/8"), IPNetwork.Parse("172.16.0.0/12"),
        IPNetwork.Parse("192.168.0.0/16"), IPNetwork.Parse("::1/128"), IPNetwork.Parse("fc00::/7"),
    ];

    public static bool Has(IPAddress address)
    {
        var plain = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        return All.Any(network => network.Contains(plain));
    }
}

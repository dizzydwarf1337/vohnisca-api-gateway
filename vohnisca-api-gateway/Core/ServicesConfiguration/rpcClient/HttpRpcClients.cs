using Application.Interfaces.RpcClients;
using Infrastructure.RpcClients;

namespace vohnisca_api_gateway.Core.ServicesConfiguration.rpcClient;

public static class HttpRpcClients
{
    public static IServiceCollection AddHttpRpcClients(this IServiceCollection services)
    {
        services.AddRpcClient<IAuthRpcClient, AuthRpcClient>();
        services.AddRpcClient<IMailRpcClient, MailRpcClient>();
        services.AddRpcClient<IUserRpcClient, UserRpcClient>();
        services.AddRpcClient<ICampaignRpcClient, CampaignRpcClient>();
        services.AddRpcClient<ICharacterRpcClient, CharacterRpcClient>();
        services.AddRpcClient<ISessionRpcClient, SessionRpcClient>();
        services.AddRpcClient<IWorkshopRpcClient, WorkshopRpcClient>();

        return services;
    }

    private static void AddRpcClient<TService, TClient>(this IServiceCollection services) where TService : class where TClient : BaseRpcClient, TService
        => services.AddScoped<TService>(provider =>
        {
            var client = ActivatorUtilities.CreateInstance<TClient>(provider);
            client.Logger = provider.GetRequiredService<ILogger<TClient>>();
            return client;
        });
}

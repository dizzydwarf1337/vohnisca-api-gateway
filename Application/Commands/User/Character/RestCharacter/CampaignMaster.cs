using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Character.RestCharacter;

// The campaign the user asks as the master of, once the campaign service says they are; null otherwise.
public static class CampaignMaster
{
    public static async Task<Guid?> Verified(ICampaignRpcClient? campaigns, Guid? campaignId, Guid? userId, string token)
    {
        if (campaignId is not { } campaign || userId is not { } user || campaigns is null) return null;
        var members = await campaigns.ListMembers(campaign, token);
        return members.IsSuccess && members.Data?.Members.Any(m => m.Role == "master" &&
            Guid.TryParse(m.UserId, out var member) && member == user) == true ? campaign : null;
    }
}

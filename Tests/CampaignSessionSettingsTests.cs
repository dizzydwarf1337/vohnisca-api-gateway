using System.Reflection;
using Application.Commands.User.Campaign.Campaign.SetCampaignSessionSettings;
using Application.Interfaces.RpcClients;

namespace Tests;

public class CampaignSessionSettingsTests
{
    // One setting is sent, the rest are left out: each goes to the campaign service under its own name.
    [Fact]
    public async Task Each_setting_goes_under_its_own_name()
    {
        Dictionary<string, object?> sent = [];
        var client = DispatchProxy.Create<ICampaignRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (method, args) =>
        {
            sent = method!.GetParameters().Zip(args!).ToDictionary(p => p.First.Name!, p => p.Second);
            return Task.FromResult(RpcResult<CampaignResponse>.Failure("Not a member", 403));
        };
        var command = new SetCampaignSessionSettingsCommand { CampaignId = Guid.NewGuid(), RequireSpellComponents = true, HeroicOnFailure = false, ManySlotsATurn = true, Token = "actor" };

        var response = await new SetCampaignSessionSettingsCommandHandler(client).Handle(command, default);

        Assert.Equal(403, response.StatusCode);
        Assert.Equal(command.CampaignId, sent["campaignId"]);
        Assert.Equal((null, true, false, true), (sent["carryingAffectsMovement"], sent["requireSpellComponents"], sent["heroicOnFailure"], sent["manySlotsATurn"]));
    }
}

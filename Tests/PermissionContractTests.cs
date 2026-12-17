using Application.Interfaces.RpcClients;

namespace Tests;

// Stage 09 (09-contract.md §5): the whole membership with everyone's permissions is the session service's;
// a browser reaches only its own set and, for the creator, the co-masters'.
public class PermissionContractTests
{
    [Fact]
    public void The_gateway_cannot_ask_for_the_membership_snapshot()
    {
        Assert.Null(typeof(ICampaignRpcClient).GetMethod("GetMembershipSnapshot"));
        Assert.NotNull(typeof(ICampaignRpcClient).GetMethod(nameof(ICampaignRpcClient.GetMyPermissions)));
    }

    [Fact]
    public void The_public_member_carries_no_permissions()
    {
        Assert.DoesNotContain(typeof(MemberData).GetProperties(), p => p.Name.Contains("Permission"));
    }
}

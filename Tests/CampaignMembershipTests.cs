using System.Reflection;
using Application.Commands.User.Campaign.Characters;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;

namespace Tests;

public class CampaignMembershipTests
{
    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var client = DispatchProxy.Create<T, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = call;
        return client;
    }

    [Theory]
    [InlineData(false, "owner", 403)]
    [InlineData(true, "write", 403)]
    [InlineData(true, "owner", 200)]
    public async Task Only_participating_owner_can_forward_a_request(bool participates, string access, int expected)
    {
        var join = new JoinCampaignCommand
        {
            CampaignId = Guid.NewGuid(),
            CharacterId = Guid.NewGuid(),
            Token = "actor",
            OperationId = Guid.NewGuid(),
            ExpectedEpoch = 2
        };
        var campaigns = Proxy<ICampaignRpcClient>((method, args) =>
        {
            Assert.Equal("RequirePlayerParticipation", method!.Name);
            Assert.Equal(new object[] { join.CampaignId, "actor" }, args);
            return Task.FromResult(participates ? RpcResult<DefaultRpcResponse>.Success(new())
                : RpcResult<DefaultRpcResponse>.Failure("Not a player", 403));
        });
        var calls = 0;
        var characters = Proxy<ICharacterRpcClient>((method, args) =>
        {
            Assert.True(participates);
            if (method!.Name == "GetCharacterById")
            {
                Assert.Equal(new object?[] { join.CharacterId, "actor", null }, args);
                var sheet = JsonConvert.DeserializeObject<CharacterSheetData>(JsonConvert.SerializeObject(new { access }))!;
                return Task.FromResult(RpcResult<CharacterSheetData>.Success(sheet));
            }
            Assert.Equal("RequestCharacterCampaignMembership", method.Name);
            Assert.Equal(new object[] { join.CharacterId, join.CampaignId, join.OperationId, 2, "actor" }, args);
            calls++;
            return Task.FromResult(RpcResult<CharacterCampaignMembership>.Success(
                new(join.CampaignId, "asking", 3, join.OperationId, null, null, null, null)));
        });
        var handler = new PlayerParticipationHandlers(campaigns, characters);
        for (var i = 0; i < 2; i++)
        {
            var response = await handler.Handle(join, default);
            Assert.Equal(expected, response.StatusCode);
            if (response.IsSuccess) Assert.Equal(join.OperationId, response.Value.RequestId);
        }
        Assert.Equal(expected == 200 ? 2 : 0, calls);
    }

    [Theory]
    [InlineData(CampaignCharacterAction.RejectCampaignCharacter)]
    [InlineData(CampaignCharacterAction.AdmitCampaignCharacter)]
    [InlineData(CampaignCharacterAction.ReleaseCampaignCharacter)]
    public async Task Decision_keeps_client_generation_and_propagates_conflict(CampaignCharacterAction action)
    {
        var request = new CampaignCharacterCommand
        {
            Action = action,
            CampaignId = Guid.NewGuid(),
            CharacterId = Guid.NewGuid(),
            Token = "gm",
            OperationId = Guid.NewGuid(),
            ExpectedEpoch = 5,
            SourceRequestId = action == CampaignCharacterAction.ReleaseCampaignCharacter ? null : Guid.NewGuid()
        };
        var campaigns = Proxy<ICampaignRpcClient>((method, args) =>
        {
            Assert.Equal("CampaignCharacterAction", method!.Name);
            Assert.Equal(new object?[] { action.ToString(), request.CampaignId, request.CharacterId, "gm",
                request.OperationId, 5, request.SourceRequestId }, args);
            return Task.FromResult(RpcResult<CampaignCharacterResponse>.Failure("Stale request", 409));
        });
        var result = await new CampaignCharacterCommandHandlers(campaigns).Handle(request, default);
        Assert.Equal(409, result.StatusCode);
    }
}

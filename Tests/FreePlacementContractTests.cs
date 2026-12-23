using System.Text.Json;
using Application.Commands.User.Session.SetSceneFreePlacement;
using Application.Commands.User.Session.UpdateSceneToken;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// Free placement (15-stages-10-11-contract): the GM's scene setting and token flag go to the session service as sent;
// the view's freePlacement and a token's corpse reach the frontend, and an older reply without them reads false.
public class FreePlacementContractTests
{
    [Fact]
    public async Task The_scene_setting_and_the_token_flag_go_as_sent()
    {
        var sessionId = Guid.NewGuid();
        var (method, sent, _, _) = await Sent(client => client.SetSceneFreePlacement(
            new SetSceneFreePlacementCommand { SessionId = sessionId, FreePlacement = true, Token = "verified-token" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Equal("SetSceneFreePlacement", method);
        Assert.Equal((sessionId, true), (sent.GetProperty("sessionId").GetGuid(), sent.GetProperty("freePlacement").GetBoolean()));
        Assert.False(sent.TryGetProperty("token", out _));

        var update = new UpdateSceneTokenCommand { SessionId = sessionId, TokenId = Guid.NewGuid(), FreePlacement = false, Token = "verified-token" };
        var (_, token, _, _) = await Sent(client => client.UpdateSceneToken(update, "verified-token"), new { Scene = (object?)null });
        Assert.False(token.GetProperty("freePlacement").GetBoolean());
    }

    [Fact]
    public void Free_placement_and_corpses_reach_the_frontend()
    {
        var token = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Ogre","freePlacement":true,"corpse":true}""");
        Assert.True(token.GetProperty("freePlacement").GetBoolean());
        Assert.True(token.GetProperty("corpse").GetBoolean());
        var old = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Ogre"}""");
        Assert.False(old.GetProperty("freePlacement").GetBoolean() || old.GetProperty("corpse").GetBoolean());

        var scene = Relayed<SceneData>("""
            {"name":"Cave","imageUrl":"","cols":10,"rows":10,"startCol":0,"startRow":0,"fog":false,"revealed":[],"tokens":[],
             "areas":[],"terrain":[],"walls":[],"freePlacement":true}
            """);
        Assert.True(scene.GetProperty("freePlacement").GetBoolean());
        Assert.Equal(JsonValueKind.False, Relayed<SceneData>("""
            {"name":"Cave","imageUrl":"","cols":10,"rows":10,"startCol":0,"startRow":0,"fog":false,"revealed":[],"tokens":[],
             "areas":[],"terrain":[],"walls":[]}
            """).GetProperty("freePlacement").ValueKind);
    }
}

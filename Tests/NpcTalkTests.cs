namespace Tests;

// A hero's reply to an NPC: the bonus of its check is the sheet's, and is asked for only when there is a check.
public class NpcTalkTests
{
    private const string Dialogue = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Hero = "11111111-1111-4111-8111-111111111111", Node = "22222222-2222-4222-8222-222222222222",
        Plain = "33333333-3333-4333-8333-333333333333", Checked = "44444444-4444-4444-8444-444444444444";

    private static async Task<GatewayHost> Host()
    {
        var host = await GatewayHost.Start();
        host.Answer("GetNpcTalk", $$"""
            {"talk":{"nodeId":"{{Node}}","replies":[{"id":"{{Plain}}","skill":null},{"id":"{{Checked}}","skill":"Persuasion"}] } }
            """);
        host.Answer("SayNpcReply", """{"talk":{"nodeId":null}}""");
        host.AnswerData("GetCheckBonus", """{"bonus":5,"proficient":true}""");
        return host;
    }

    private static Task<(int Status, string Text, System.Text.Json.JsonElement Body)> Say(GatewayHost host, string reply)
        => host.Send(HttpMethod.Post, $"/npc-dialogues/{Dialogue}/talk/replies", new { characterId = Hero, nodeId = Node, replyId = reply, bonus = 40 });

    [Fact]
    public async Task A_check_takes_the_bonus_of_the_sheet_whatever_the_client_sends()
    {
        await using var host = await Host();
        Assert.Equal(200, (await Say(host, Checked)).Status);
        Assert.Equal(("Persuasion", Hero), ((string?)host.Given("GetCheckBonus")!["skill"], (string?)host.Given("GetCheckBonus")!["characterId"]));
        Assert.Equal((5, Checked), ((int)host.Given("SayNpcReply")!["bonus"]!, (string?)host.Given("SayNpcReply")!["replyId"]));
    }

    [Fact]
    public async Task A_reply_with_no_check_goes_without_a_bonus()
    {
        await using var host = await Host();
        Assert.Equal(200, (await Say(host, Plain)).Status);
        Assert.Null(host.Given("SayNpcReply")!["bonus"]);
        Assert.DoesNotContain(host.Asked, a => a.Method == "GetCheckBonus");
    }

    [Fact]
    public async Task Without_the_sheet_nothing_is_said()
    {
        await using var host = await Host();
        host.Refused["GetCheckBonus"] = """{"code":-32004,"message":"Character not found"}""";
        Assert.InRange((await Say(host, Checked)).Status, 400, 499);
        Assert.DoesNotContain(host.Asked, a => a.Method == "SayNpcReply");
    }
}

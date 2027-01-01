namespace Tests;

// The hero of a player who isn't there: its player lets the master play it, the master puts it on the table and takes it off.
public class AbsentHeroContractTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid Hero = Guid.Parse("22222222-2222-4222-8222-222222222222");
    private static readonly string Allow = $"/campaigns/{Id}/characters/{Hero}/master-may-play";
    private static readonly string Place = $"/sessions/{Id}/heroes";

    private static string Character(string more = "")
        => $$"""{"campaignId":"{{Id}}","characterId":"{{Hero}}","userId":"{{Id}}","name":"Mira","level":3,"status":"member","grantPending":false{{more}}}""";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task What_the_player_says_goes_to_the_campaign_and_back(bool allowed)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SetMasterMayPlay", $$"""{"character":{{Character($",\"masterMayPlay\":{(allowed ? "true" : "false")}")}}}""");

        var (status, text, body) = await host.Send(HttpMethod.Put, Allow, new { allowed });

        Assert.True(status == 200, text);
        var given = host.Given("SetMasterMayPlay")!;
        Assert.Equal((Id, Hero, allowed), ((Guid)given["campaignId"]!, (Guid)given["characterId"]!, (bool)given["allowed"]!));
        var character = body.GetProperty("value");
        Assert.Equal((Hero, allowed), (character.GetProperty("characterId").GetGuid(), character.GetProperty("masterMayPlay").GetBoolean()));
    }

    // An empty body isn't a player taking the word back.
    [Fact]
    public async Task Without_an_answer_nothing_goes_to_the_campaign()
    {
        await using var host = await GatewayHost.Start();

        var (status, _, _) = await host.Send(HttpMethod.Put, Allow, new { });

        Assert.Equal((400, null), (status, host.Given("SetMasterMayPlay")));
    }

    [Fact]
    public async Task The_list_says_whom_the_master_may_play()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListCampaignCharacters", $$"""{"characters":[{{Character(",\"masterMayPlay\":true")}},{{Character()}}]}""");

        var listed = (await host.Get($"/campaigns/{Id}/characters")).EnumerateArray().Select(c => c.GetProperty("masterMayPlay").GetBoolean());

        Assert.Equal([true, false], listed);
    }

    [Fact]
    public async Task The_master_places_a_hero_and_the_table_says_who_did()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("PlaceHero", $$"""{"Status":"live","Players":[{"UserId":"{{Id}}","Username":"ann","Ready":true,"PlacedByGm":true},{"UserId":"{{Hero}}","Username":"bob","Ready":true}]}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, Place, new { characterId = Hero });

        Assert.True(status == 200, text);
        var given = host.Given("PlaceHero")!;
        Assert.Equal((Id, Hero), ((Guid)given["sessionId"]!, (Guid)given["characterId"]!));
        Assert.Equal([("ann", true), ("bob", false)], body.GetProperty("value").GetProperty("players").EnumerateArray()
            .Select(p => (p.GetProperty("username").GetString()!, p.GetProperty("placedByGm").GetBoolean())));
    }

    [Theory]
    [InlineData("hero.not-approved", 404)]
    [InlineData("hero.not-allowed", 403)]
    [InlineData("hero.player-at-table", 409)]
    public async Task A_refusal_to_place_keeps_its_code_and_status(string code, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("PlaceHero", $$"""{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":{{status}},"ErrorCode":"{{code}}"}""");

        var (given, _, body) = await host.Send(HttpMethod.Post, Place, new { characterId = Hero });

        Assert.Equal((status, code, "No"), (given, body.GetProperty("errorCode").GetString(), body.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task Whoever_isnt_its_player_is_refused_as_the_campaign_says()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["SetMasterMayPlay"] = """{"code":-32002,"message":"Forbidden","data":{"errorCode":"common.forbidden"}}""";

        var (status, _, body) = await host.Send(HttpMethod.Put, Allow, new { allowed = true });

        Assert.Equal((403, "common.forbidden", "Forbidden"), (status, body.GetProperty("errorCode").GetString(), body.GetProperty("error").GetString()));
    }
}

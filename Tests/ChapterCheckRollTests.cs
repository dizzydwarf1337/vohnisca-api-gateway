namespace Tests;

// A check rolled from a chapter's text: the bonus is the sheet's, asked for as a skill or as an ability, and only for a hero.
public class ChapterCheckRollTests
{
    private const string Campaign = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Hero = "11111111-1111-4111-8111-111111111111",
        Chapter = "22222222-2222-4222-8222-222222222222";

    private static async Task<GatewayHost> Host()
    {
        var host = await GatewayHost.Start();
        host.Answer("RollChapterCheck", """{"roll":12,"bonus":5,"total":17}""");
        host.AnswerData("GetCheckBonus", """{"bonus":5,"proficient":true}""");
        return host;
    }

    private static Task<(int Status, string Text, System.Text.Json.JsonElement Body)> Roll(GatewayHost host, object body)
        => host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/check-rolls", body);

    [Fact]
    public async Task A_skill_takes_the_bonus_of_the_sheet_whatever_the_client_sends()
    {
        await using var host = await Host();
        var (status, _, body) = await Roll(host, new { check = "Perception", characterId = Hero, chapterId = Chapter, bonus = 40 });
        Assert.Equal(200, status);
        Assert.Equal(17, body.GetProperty("value").GetProperty("total").GetInt32());
        var asked = host.Given("GetCheckBonus")!;
        Assert.Equal(("Perception", Hero), ((string?)asked["skill"], (string?)asked["characterId"]));
        Assert.Null(asked["ability"]);
        var rolled = host.Given("RollChapterCheck")!;
        Assert.Equal((5, Campaign, "Perception", Hero, Chapter),
            ((int)rolled["bonus"]!, (string?)rolled["campaignId"], (string?)rolled["check"], (string?)rolled["characterId"], (string?)rolled["chapterId"]));
    }

    [Theory]
    [InlineData("Strength")]
    [InlineData("Dexterity")]
    [InlineData("Constitution")]
    [InlineData("Intelligence")]
    [InlineData("Wisdom")]
    [InlineData("Charisma")]
    public async Task An_ability_is_asked_for_as_an_ability(string ability)
    {
        await using var host = await Host();
        Assert.Equal(200, (await Roll(host, new { check = ability, characterId = Hero })).Status);
        var asked = host.Given("GetCheckBonus")!;
        Assert.Equal(ability, (string?)asked["ability"]);
        Assert.Null(asked["skill"]);
        Assert.Equal(5, (int)host.Given("RollChapterCheck")!["bonus"]!);
    }

    [Fact]
    public async Task Without_a_hero_no_sheet_is_asked_and_no_bonus_goes()
    {
        await using var host = await Host();
        Assert.Equal(200, (await Roll(host, new { check = "Arcana", bonus = 40 })).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method == "GetCheckBonus");
        var rolled = host.Given("RollChapterCheck")!;
        Assert.Null(rolled["bonus"]);
        Assert.Null(rolled["characterId"]);
        Assert.Null(rolled["chapterId"]);
    }

    [Fact]
    public async Task Without_the_sheet_nothing_is_rolled()
    {
        await using var host = await Host();
        host.Answer("GetCheckBonus", """{"IsSuccess":false,"Data":null,"Error":"Character not found","StatusCode":0,"ErrorCode":"character.not-found"}""");
        Assert.Equal(404, (await Roll(host, new { check = "Stealth", characterId = Hero })).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method == "RollChapterCheck");
    }

    [Fact]
    public async Task A_hero_the_campaign_has_not_admitted_rolls_nothing_and_says_why()
    {
        await using var host = await Host();
        host.Refused["RollChapterCheck"] = """{"code":-32002,"message":"The character is not in the campaign","data":{"errorCode":"character.not-in-campaign"}}""";
        var (status, _, body) = await Roll(host, new { check = "Stealth", characterId = Hero });
        Assert.NotEqual(200, status);
        Assert.Equal("character.not-in-campaign", body.GetProperty("errorCode").GetString());
    }
}

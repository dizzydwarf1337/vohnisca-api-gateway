namespace Tests;

public class BackgroundContractTests
{
    [Fact]
    public async Task The_list_of_backgrounds_brings_what_each_of_them_gives()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListBackgrounds", """
            {"Total":1,"Page":1,"PageSize":100,"HasNextPage":false,"PagesCount":1,"Items":[
             {"Id":"70a2ccc2-1013-4d2c-8b69-2782f0ade337","Name":"Sage","Source":"SRD 5.2","CatalogKey":"background.sage",
              "AbilityScoreOptions":["Intelligence","Wisdom"],"SkillProficiencies":["Arcana"]}]}
            """);

        var sage = (await host.Get("/backgrounds")).GetProperty("items")[0];

        Assert.Equal("""["Intelligence","Wisdom"]""", sage.GetProperty("abilityScoreOptions").GetRawText());
        Assert.Equal("""["Arcana"]""", sage.GetProperty("skillProficiencies").GetRawText());
    }
}

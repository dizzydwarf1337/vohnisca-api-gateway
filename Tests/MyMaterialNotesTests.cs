namespace Tests;

// Everything a member wrote for themselves in a campaign: the campaign service decides what of it they may still open.
public class MyMaterialNotesTests
{
    [Fact]
    public async Task The_list_of_a_campaign_is_the_campaign_services_notes()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListMyMaterialNotes", """
            {"notes":[{"cardId":null,"chapterId":"c","kind":"chapter","title":"Inn","catalogKey":null,"text":"Ask the cook","updatedAt":"2026-12-31T10:00:00Z"}]}
            """);
        var campaign = Guid.NewGuid();

        var notes = await host.Get($"/campaigns/{campaign}/my-notes");

        Assert.Equal(("chapter", "Ask the cook"), (notes[0].GetProperty("kind").GetString(), notes[0].GetProperty("text").GetString()));
        Assert.Equal(campaign.ToString(), (string?)host.Given("ListMyMaterialNotes")!["campaignId"]);
    }
}

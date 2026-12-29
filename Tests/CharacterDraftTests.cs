namespace Tests;

public class CharacterDraftTests
{
    private const string Id = "8a1f3c52-6d0e-4b7a-9c21-5e4f7a8b9c0d";
    private const string Text = "{\"b\":1,  \"a\":\"Лия\"}";

    [Fact]
    public async Task Drafts_come_and_go_as_the_client_wrote_them()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListCharacterDrafts", System.Text.Json.JsonSerializer.Serialize(new[] { new { Id, Data = Text } }));
        host.AnswerData("SaveCharacterDraft", "{}");
        host.AnswerData("DeleteCharacterDraft", "{}");

        var draft = (await host.Get("/characters/drafts"))[0];
        Assert.Equal((Id, Text), (draft.GetProperty("id").GetString(), draft.GetProperty("data").GetString()));

        Assert.Equal(200, (await host.Send(HttpMethod.Put, $"/characters/drafts/{Id}", new { data = Text, draftId = Guid.NewGuid() })).Status);
        var saved = host.Given("SaveCharacterDraft")!;
        Assert.Equal((Id, Text), ((string?)saved["draftId"], (string?)saved["data"]));

        Assert.Equal(200, (await host.Send(HttpMethod.Delete, $"/characters/drafts/{Id}")).Status);
        Assert.Equal(Id, (string?)host.Given("DeleteCharacterDraft")!["draftId"]);
    }

    [Fact]
    public async Task A_refused_draft_keeps_the_services_reason()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SaveCharacterDraft", """{"IsSuccess":false,"Data":null,"Error":"Too many","StatusCode":400,"ErrorCode":"character-draft.too-many","Args":{"max":20}}""");
        var refused = await host.Send(HttpMethod.Put, $"/characters/drafts/{Id}", new { data = Text });
        Assert.Equal((400, "character-draft.too-many", 20), (refused.Status, refused.Body.GetProperty("errorCode").GetString(), refused.Body.GetProperty("args").GetProperty("max").GetInt32()));
    }
}

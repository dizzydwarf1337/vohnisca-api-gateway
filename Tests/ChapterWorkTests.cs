using System.Text.Json;

namespace Tests;

// A chapter as a working place, over HTTP: what is asked of the campaign service and what the browser gets back.
public class ChapterWorkTests
{
    private const string Id = "019b0000-0000-7000-8000-000000000001";
    private const string Other = "019b0000-0000-7000-8000-000000000002";
    private static readonly string Card = $$$"""{"card":{"id":"{{{Id}}}","kind":"npc","title":"Gleb","isDraft":true}}""";

    // The campaign service's answer to a field it does not take.
    private static string WrongField(string field) => $$$"""{"code":-32602,"message":"No","data":{"errorCode":"validation.failed","fieldErrors":[{"field":"{{{field}}}","code":"validation.required","text":"No"}]}}""";

    private static JsonElement Json(string text) => JsonSerializer.Deserialize<JsonElement>(text);

    [Fact]
    public async Task A_chapter_is_saved_with_its_revision_and_lock_only_when_the_client_names_them()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("UpdateChapter", $$$"""{"chapter":{"id":"{{{Id}}}","title":"T","revision":8}}""");

        var (status, text, body) = await host.Send(HttpMethod.Put, $"/chapters/{Id}", new { title = "T", content = "c", expectedRevision = 7, lockToken = Other });
        Assert.True(status == 200, $"{status} {text}");
        Assert.Equal(8, body.GetProperty("value").GetProperty("revision").GetInt32());
        Assert.Equal((7, Other), ((int)host.Given("UpdateChapter")!["expectedRevision"]!, (string?)host.Given("UpdateChapter")!["lockToken"]));

        await host.Send(HttpMethod.Put, $"/chapters/{Id}", new { title = "T", content = "c" });
        Assert.False(host.Given("UpdateChapter")!.ContainsKey("expectedRevision"));
        Assert.False(host.Given("UpdateChapter")!.ContainsKey("lockToken"));
    }

    [Fact]
    public async Task A_busy_chapter_is_a_conflict_that_names_the_writer()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["UpdateChapter"] = """{"code":-32009,"message":"Busy","data":{"errorCode":"chapter.locked","args":{"name":"Mira"}}}""";

        var (status, _, body) = await host.Send(HttpMethod.Put, $"/chapters/{Id}", new { title = "T", content = "c" });

        Assert.Equal((409, "chapter.locked", "Mira"), (status, body.GetProperty("errorCode").GetString(), body.GetProperty("args").GetProperty("name").GetString()));
    }

    [Fact]
    public async Task A_lock_is_taken_and_released_by_its_token()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("AcquireChapterLock", $$$"""{"held":true,"token":"{{{Other}}}","holder":null,"sameUser":true}""");
        host.Answer("ReleaseChapterLock", """{"isSuccess":true}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/chapters/{Id}/lock", new { });
        Assert.True(status == 200, $"{status} {text}");
        Assert.Equal(Other, body.GetProperty("value").GetProperty("token").GetString());
        Assert.False(host.Given("AcquireChapterLock")!.ContainsKey("token"));

        await host.Send(HttpMethod.Post, $"/chapters/{Id}/lock", new { token = Other, takeOver = true });
        var given = host.Given("AcquireChapterLock")!;
        Assert.Equal((Id, Other, true), ((string?)given["chapterId"], (string?)given["token"], (bool)given["takeOver"]!));

        Assert.Equal(200, (await host.Send(HttpMethod.Delete, $"/chapters/{Id}/lock?token={Other}")).Status);
        Assert.Equal(Other, (string?)host.Given("ReleaseChapterLock")!["token"]);
        Assert.Equal(400, (await host.Send(HttpMethod.Delete, $"/chapters/{Id}/lock")).Status);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("?withCards=true", true)]
    public async Task A_deleted_chapter_answers_with_what_went_and_what_stayed(string query, bool withCards)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("DeleteChapter", $$$"""{"deletedChapters":2,"deletedCards":1,"keptCards":[{"id":"{{{Id}}}","title":"Chest","reason":{"code":"card.requests-pending","text":"x"}}]}""");

        var (status, text, body) = await host.Send(HttpMethod.Delete, $"/chapters/{Id}{query}");

        Assert.True(status == 200, $"{status} {text}");
        Assert.Equal(withCards, (bool)host.Given("DeleteChapter")!["withCards"]!);
        Assert.Equal("card.requests-pending", body.GetProperty("value").GetProperty("keptCards")[0].GetProperty("reason").GetProperty("code").GetString());
    }

    [Fact]
    public async Task The_materials_and_the_trash_pass_through()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetChapterMaterials", """{"own":[{"title":"Gleb"}],"mentioned":[],"subchapters":[]}""");
        host.Answer("ListTrash", """{"items":[{"title":"Part","kind":"chapter"}]}""");
        host.Answer("RestoreFromTrash", """{"isSuccess":true}""");

        Assert.Equal("Gleb", (await host.Get($"/chapters/{Id}/materials")).GetProperty("own")[0].GetProperty("title").GetString());
        Assert.Equal("Part", (await host.Get($"/campaigns/{Id}/trash")).GetProperty("items")[0].GetProperty("title").GetString());
        Assert.Equal(200, (await host.Send(HttpMethod.Post, $"/campaigns/{Id}/trash/{Other}/restore")).Status);
        Assert.Equal((Id, Other), ((string?)host.Given("RestoreFromTrash")!["campaignId"], (string?)host.Given("RestoreFromTrash")!["deletionId"]));
    }

    [Fact]
    public async Task A_draft_is_created_without_a_source_and_gets_one_later()
    {
        await using var host = await GatewayHost.Start();
        foreach (var method in new[] { "CreateNpcCard", "CreateItemCard", "SetCardSource" }) host.Answer(method, Card);

        foreach (var kind in new[] { "Npc", "Item" })
        {
            var (status, text, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Id}/{kind.ToLowerInvariant()}-cards", new { title = "Gleb" });
            Assert.True(status == 200, $"{status} {text}");
            Assert.True(body.GetProperty("value").GetProperty("isDraft").GetBoolean());
            Assert.False(host.Given($"Create{kind}Card")!.ContainsKey("refId"));
        }
        Assert.Equal(200, (await host.Send(HttpMethod.Put, $"/campaign-cards/{Id}/source", new { refId = Other })).Status);
        Assert.Equal((Id, Other), ((string?)host.Given("SetCardSource")!["cardId"], (string?)host.Given("SetCardSource")!["refId"]));

        var asked = host.Asked.Count;
        Assert.Equal(400, (await host.Send(HttpMethod.Put, $"/campaign-cards/{Id}/source", new { })).Status);
        Assert.Equal(asked, host.Asked.Count);

        // Neither a name nor a source: the campaign service's rule, and its refusal.
        host.Refused["CreateItemCard"] = WrongField("title");
        var (refused, _, said) = await host.Send(HttpMethod.Post, $"/campaigns/{Id}/item-cards", new { });
        Assert.Equal((422, "validation.failed", "title"), (refused, said.GetProperty("errorCode").GetString(), said.GetProperty("fieldErrors")[0].GetProperty("field").GetString()));
        Assert.False(host.Given("CreateItemCard")!.ContainsKey("title"));
        Assert.False(host.Given("CreateItemCard")!.ContainsKey("refId"));
    }

    [Theory]
    [InlineData("""{"title":"Road"}""", null)]
    [InlineData("""{"title":"Road","mapId":"019b0000-0000-7000-8000-000000000002","levelId":"level-1"}""", null)]
    [InlineData("""{"title":"Road","mapId":"019b0000-0000-7000-8000-000000000002"}""", "levelId")]
    [InlineData("""{"title":"Road","levelId":"level-1"}""", "mapId")]
    public async Task A_scene_has_a_map_and_its_level_or_neither(string given, string? missing)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("CreateSceneCard", Card);
        if (missing is not null) host.Refused["CreateSceneCard"] = WrongField(missing);

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Id}/scene-cards", Json(given));

        // The pair is the campaign service's rule: it is asked with what was given, no more, and its refusal comes back.
        foreach (var field in new[] { "mapId", "levelId" })
            Assert.Equal(given.Contains(field), host.Given("CreateSceneCard")!.ContainsKey(field));
        Assert.True(status == (missing is null ? 200 : 422), $"{status} {text}");
        if (missing is not null) Assert.Equal(missing, body.GetProperty("fieldErrors")[0].GetProperty("field").GetString());
    }
}

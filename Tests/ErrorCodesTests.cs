using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Behaviors;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Tests;

// The code of a refusal, its args and the fields it names, from a service's reply to the browser's JSON.
public class ErrorCodesTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private const string Key = "22222222-2222-4222-8222-222222222222";

    // Everything a relay could spoil: a nested message, a list, a string that looks like a date, names in their own case.
    private const string Args = """
        {"target":{"name":"Orc 2","catalogKey":"npc.orc","nameNumber":2},"feet":45,"half":2.50,"since":"2026-12-25T18:00:00.000+03:00",
         "reason":{"code":"item.broken","args":{"by":[{"term":"damageType.fire"},"Лира"]},"text":"It is broken"},"Kept_Case":null}
        """;

    private static void Same(string expected, JsonElement actual)
        => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual.GetRawText())), actual.GetRawText());

    private static string Envelope(string error, int status, string more = "")
        => $$"""{"IsSuccess":false,"Data":null,"Error":{{JsonSerializer.Serialize(error)}},"StatusCode":{{status}}{{more}}}""";

    private static string? Code(JsonElement body) => body.GetProperty("errorCode").GetString();

    [Fact]
    public async Task A_dotnet_services_code_and_args_reach_the_browser_as_they_were()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetSession", Envelope("Orc 2 is out of range", 422, $$""","ErrorCode":"table.too-far","Args":{{Args}},"FieldErrors":null"""));

        var (status, _, body) = await host.Send(HttpMethod.Get, $"/sessions/{Id}");

        Assert.Equal((422, "Orc 2 is out of range", "table.too-far"), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.Equal((false, 422), (body.GetProperty("isSuccess").GetBoolean(), body.GetProperty("statusCode").GetInt32()));
        Same(Args, body.GetProperty("args"));
        Assert.Contains("2026-12-25T18:00:00.000+03:00", body.GetProperty("args").GetRawText().Replace("\\u002B", "+"));
        Assert.Contains("2.50", body.GetProperty("args").GetRawText());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("fieldErrors").ValueKind);
    }

    [Fact]
    public async Task A_commands_and_a_builders_refusals_keep_the_code_too()
    {
        await using var host = await GatewayHost.Start();
        var refusal = Envelope("No", 400, $$""","ErrorCode":"a.b","Args":{{Args}}""");
        host.Answer("DeleteSpell", refusal);
        host.Answer("GetClassById", refusal);
        host.Answer("SendFriendRequest", refusal);

        foreach (var (method, path, body) in new (HttpMethod, string, object?)[]
                 { (HttpMethod.Delete, $"/spells/{Id}", null), (HttpMethod.Get, $"/workshop/classes/{Id}", null), (HttpMethod.Post, "/friend-requests/send", new { userName = "a" }) })
        {
            var answer = await host.Send(method, path, body);
            Assert.Equal((400, "No", "a.b"), (answer.Status, answer.Body.GetProperty("error").GetString(), Code(answer.Body)));
            Same(Args, answer.Body.GetProperty("args"));
        }
    }

    [Fact]
    public async Task A_dotnet_services_field_errors_come_through_and_its_text_stays()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetSession", Envelope("Name is required; Too long", 422, """
            ,"ErrorCode":"validation.failed","FieldErrors":[{"Field":"levels[2].features[0].name","Code":"validation.too-long","Args":{"max":100},"Text":"Too long"},
             {"Field":"name","Code":null,"Args":null,"Text":"Name is required"}]
            """));

        var body = (await host.Send(HttpMethod.Get, $"/sessions/{Id}")).Body;

        Assert.Equal("Name is required; Too long", body.GetProperty("error").GetString());
        Same("""
            [{"field":"levels[2].features[0].name","code":"validation.too-long","args":{"max":100},"text":"Too long"},
             {"field":"name","code":null,"args":null,"text":"Name is required"}]
            """, body.GetProperty("fieldErrors"));
    }

    [Fact]
    public async Task Laravels_code_and_args_come_from_the_errors_data()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCampaign"] = """{"code":-32001,"message":"plan.version_conflict: The plan changed; reload it","data":{"errorCode":"plan.version_conflict","args":""" + Args + "}}";

        var (status, _, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Id}");

        Assert.Equal((409, "plan.version_conflict: The plan changed; reload it", "plan.version_conflict"), (status, body.GetProperty("error").GetString(), Code(body)));
        Same(Args, body.GetProperty("args"));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("fieldErrors").ValueKind);
    }

    // A deal and a transfer are asked for later, and a quote is no refusal: the reason is in the data of a successful answer.
    [Fact]
    public async Task Why_a_deal_a_transfer_and_a_sale_were_refused_reaches_the_browser_with_the_data()
    {
        // No string that looks like a date: in the data of an answer (unlike in a refusal) the client reads one as a date. No arg is one.
        const string reason = """
            {"code":"shop.not-enough-to-sell","text":"Not enough coin to cover the cost","args":{"item":{"name":"Стрелы","catalogKey":"item.arrows"},"needed":45,"half":2.5,
             "reason":{"code":"item.broken","args":{"by":[{"term":"damageType.fire"},"Лира"]},"text":"It is broken"},"Kept_Case":null}}
            """;
        const string own = """{"id":"33333333-3333-4333-8333-333333333333","status":"failed","error":"Not enough coin to cover the cost","errorData":""" + reason + "}";
        const string old = """{"id":"33333333-3333-4333-8333-333333333333","status":"failed","error":"In the master's words"}""";
        await using var host = await GatewayHost.Start();
        host.Answer("GetShopPurchase", $$"""{"shopPurchase":{{own}}}""");
        host.Answer("ListStashDeposits", $$"""{"stashDeposits":[{{own}},{{old}}]}""");
        host.AnswerData("GetCharacterById", $$"""
            {"id":"{{Id}}","access":"owner","campaign":{"campaignId":"{{Id}}"},"campaignMemberships":[{"campaignId":"{{Id}}","status":"member"}],"items":[{"itemId":"{{Id}}"}]}
            """);
        host.Answer("GetCampaignCard", $$"""{"card":{"id":"{{Id}}","campaignId":"{{Id}}"} }""");
        host.Answer("GetShopSaleQuote", $$"""{"saleQuote":{"basePrice":null,"price":null,"packSize":1,"priceSource":null,"unavailableReason":"No price","unavailableReasonData":{{reason}} } }""");

        var deal = await host.Get($"/shop-purchases/{Id}");
        var transfers = await host.Get($"/stashes/{Id}/deposits");
        var quote = await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Id}/sale-quote", new { characterId = Id, itemRefId = Id });

        Assert.Equal("Not enough coin to cover the cost", deal.GetProperty("error").GetString());
        Same(reason, deal.GetProperty("errorData"));
        Same(reason, transfers[0].GetProperty("errorData"));
        // The master's own words, and what an older service answers, have none.
        Assert.Equal(("In the master's words", JsonValueKind.Null), (transfers[1].GetProperty("error").GetString(), transfers[1].GetProperty("errorData").ValueKind));
        Assert.Equal((200, "No price"), (quote.Status, quote.Body.GetProperty("value").GetProperty("unavailableReason").GetString()));
        Same(reason, quote.Body.GetProperty("value").GetProperty("unavailableReasonData"));
    }

    // A level that can't be tried is no refusal either: the window shows why beside what it could work out.
    [Fact]
    public async Task Why_a_level_cannot_be_previewed_reaches_the_browser_with_the_data()
    {
        const string reason = """{"code":"level-up.choices-missing","text":"Choose a feat","args":{"class":{"name":"Fighter","catalogKey":"class.fighter"},"missing":["feat",{"term":"ability.strength"}]}}""";
        const string change = """{"before":3,"after":4}""";
        static string Preview(string more) => $$"""
            {"className":"Fighter","classLevel":{{change}},"hitPoints":{{change}},"proficiencyBonus":{{change}},"attacksPerAction":{{change}},"weaponMasteries":{{change}},
             "features":[],"spellcasting":[],"resources":[],"error":"Choose a feat","classCatalogKey":"class.fighter"{{more}}}
            """;
        await using var host = await GatewayHost.Start();

        host.AnswerData("GetLevelUpPreview", Preview(",\"errorData\":" + reason));
        var told = (await host.Send(HttpMethod.Post, $"/characters/{Id}/level-up-preview", new { classId = Id })).Body.GetProperty("value");
        host.AnswerData("GetLevelUpPreview", Preview(""));
        var old = (await host.Send(HttpMethod.Post, $"/characters/{Id}/level-up-preview", new { classId = Id })).Body.GetProperty("value");

        Assert.Equal("Choose a feat", told.GetProperty("error").GetString());
        Same(reason, told.GetProperty("errorData"));
        Assert.Equal(("Choose a feat", JsonValueKind.Null), (old.GetProperty("error").GetString(), old.GetProperty("errorData").ValueKind));
    }

    // The level undone is the one the person saw: sent again, it undoes no other.
    [Fact]
    public async Task Undoing_a_level_names_the_character_and_the_level()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UndoLevel", "{}");

        var answer = await host.Send(HttpMethod.Post, $"/characters/{Id}/undo-level", new { level = 4 });

        Assert.Equal(200, answer.Status);
        Assert.Equal((Id.ToString(), 4), (host.Given("UndoLevel")!["characterId"]!.GetValue<string>(), host.Given("UndoLevel")!["level"]!.GetValue<int>()));
    }

    // A command held for Heroic Inspiration is answered 202 and not done.
    [Fact]
    public async Task What_the_table_holds_keeps_its_code_under_202()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetSession", Envelope("Waiting", 202, ",\"ErrorCode\":\"table.waiting-for-inspiration\""));

        var (status, _, body) = await host.Send(HttpMethod.Get, $"/sessions/{Id}");

        Assert.Equal((202, false, "Waiting", "table.waiting-for-inspiration"),
            (status, body.GetProperty("isSuccess").GetBoolean(), body.GetProperty("error").GetString(), Code(body)));
    }

    [Theory]
    // PHP writes no args as an empty list.
    [InlineData("""{"title":["The title is required."],"errorCode":"validation.failed","args":[],"fieldErrors":[{"field":"title","code":"validation.required","args":[],"text":"The title is required."}]}""", "validation.failed", "validation.required")]
    [InlineData("""{"title":["The title is required.","Another"],"status":["Bad"]}""", null, "validation.invalid")]
    public async Task Validation_failed_gives_way_to_the_first_reason(string data, string? code, string fieldCode)
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCampaign"] = """{"code":-32602,"message":"Validation failed","data":""" + data + "}";

        var (status, _, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Id}");

        Assert.Equal((422, "The title is required.", code), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("args").ValueKind);
        var fields = body.GetProperty("fieldErrors").EnumerateArray().ToList();
        Assert.Equal(code is null ? 3 : 1, fields.Count);
        Same($$"""{"field":"title","code":"{{fieldCode}}","args":null,"text":"The title is required."}""", fields[0]);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"at Some.Class in /src/file.cs\"")]
    [InlineData("""{"exception":"Boom","trace":["a"]}""")]
    [InlineData("""{"rows":[{"a":1}]}""")]
    [InlineData("""["a"]""")]
    [InlineData("""{"errorCode":5,"args":"x","fieldErrors":"y"}""")]
    [InlineData("{}")]
    public async Task Data_that_names_no_fields_changes_nothing(string data)
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCampaign"] = """{"code":-32002,"message":"Forbidden","data":""" + data + "}";

        var (status, text, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Id}");

        Assert.Equal((403, "Forbidden", null), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (body.GetProperty("args").ValueKind, body.GetProperty("fieldErrors").ValueKind));
        Assert.DoesNotContain("Boom", text);
    }

    // The service checks the token itself and answers 401: the site has to see it, or it never renews one that has run out.
    [Fact]
    public async Task A_token_the_campaign_service_does_not_believe_is_401()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCampaign"] = """{"code":-32000,"message":"Unauthorized","data":{"errorCode":"common.unauthorized"}}""";

        var (status, _, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Id}");

        Assert.Equal((401, "common.unauthorized"), (status, Code(body)));
    }

    [Fact]
    public async Task An_answer_without_a_code_reads_as_before()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetSession", Envelope("The session is over", 404));
        host.Refused["GetCampaign"] = """{"code":-32003,"message":"Campaign not found"}""";

        foreach (var (path, error) in new[] { ($"/sessions/{Id}", "The session is over"), ($"/campaigns/{Id}", "Campaign not found") })
        {
            var (status, text, _) = await host.Send(HttpMethod.Get, path);
            Assert.Equal(404, status);
            Assert.Equal($$"""{"isSuccess":false,"value":null,"error":"{{error}}","statusCode":404,"errorCode":null,"args":null,"fieldErrors":null}""", text);
        }
    }

    [Fact]
    public async Task A_lost_connection_tells_the_browser_nothing_of_the_address_and_the_journal_all()
    {
        await using var host = await GatewayHost.Start(down: "Session");

        var (status, text, body) = await host.Send(HttpMethod.Get, $"/sessions/{Id}");

        Assert.Equal((500, "The service is unavailable", "common.service-unavailable"), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.DoesNotContain("127.0.0.1", text);
        Assert.DoesNotContain("refused", text);
        var line = Assert.Single(host.Log, l => l.Level == LogLevel.Error).Text;
        Assert.Contains(GatewayHost.Nowhere, line);
        Assert.Contains("GetSession", line);
        Assert.Contains("refused", line);
        Assert.DoesNotContain("Bearer", line);
    }

    [Fact]
    public async Task An_answer_that_does_not_read_tells_nothing_of_itself()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetSession", "\"secret\"");

        var (status, text, body) = await host.Send(HttpMethod.Get, $"/sessions/{Id}");

        Assert.Equal((500, "An unexpected error occurred", "common.unexpected"), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.DoesNotContain("secret", text);
        Assert.Single(host.Log, l => l.Level == LogLevel.Error);
    }

    // A handler that asks several services: each one's refusal keeps its code, also under the gateway's own text or status.
    [Fact]
    public async Task A_composite_command_keeps_the_code_of_whichever_service_refused()
    {
        await using var host = await GatewayHost.Start();
        var forbidden = """{"code":-32002,"message":"No shopping","data":{"errorCode":"shop.closed","args":{"shop":"Лавка"}}}""";
        var buy = new { goodId = Id, quantity = 1, characterId = Id };

        host.Refused["FindShopRequest"] = forbidden;
        var replay = await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Id}/buy", buy, Key);
        host.Refused.TryRemove("FindShopRequest", out _);
        host.Answer("FindShopRequest", "{}");
        host.Answer("GetCharacterById", Envelope("Hidden", 404, ",\"ErrorCode\":\"character.not-found\""));
        var character = await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Id}/buy", buy, Key);
        host.Refused["GetCampaignCard"] = forbidden;
        var held = await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Id}/sell", new { itemCardId = Id }, Key);
        var picked = await host.Send(HttpMethod.Post, $"/campaign-item-cards/{Id}/pick", new { characterId = Id });
        host.Refused["GetChapter"] = forbidden;
        var chapter = await host.Send(HttpMethod.Get, $"/chapters/{Id}/threads");

        Assert.Equal((403, "No shopping", "shop.closed"), (replay.Status, replay.Body.GetProperty("error").GetString(), Code(replay.Body)));
        Assert.Equal("Лавка", replay.Body.GetProperty("args").GetProperty("shop").GetString());
        Assert.Equal((404, "Hidden", "character.not-found"), (character.Status, character.Body.GetProperty("error").GetString(), Code(character.Body)));
        Assert.Equal((403, "The held item is unavailable", "shop.closed"), (held.Status, held.Body.GetProperty("error").GetString(), Code(held.Body)));
        Assert.Equal((404, "Hidden", "character.not-found"), (picked.Status, picked.Body.GetProperty("error").GetString(), Code(picked.Body)));
        Assert.Equal((404, "No shopping", "shop.closed"), (chapter.Status, chapter.Body.GetProperty("error").GetString(), Code(chapter.Body)));
    }

    [Fact]
    public async Task The_archives_refusal_stands_inside_the_gateways_own()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCampaignSession", """{"session":null}""");
        host.Answer("GetCampaignHistory", Envelope("Not yours", 403, ""","ErrorCode":"common.forbidden","Args":{"who":"Лира"}"""));

        var body = (await host.Send(HttpMethod.Post, $"/campaigns/{Id}/sessions/{Id}/plan-episodes/close", new { outcome = "played" }, Key)).Body;

        Assert.Equal(("session.archive_unavailable: The session archive could not be read; try again (Not yours)", "session.archive_unavailable", 403),
            (body.GetProperty("error").GetString(), Code(body), body.GetProperty("statusCode").GetInt32()));
        Same("""{"reason":{"code":"common.forbidden","args":{"who":"Лира"},"text":"Not yours"}}""", body.GetProperty("args"));
    }

    // Whatever number the service gives it.
    [Theory]
    [InlineData("GetCampaignCard", "/campaign-cards/", -32005, "card.not-found", 404)]
    [InlineData("GetShopDeal", "/shop-deals/", -32001, "purchase.not-found", 404)]
    [InlineData("GetNpcById", "/npcs/", 0, "npc.not-found", 404)]
    [InlineData("GetCampaignCard", "/campaign-cards/", -32602, "item.not-found", 422)]
    [InlineData("GetCampaignCard", "/campaign-cards/", -32001, "campaign.not-member", 409)]
    public async Task What_is_not_there_is_a_404(string method, string path, int code, string reason, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Refused[method] = $$"""{"code":{{code}},"message":"No","data":{"errorCode":"{{reason}}"} }""";
        var said = await host.Send(HttpMethod.Get, path + Id);
        Assert.Equal((status, reason), (said.Status, Code(said.Body)));
    }

    [Fact]
    public async Task The_gateways_own_refusals_carry_codes()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCampaignSession", """{"session":null}""");

        var notOpen = await host.Send(HttpMethod.Get, $"/campaigns/{Id}/sessions/{Id}/plans");
        var cards = await host.Send(HttpMethod.Get, $"/campaigns/{Id}/cards?paged=true&pageSize=500");
        var rest = await host.Send(HttpMethod.Post, $"/characters/{Id}/rest", new { longRest = false, hitDice = new[] { 6, 7 }, expectedVersion = -1 }, Key);
        host.Client.DefaultRequestHeaders.Clear();
        var stranger = await host.Send(HttpMethod.Get, $"/campaigns/{Id}");

        Assert.Equal((409, "session.not_open: The session is not this campaign's open session", "session.not_open"), (notOpen.Status, notOpen.Body.GetProperty("error").GetString(), Code(notOpen.Body)));
        Assert.Equal((401, "Unauthorized", "common.unauthorized"), (stranger.Status, stranger.Body.GetProperty("error").GetString(), Code(stranger.Body)));
        Assert.Equal((400, "'Page Size' must be between 1 and 100. You entered 500.", "validation.failed"), (cards.Status, cards.Body.GetProperty("error").GetString(), Code(cards.Body)));
        Same("""[{"field":"pageSize","code":"validation.out-of-range","args":{"min":1,"max":100},"text":"'Page Size' must be between 1 and 100. You entered 500."}]""", cards.Body.GetProperty("fieldErrors"));
        Assert.Equal((400, "validation.failed"), (rest.Status, Code(rest.Body)));
        Assert.Equal(["expectedVersion:validation.out-of-range", "hitDice[1]:character.hit-die-size"],
            rest.Body.GetProperty("fieldErrors").EnumerateArray().Select(f => $"{f.GetProperty("field")}:{f.GetProperty("code")}"));
    }

    [Fact]
    public void Codes_are_named_alike()
    {
        var own = typeof(Errors).GetFields(BindingFlags.Public | BindingFlags.Static).Select(f => (ApiError)f.GetValue(null)!).Append(Errors.ArchiveUnavailable("x")).ToList();

        Assert.All(own, e => Assert.Matches(new Regex("^[a-z0-9-]+\\.[a-z0-9_-]+$"), e.Code!));
        Assert.All(own, e => Assert.True(e.Code!.Length <= 60 && e.Text.Length > 0));
    }

    // The campaign service answers without the plan the handler reads.
    [Fact]
    public async Task An_exception_in_a_handler_stays_in_the_journal()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetPlan", "{}");

        var (status, text, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Id}/plans/{Id}");

        Assert.Equal((500, "An unexpected error occurred", "common.unexpected"), (status, body.GetProperty("error").GetString(), Code(body)));
        Assert.DoesNotContain("KeyNotFound", text);
        Assert.DoesNotContain("dictionary", text);
        var line = Assert.Single(host.Log, l => l.Level == LogLevel.Error).Text;
        Assert.Contains("GetPlanQuery", line);
        Assert.Contains("dictionary", line);
    }

    private static Task<T> Guarded<T>(Exception thrown, CancellationToken ct, ConcurrentQueue<(LogLevel, string)> log)
        => new ExceptionHandlingBehavior<string, T>(new Logger<ExceptionHandlingBehavior<string, T>>(new LoggerFactory([new Journal(log)])))
            .Handle("request", _ => throw thrown, ct);

    [Fact]
    public async Task A_client_that_went_away_is_no_failure_but_a_timeout_is()
    {
        var log = new ConcurrentQueue<(LogLevel, string)>();
        var gone = new CancellationToken(true);

        await Assert.ThrowsAsync<OperationCanceledException>(() => Guarded<ApiResponse<int>>(new OperationCanceledException(), gone, log));
        await Assert.ThrowsAsync<OperationCanceledException>(() => Guarded<ApiResponse<object>>(new OperationCanceledException(), gone, log));
        Assert.Empty(log);

        var timeout = await Guarded<ApiResponse<int>>(new TaskCanceledException("slow"), default, log);
        Assert.Equal((500, "common.unexpected"), (timeout.StatusCode, timeout.ErrorCode));
        Assert.Single(log);
    }

    [Fact]
    public async Task An_answer_that_is_not_the_envelope_still_throws()
    {
        var log = new ConcurrentQueue<(LogLevel, string)>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Guarded<string>(new InvalidOperationException("x"), default, log));
        Assert.Single(log);
    }

    private sealed class Never : AbstractValidator<string>
    {
        public Never() => RuleFor(x => x).Must(_ => false).WithMessage("No");
    }

    // Known: only ApiResponse<object> is refused, every other request goes on past its failed rules.
    [Fact]
    public async Task Validation_refuses_only_where_it_did()
    {
        var refused = await new ValidationBehavior<string, ApiResponse<object>>([new Never()])
            .Handle("request", _ => throw new InvalidOperationException("must not run"), default);
        var passed = await new ValidationBehavior<string, ApiResponse<int>>([new Never()])
            .Handle("request", _ => Task.FromResult(ApiResponse<int>.Success(5)), default);

        Assert.Equal((400, "No", "validation.failed"), (refused.StatusCode, refused.Error, refused.ErrorCode));
        Assert.Equal((true, 5), (passed.IsSuccess, passed.Value));
    }
}

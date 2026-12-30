using System.Text.Json;

namespace Tests;

// The campaigns' own games in the shared schedule: asked of the campaign service, not of the user service that keeps the rest.
public class ScheduleGamesTests
{
    private const string Game = """{"id":"11111111-1111-4111-8111-111111111111","campaignId":"22222222-2222-4222-8222-222222222222","campaignTitle":"Туманы","title":null,"startsAt":"2027-01-05T18:00:00Z"}""";

    [Fact]
    public async Task The_window_goes_as_it_was_given_and_the_games_come_as_a_list()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListMyGames", $$"""{"games":[{{Game}}]}""");

        var games = await host.Get("/schedule/games?from=2027-01-01T00:00:00%2B03:00&to=2027-02-01T00:00:00Z");

        Assert.Equal(JsonValueKind.Array, games.ValueKind);
        Assert.Equal(Game, Assert.Single(games.EnumerateArray()).GetRawText());
        Assert.Equal("""{"from":"2027-01-01T00:00:00+03:00","to":"2027-02-01T00:00:00Z"}""", JsonSerializer.Serialize(host.Given("ListMyGames"), new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    }

    [Fact]
    public async Task A_wrong_window_is_the_services_refusal_with_its_field()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["ListMyGames"] = """{"code":-32602,"message":"The from field is required.","data":{"errorCode":"validation.failed","fieldErrors":[{"field":"from","code":"validation.required","text":"The from field is required."}]}}""";

        var (status, _, body) = await host.Send(HttpMethod.Get, "/schedule/games");

        Assert.Equal((422, "validation.failed", "from"), (status, body.GetProperty("errorCode").GetString(), body.GetProperty("fieldErrors")[0].GetProperty("field").GetString()));
    }
}

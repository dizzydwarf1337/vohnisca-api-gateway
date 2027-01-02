using System.Text.RegularExpressions;
using Application.Core.Localization;
using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace Infrastructure.RpcClients;

// A card the campaign gave a name of its own hides its catalog entry from a player and keeps the entry's description. With it comes
// the key of the catalog's text, for the gateway alone: the key names the entry.
internal static partial class CardDescriptions
{
    private const string KeyField = "descriptionKey";

    // The workshop refuses more keys at a time.
    private const int MostKeys = 50;

    // At any depth: a card is in a list, a stash, a container or an action's answer, and is handed on as it came.
    public static List<(JObject Of, string Key)> TakeKeys(JToken answer)
    {
        var keys = (answer as JContainer)?.DescendantsAndSelf().OfType<JProperty>().Where(p => p.Name == KeyField).ToList() ?? [];
        var described = keys.Where(p => p.Value.Type == JTokenType.String).Select(p => ((JObject)p.Parent!, (string)p.Value!)).ToList();
        keys.ForEach(p => p.Remove());
        return described;
    }

    // A description the workshop has no answer for, or not in time, stays in English.
    public static async Task Translate(List<(JObject Of, string Key)> described, string locale, IWorkshopRpcClient workshop, ILogger logger, string token)
    {
        using var patience = new CancellationTokenSource(CatalogMatches.Patience);
        foreach (var keys in described.Select(d => d.Key).Distinct().Chunk(MostKeys))
        {
            var found = await workshop.GetCatalogTexts(locale, [.. keys], token, patience.Token);
            if (!found.IsSuccess || found.Data?.Texts is not { } texts)
            {
                logger.LogWarning("The workshop didn't translate the cards' descriptions, they stay in English: {Error}", found.Error);
                return;
            }
            foreach (var (of, key) in described)
                if (texts.TryGetValue(key, out var paragraphs) && of["description"] is JValue { Value: string text } && Translated(paragraphs, text) is { } translated)
                    of["description"] = translated;
        }
    }

    // All of the text or none of it, as the site reads the catalog's texts: a half in another language is worse than English.
    private static string? Translated(Dictionary<string, string> paragraphs, string text)
    {
        var pieces = LineBreaks().Split(text);
        for (var i = 0; i < pieces.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(pieces[i])) continue;
            if (!paragraphs.TryGetValue(pieces[i].Trim(), out var translated)) return null;
            pieces[i] = translated;
        }
        return string.Concat(pieces);
    }

    [GeneratedRegex(@"(\n+)")]
    private static partial Regex LineBreaks();
}

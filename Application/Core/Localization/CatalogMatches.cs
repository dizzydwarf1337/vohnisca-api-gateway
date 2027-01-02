using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Logging;

namespace Application.Core.Localization;

// The catalog's entries whose name in the asked language fits a search: a campaign keeps its cards under their English titles, and finds
// them by these ids. Only for the campaign service, which matches them with the cards not renamed; never for the client.
public static class CatalogMatches
{
    // The campaign service refuses a search with more of them.
    public const int Most = 2000;

    // The campaign's own search doesn't wait on the workshop longer.
    public static readonly TimeSpan Patience = TimeSpan.FromSeconds(2);

    // None when there is nothing to ask, nothing found, or the workshop didn't answer: the search goes on by the titles.
    public static async Task<List<Guid>?> Find(IWorkshopRpcClient workshop, ILogger logger, string? locale, string? search, string token, CancellationToken ct)
    {
        if (locale is null or SupportedLocale.En || string.IsNullOrWhiteSpace(search)) return null;

        using var patience = CancellationTokenSource.CreateLinkedTokenSource(ct);
        patience.CancelAfter(Patience);
        var result = await workshop.MatchCatalogNames(locale, search, token, patience.Token);
        if (!result.IsSuccess || result.Data is null)
        {
            logger.LogWarning("The workshop didn't match the catalog's names, the search goes on without them: {Error}", result.Error);
            return null;
        }

        var ids = result.Data.EntryIds;
        if (ids.Count > Most)
        {
            logger.LogWarning("{Count} catalog names fit the search, only {Most} of them are looked for", ids.Count, Most);
            ids = ids.Take(Most).ToList();
        }
        return ids.Count == 0 ? null : ids;
    }
}

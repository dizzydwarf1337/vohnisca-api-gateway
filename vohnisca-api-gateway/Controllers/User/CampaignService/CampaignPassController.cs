using System.Text.Json;
using Application.Commands.User.Campaign.Item.SendItem;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Routes whose parameters and answers are the campaign service's own words.
public abstract class CampaignPassController : BaseController
{
    // A field that must be there to be cleared.
    protected static readonly JsonElement None = JsonSerializer.SerializeToElement<object?>(null);

    // answer: the field of the service's answer the client gets, null for the whole of it. own: the hero that must be the caller's.
    protected Task<IActionResult> Send(string method, string? answer, Guid? own, params (string Name, object? Value)[] parameters)
        => HandleResponse(new SendItemCommand
        {
            Method = method, Answer = answer, OwnCharacter = own,
            Parameters = parameters.Where(p => p.Value is not null).ToDictionary(p => p.Name, p => p.Value!),
        });
}

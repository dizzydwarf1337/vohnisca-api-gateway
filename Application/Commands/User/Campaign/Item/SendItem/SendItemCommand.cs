using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Item.SendItem;

// What is done with an item card, in the campaign service's own words: the gateway only makes sure the character is the caller's, which
// the campaign service cannot see. Answer: the field of the service's answer the client gets, null for the whole of it.
public class SendItemCommand : UserRequest<JsonElement?>
{
    public required string Method { get; init; }
    public Dictionary<string, object> Parameters { get; init; } = new();
    public string? Answer { get; init; }
    public Guid? OwnCharacter { get; init; }
}

public class SendItemCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<SendItemCommand, ApiResponse<JsonElement?>>
{
    // The character service's word for the viewer who owns a character (ViewerAccess, camelCase).
    private const string OwnerAccess = "owner";

    public async Task<ApiResponse<JsonElement?>> Handle(SendItemCommand request, CancellationToken cancellationToken)
    {
        if (request.OwnCharacter is { } id)
        {
            var character = await characters.GetCharacterById(id, request.Token!);
            if (!character.IsSuccess || character.Data is null) return ApiResponse<JsonElement?>.From(character, Errors.CharacterNotFound, 404);
            if (!string.Equals(character.Data.Access, OwnerAccess, StringComparison.OrdinalIgnoreCase)) return ApiResponse<JsonElement?>.Failure(Errors.CharacterNotYours, 403);
        }
        if (request.IdempotencyKey is { } key) request.Parameters["idempotencyKey"] = key;
        var result = await campaign.Item(request.Method, request.Parameters, request.Token!);
        return result.ToApiResponse(said => (JsonElement?)(request.Answer is { } field ? said.GetProperty(field) : said), $"Error in {request.Method}");
    }
}

using System.Text.Json;

namespace Application.Interfaces.RpcClients;

// The parameters of a campaign-service plan method (stage 08). A field the client left out is not sent; one it
// sent as null is, so the service tells "leave it" from "clear it". The plan's wire shape is the service's: the
// gateway passes it through as JSON.
public sealed class PlanCall
{
    public Dictionary<string, object> Params { get; } = new();

    public PlanCall(Guid campaignId, string? idempotencyKey = null)
    {
        Params["campaignId"] = campaignId;
        if (idempotencyKey is not null) Params["idempotencyKey"] = idempotencyKey;
    }

    public PlanCall With(string name, object? value)
    {
        if (value is null or JsonElement { ValueKind: JsonValueKind.Undefined }) return this;
        Params[name] = value;
        return this;
    }
}

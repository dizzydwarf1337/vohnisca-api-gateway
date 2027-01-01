using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json.Linq;

namespace Infrastructure.RpcClients;

public abstract class DotnetRpcClient : BaseRpcClient
{
    protected DotnetRpcClient(string baseUrl) : base(baseUrl) { }

    // A string: the args of a message are handed on as they came, and one may be a person's text. A field typed as a date is read as one all the same.
    protected override Newtonsoft.Json.DateParseHandling Dates => Newtonsoft.Json.DateParseHandling.None;

    protected override object BuildParams(Dictionary<string, object>? parameters) =>
        parameters == null ? base.BuildParams(null) : new Dictionary<string, object> { { "request", parameters } };

    // Sends a command whose service-side result is Unit; only success/failure matters. No payload: a method without
    // parameters, which the service finds only by a call that names none.
    protected async Task<RpcResult<bool>> SendCommand(string method, object? payload, string token, string? idempotencyKey = null)
    {
        var result = await SendRpcRequest<DefaultRpcResponse>(method, payload is null ? null : ToDict(payload), token: token, idempotencyKey: idempotencyKey ?? KeyOf(payload));
        return result.IsSuccess
            ? RpcResult<bool>.Success(true)
            : RpcResult<bool>.Failure(result.Error, ToHttpStatus(result));
    }

    // A user's request carries the Idempotency-Key the client sent (AuthorizationBehavior).
    private static string? KeyOf(object? payload) => (payload as IUserRequest)?.IdempotencyKey;

    // Sends a request and unwraps the service's RpcResponse<T> envelope. idempotencyKey: the user request's key, for a
    // payload built apart from it (it isn't the request, so its key can't be read off it).
    protected async Task<RpcResult<T>> SendData<T>(string method, object? payload, string token, string? idempotencyKey = null, CancellationToken ct = default)
    {
        var result = await SendRpcRequest<RpcDataResponse<T>>(method, payload is null ? null : ToDict(payload), token: token, idempotencyKey: idempotencyKey ?? KeyOf(payload), ct: ct);
        if (!result.IsSuccess || result.Data is null)
            return RpcResult<T>.Failure(result.Error, ToHttpStatus(result));
        return RpcResult<T>.Success(result.Data.Data);
    }

    // The same with the answer as it came: PascalCase of the service, camelCase of the browser.
    protected async Task<RpcResult<JsonElement>> SendWhole(string method, Dictionary<string, object> parameters, string token)
    {
        var result = await SendRpcRequest<RpcDataResponse<JToken>>(method, parameters, token: token);
        if (!result.IsSuccess || result.Data is null)
            return RpcResult<JsonElement>.Failure(result.Error, ToHttpStatus(result));
        var data = Camel(result.Data.Data ?? JValue.CreateNull());
        using var document = JsonDocument.Parse(data.ToString(Newtonsoft.Json.Formatting.None));
        return RpcResult<JsonElement>.Success(document.RootElement.Clone());
    }

    private static JToken Camel(JToken token) => token switch
    {
        JObject o => new JObject(o.Properties().Select(p =>
            new JProperty(p.Name.Length > 0 ? char.ToLowerInvariant(p.Name[0]) + p.Name[1..] : p.Name, Camel(p.Value)))),
        JArray a => new JArray(a.Select(Camel)),
        _ => token,
    };

    // The services report domain errors with the LanguageExt error code, which is 0 for a
    // plain Error.New("..."), and transport errors with JSON-RPC codes (negative). Neither
    // is a valid HTTP status, so map them before they become the gateway's response code.
    protected static int ToHttpStatus<T>(RpcResult<T> refused) => refused.StatusCode switch
    {
        _ when IsNotFound(refused) => 404,
        >= 400 and <= 599 => refused.StatusCode,
        // F-12: the command waits on a Heroic Inspiration decision (nothing of it done yet).
        202 => 202,
        0 => 400,
        -32601 => 404,
        -32602 => 422,
        _ => 500
    };

    // Turns a request/anonymous payload into the parameter map. Native CLR values are
    // kept (the JSON-RPC client serializes them), and [JsonIgnore] members (Token/UserId)
    // are skipped so only the data fields cross the wire.
    protected static Dictionary<string, object> ToDict(object payload)
    {
        var dict = new Dictionary<string, object>();
        foreach (var prop in payload.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.GetCustomAttribute<JsonIgnoreAttribute>() is not null) continue;
            var value = prop.GetValue(payload);
            if (value is null) continue;
            dict[char.ToLowerInvariant(prop.Name[0]) + prop.Name[1..]] = value;
        }
        return dict;
    }
}

using System.Net.Http.Headers;
using System.Text;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Infrastructure.RpcClients;

public abstract class BaseRpcClient
{
    private readonly string _baseUrl;

    // Set where the clients are registered (HttpRpcClients).
    public ILogger Logger { get; set; } = NullLogger.Instance;

    protected BaseRpcClient(string baseUrl)
    {
        _baseUrl = baseUrl;
    }

    // N-05: requests are sent here, not by EdjCase's client — its HttpOptions.Headers never reach the request, so the
    // Idempotency-Key was lost on the way to every service. One HttpClient for the process (its sockets are pooled);
    // each request carries its own headers. Serialized as EdjCase did: Newtonsoft with its defaults (property names as
    // they are, enums as numbers) and the System.Text.Json values our DTOs carry.
    private static readonly HttpClient Http = new();
    private static readonly JsonSerializerSettings Json = new() { Converters = { new JsonElementConverter() } };

    // What a string that looks like a date is read as before its field's type is known.
    protected virtual DateParseHandling Dates => DateParseHandling.DateTime;

    // What is done to every answer of the service before its type is read out of it.
    protected virtual Task Received(JToken result, string? token) => Task.CompletedTask;

    protected async Task<RpcResult<T>> SendRpcRequest<T>(
        string method,
        Dictionary<string, object>? parameters = null,
        string? token = null,
        string? route = null,
        Func<T, string?>? getErrorMessage = null,
        Func<T, int>? getStatusCode = null,
        string? idempotencyKey = null,
        IReadOnlyDictionary<string, string>? headers = null,
        CancellationToken ct = default)
    {
        try
        {
            var url = string.IsNullOrEmpty(route) ? _baseUrl : $"{_baseUrl.TrimEnd('/')}/{route.TrimStart('/')}";
            var body = JsonConvert.SerializeObject(new { id = Guid.NewGuid().ToString(), jsonrpc = "2.0", method, @params = BuildParams(parameters) }, Json);
            using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            if (!string.IsNullOrEmpty(token)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            // The client's key for a command it may send again: the service tells a repeat by it.
            if (!string.IsNullOrEmpty(idempotencyKey)) request.Headers.Add("Idempotency-Key", idempotencyKey);
            foreach (var (name, value) in headers ?? new Dictionary<string, string>()) request.Headers.Add(name, value);

            using var answer = await Http.SendAsync(request, ct);
            var text = await answer.Content.ReadAsStringAsync(ct);
            if (!answer.IsSuccessStatusCode && !text.TrimStart().StartsWith('{'))
                throw new HttpRequestException($"The service answered {(int)answer.StatusCode} {answer.ReasonPhrase}");
            using var reader = new JsonTextReader(new StringReader(text)) { DateParseHandling = Dates };
            var reply = JObject.Load(reader);

            if (reply["error"] is JObject error)
                return RpcResult<T>.Failure(
                    ServiceErrors.InError(text, error.Value<string>("message")),
                    error.Value<int?>("code") ?? 500);

            if (reply["result"] is { } received) await Received(received, token);
            var result = reply["result"] is { Type: not JTokenType.Null } found ? found.ToObject<T>(JsonSerializer.Create(Json))! : default!;

            if (result is DefaultRpcResponse rpcResp && !rpcResp.IsSuccess)
                return RpcResult<T>.Failure(ServiceErrors.InResult(text, rpcResp.Error), rpcResp.StatusCode);

            if (getErrorMessage != null)
            {
                var errorMsg = getErrorMessage(result);
                if (!string.IsNullOrEmpty(errorMsg))
                    return RpcResult<T>.Failure(ServiceErrors.InResult(text, errorMsg), getStatusCode?.Invoke(result) ?? 400);
            }

            return RpcResult<T>.Success(result);
        }
        catch (Exception ex)
        {
            // The cause and the service's address are for the log only: the answer goes to the browser. A caller that stopped
            // waiting (CatalogMatches) says so itself.
            Logger.Log(ct.IsCancellationRequested ? LogLevel.Debug : LogLevel.Error, ex, "{Method} got no answer from {Service}", method, _baseUrl);
            return RpcResult<T>.Failure(ex is HttpRequestException or OperationCanceledException or IOException ? Errors.ServiceUnavailable : Errors.Unexpected, 500);
        }
    }

    // The request's params: by name, or none (an empty list, as JSON-RPC writes it).
    // The services give a thing that is not there several numbers, some of another meaning too: the code tells. A wrong field of
    // what was sent stays a wrong field.
    protected static bool IsNotFound<T>(RpcResult<T> refused)
        => refused is { StatusCode: not (422 or -32602), Error: { Code: { } code, FieldErrors: null } } && code.EndsWith("not-found", StringComparison.Ordinal);

    protected virtual object BuildParams(Dictionary<string, object>? parameters) => parameters ?? (object)Array.Empty<object>();
}
using System.Text.Json;
using Application.Core.ApiResponse;

namespace Infrastructure.RpcClients;

// Why a service refused, out of the reply's own text: Newtonsoft's tree would turn an arg that looks like a date into a date
// and write it back otherwise. The names of our fields are read in any case (.NET services write PascalCase, Laravel camelCase).
internal static class ServiceErrors
{
    private static readonly string[] Ours = ["errorCode", "args", "fieldErrors"];

    // A .NET service's envelope (or auth's answer with a message in it): the code beside the text. The text stays the service's.
    public static ApiError InResult(string reply, string? text)
    {
        var error = Read(reply, "result");
        return text is null ? Errors.Unexpected.Saying("Unknown error").Over(error) with { FieldErrors = error.FieldErrors } : error.Saying(text);
    }

    // A JSON-RPC error. Laravel answers every failed validation with one message, "Validation failed", and the reasons in data:
    // the first of them is what the reader is told.
    public static ApiError InError(string reply, string? message)
    {
        if (message is null) return Errors.Unexpected.Saying("Unknown RPC error");
        var error = Read(reply, "error", "data");
        return error.Saying(error.FieldErrors?.FirstOrDefault(f => f.Text.Length > 0)?.Text ?? message);
    }

    private static ApiError Read(string reply, params string[] path)
    {
        try
        {
            using var document = JsonDocument.Parse(reply);
            JsonElement? at = document.RootElement;
            foreach (var name in path) at = Named(at, name);
            var fields = Fields(Named(at, "fieldErrors"));
            if (fields.Count == 0 && path[0] == "error") fields = FieldTexts(at);
            return new ApiError("", Text(Named(at, "errorCode")), Args(at), fields.Count == 0 ? null : fields);
        }
        // Newtonsoft reads more than strict JSON: the refusal is then handed on without a code.
        catch (JsonException)
        {
            return new ApiError("");
        }
    }

    private static List<FieldError> Fields(JsonElement? list)
        => list is not { ValueKind: JsonValueKind.Array } given ? [] : given.EnumerateArray()
            .Where(e => e.ValueKind == JsonValueKind.Object)
            .Select(e => new FieldError(Text(Named(e, "field")) ?? "", Text(Named(e, "code")), Args(e), Text(Named(e, "text")) ?? ""))
            .ToList();

    // Laravel's own shape, { field: [texts] }, from a service that gives no fieldErrors yet. Any other data isn't about fields.
    private static List<FieldError> FieldTexts(JsonElement? data)
    {
        if (data is not { ValueKind: JsonValueKind.Object } map) return [];
        var fields = map.EnumerateObject().Where(p => !Ours.Contains(p.Name)).ToList();
        return fields.All(f => f.Value.ValueKind == JsonValueKind.Array && f.Value.EnumerateArray().All(t => t.ValueKind == JsonValueKind.String))
            ? fields.SelectMany(f => f.Value.EnumerateArray().Select(t => new FieldError(f.Name, "validation.invalid", null, t.GetString()!))).ToList()
            : [];
    }

    private static JsonElement? Args(JsonElement? of) => Named(of, "args") is { ValueKind: JsonValueKind.Object } args ? args.Clone() : null;

    private static string? Text(JsonElement? value) => value is { ValueKind: JsonValueKind.String } text && text.GetString() is { Length: > 0 } s ? s : null;

    private static JsonElement? Named(JsonElement? of, string name)
    {
        if (of is not { ValueKind: JsonValueKind.Object } at) return null;
        foreach (var property in at.EnumerateObject())
            if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return property.Value;
        return null;
    }
}

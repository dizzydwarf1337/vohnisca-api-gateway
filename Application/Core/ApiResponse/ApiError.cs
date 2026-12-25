using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Application.Core.ApiResponse;

// Args as the service wrote them: the client reads the names inside, the gateway never does.
public sealed record FieldError(string Field, string? Code, JsonElement? Args, string Text);

// A refusal in one piece, so that whoever hands it on or changes its status can't drop the code. Code null: whoever refused
// gave none, and the client shows Text.
public sealed record ApiError(string Text, string? Code = null, JsonElement? Args = null, IReadOnlyList<FieldError>? FieldErrors = null)
{
    [return: NotNullIfNotNull(nameof(text))]
    public static implicit operator ApiError?(string? text) => text is null ? null : new ApiError(text);

    public static ApiError Of(string code, string text, object? args = null)
        => new(text, code, args is null ? null : JsonSerializer.SerializeToElement(args, JsonSerializerOptions.Web));

    public ApiError Saying(string text) => this with { Text = text };

    // Our words stand in for a service's; its reason is still the code to show, if it gave one.
    public ApiError Over(ApiError? service) => service?.Code is null ? this : this with { Code = service.Code, Args = service.Args };

    public override string ToString() => Text;
}

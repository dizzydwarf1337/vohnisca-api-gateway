using System.Text.Json;
using Application.Core.ApiResponse;
using FluentValidation.Results;

namespace Application.Core.Validation;

// A validator's failures as the client reads them: FluentValidation's own rule names become codes, a rule's WithErrorCode stays.
public static class ValidationErrors
{
    public static ApiError Of(IEnumerable<ValidationFailure> failures, string text)
        => Errors.ValidationFailed.Saying(text) with { FieldErrors = failures.Select(Of).ToList() };

    private static FieldError Of(ValidationFailure failure)
    {
        var given = failure.FormattedMessagePlaceholderValues;
        (string Code, object? Args) read = failure.ErrorCode switch
        {
            "NotEmptyValidator" or "NotNullValidator" => ("validation.required", null),
            "MaximumLengthValidator" => ("validation.too-long", new { Max = given["MaxLength"] }),
            "InclusiveBetweenValidator" => ("validation.out-of-range", new { Min = given["From"], Max = given["To"] }),
            "GreaterThanOrEqualValidator" => ("validation.out-of-range", new { Min = given["ComparisonValue"] }),
            "GreaterThanValidator" => ("validation.out-of-range", null),
            { } own when own.Contains('.') => (own, null),
            _ => ("validation.invalid", null),
        };
        return new FieldError(string.Join('.', failure.PropertyName.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName)),
            read.Code, read.Args is null ? null : JsonSerializer.SerializeToElement(read.Args, JsonSerializerOptions.Web), failure.ErrorMessage);
    }
}

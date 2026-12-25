namespace Application.Core.Localization;

// The languages the catalog answers in: "en" or "ru" exactly; anything else is no language given, not an error.
public static class SupportedLocale
{
    public const string En = "en";
    public const string Ru = "ru";

    public static string? Of(string? value) => value is En or Ru ? value : null;
}

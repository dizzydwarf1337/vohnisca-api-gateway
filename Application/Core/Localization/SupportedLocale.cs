namespace Application.Core.Localization;

// The languages the catalog answers in, these codes exactly; anything else is no language given, not an error.
public static class SupportedLocale
{
    public const string En = "en";
    public const string Ru = "ru";
    public const string Es = "es";
    public const string Fr = "fr";
    public const string De = "de";
    public const string Pl = "pl";

    public static string? Of(string? value) => value is En or Ru or Es or Fr or De or Pl ? value : null;
}

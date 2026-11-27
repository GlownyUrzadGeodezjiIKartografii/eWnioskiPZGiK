using System.Text.RegularExpressions;

namespace GUGiK.PZGiK.Gml;

public static partial class TERYTRegexPatterns
{
    [GeneratedRegex(@"^\d{2}$", RegexOptions.Compiled)]
    public static partial Regex WojewodztwoRegex();

    [GeneratedRegex(@"^\d{4}$", RegexOptions.Compiled)]
    public static partial Regex PowiatRegex();

    [GeneratedRegex(@"^\d{7}$", RegexOptions.Compiled)]
    public static partial Regex GminaRegex();

    [GeneratedRegex(@"^\d{2}$|^\d{4}$|^\d{7}$", RegexOptions.Compiled)]
    public static partial Regex JednostkaPodzialuTerytKrajuRegexWojPowGmi();

    [GeneratedRegex(@"^(?:\d{4}|\d{7})$", RegexOptions.Compiled)]
    public static partial Regex JednostkaPodzialuTerytKrajuRegexPowGmi();

    public static bool IsValidWojewodztwo(string? value)
        => !string.IsNullOrWhiteSpace(value) && WojewodztwoRegex().IsMatch(value.Trim());

    public static bool IsValidPowiat(string? value)
        => !string.IsNullOrWhiteSpace(value) && PowiatRegex().IsMatch(value.Trim());

    public static bool IsValidGmina(string? value)
        => !string.IsNullOrWhiteSpace(value) && GminaRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaPodzialuTerytKrajuPowGmi(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaPodzialuTerytKrajuRegexPowGmi().IsMatch(value.Trim());
}

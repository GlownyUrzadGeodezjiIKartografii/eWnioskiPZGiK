using System.Diagnostics.CodeAnalysis;

namespace GUGiK.PZGiK.Gml;

public static class StringExtension
{
    public static bool NotHasValue([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }
    public static bool HasValue([NotNullWhen(true)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value) == false;
    }
}

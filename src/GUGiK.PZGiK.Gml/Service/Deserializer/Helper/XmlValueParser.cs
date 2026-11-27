using System.Globalization;
namespace GUGiK.PZGiK.Gml;

internal static class XmlValueParser
{
    public static DateOnly? DateOnlyOrNull(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        if (DateOnly.TryParse(text, CultureInfo.InvariantCulture, out var d))
        {
            return d;
        }

        return null;
    }
}

using System.Text.RegularExpressions;

namespace GUGiK.PZGiK.Gml;

public static partial class CommonRegexPatterns
{
    [GeneratedRegex(@"^AE:PL-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{2}$", RegexOptions.Compiled)]
    public static partial Regex EDoreczenieRegex();

    [GeneratedRegex(@"^(?!\.)(?!.*\.\.)[A-Z0-9._%+\-]+(?<!\.)@[A-Z0-9\-]+(\.[A-Z0-9\-]+)*\.[A-Z]{2,}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    public static partial Regex EmailRegex();

    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant)]
    public static partial Regex PeselRegex();

    [GeneratedRegex(@"^\d{2}-\d{3}$", RegexOptions.Compiled)]
    public static partial Regex KodPocztowyRegex();

    [GeneratedRegex(@"^\d{9}$|^\d{14}$", RegexOptions.CultureInvariant)]
    public static partial Regex RegonRegex();

    [GeneratedRegex(@"^\s*\+?\s*\d(?:[\s]*\d)*\s*$", RegexOptions.CultureInvariant)]
    private static partial Regex TelRegex();

    public static bool IsValidEDoreczenie(string? value) => !string.IsNullOrWhiteSpace(value) && EDoreczenieRegex().IsMatch(value.Trim());
    public static bool IsValidEmail(string? value)  => !string.IsNullOrWhiteSpace(value) && EmailRegex().IsMatch(value.Trim());
    public static bool IsValidKodPocztowy(string? value) => !string.IsNullOrWhiteSpace(value) && KodPocztowyRegex().IsMatch(value.Trim());
    public static bool IsValidPesel(string? value)   => !string.IsNullOrWhiteSpace(value) && PeselRegex().IsMatch(value.Trim());
    public static bool IsValidRegon(string? value)   => !string.IsNullOrWhiteSpace(value) && RegonRegex().IsMatch(value.Trim());
    public static bool IsValidTel(string? value, int minDigits = 7, int maxDigits = 15)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (minDigits < 1 || maxDigits < minDigits)
        {
            throw new ArgumentOutOfRangeException(nameof(minDigits), "Nieprawidłowy zakres min/max.");
        }

        var s = value.Trim();

        if (!TelRegex().IsMatch(s))
        {
            return false;
        }

        int plusCount = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '+')
            {
                plusCount++;
            }
        }
        if (plusCount > 1)
        {
            return false;
        }
        if (plusCount == 1 && s[0] != '+')
        {
            return false;
        }

        int digitCount = 0;
        foreach (char c in s)
        {
            if (c >= '0' && c <= '9')
            {
                digitCount++;
            }
            else if (c == ' ' || c == '+')
            {
                /* OK */
            }
            else
            {
                return false;
            }
        }

        return digitCount >= minDigits && digitCount <= maxDigits;
    }
}

using System.Text.RegularExpressions;

namespace GUGiK.PZGiK.Gml;

public static partial class LegacyEGiBRegexPatterns
{
    private const string ObrebPattern = @"[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}";
    private const string ArkuszPattern = @"AR_[0-9]+";
    private const string NumerDzialkiPattern = @"[0-9]+(?:/[0-9]+)?";
    private const string OznaczenieBudynkuPattern = @"[0-9]+_BUD";
    private const string OznaczenieLokaluPattern = @"[A-Za-z0-9_]+_LOK";
    private const RegexOptions Options = RegexOptions.Compiled | RegexOptions.CultureInvariant;

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + NumerDzialkiPattern
        + @"\z", Options)]
    public static partial Regex DzialkaEwidencyjnaRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + ArkuszPattern
        + @"\." + NumerDzialkiPattern
        + @"\z", Options)]
    public static partial Regex DzialkaEwidencyjnaZArkuszemRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + NumerDzialkiPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\z", Options)]
    public static partial Regex BudynekNaDzialceRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + ArkuszPattern
        + @"\." + NumerDzialkiPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\z", Options)]
    public static partial Regex BudynekNaDzialceZArkuszemRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\z", Options)]
    public static partial Regex BudynekWObrebieRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + NumerDzialkiPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\." + OznaczenieLokaluPattern
        + @"\z", Options)]
    public static partial Regex LokalNaBudynkuNaDzialceRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + ArkuszPattern
        + @"\." + NumerDzialkiPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\." + OznaczenieLokaluPattern
        + @"\z", Options)]
    public static partial Regex LokalNaBudynkuNaDzialceZArkuszemRegex();

    [GeneratedRegex(
        @"\A" + ObrebPattern
        + @"\." + OznaczenieBudynkuPattern
        + @"\." + OznaczenieLokaluPattern
        + @"\z", Options)]
    public static partial Regex LokalNaBudynkuWObrebieRegex();

    [GeneratedRegex(@"\A" + ObrebPattern + @"\.[GBL][1-9][0-9]*\z", Options)]
    public static partial Regex JednostkaRejestrowaRegex();

    public static bool IsValidDzialka(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        value = value.Trim();

        return DzialkaEwidencyjnaRegex().IsMatch(value)
            || DzialkaEwidencyjnaZArkuszemRegex().IsMatch(value);
    }

    public static bool IsValidBudynek(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        value = value.Trim();

        return BudynekNaDzialceRegex().IsMatch(value)
            || BudynekNaDzialceZArkuszemRegex().IsMatch(value)
            || BudynekWObrebieRegex().IsMatch(value);
    }

    public static bool IsValidLokal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        value = value.Trim();

        return LokalNaBudynkuNaDzialceRegex().IsMatch(value)
            || LokalNaBudynkuNaDzialceZArkuszemRegex().IsMatch(value)
            || LokalNaBudynkuWObrebieRegex().IsMatch(value);
    }

    public static bool IsValidJednostkaRejestrowa(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        value = value.Trim();

        return JednostkaRejestrowaRegex().IsMatch(value);
    }
}

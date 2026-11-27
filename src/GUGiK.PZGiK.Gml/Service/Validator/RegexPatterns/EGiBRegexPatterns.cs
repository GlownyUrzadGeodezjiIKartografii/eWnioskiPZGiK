using System.Text.RegularExpressions;

namespace GUGiK.PZGiK.Gml;

public static partial class EGiBRegexPatterns
{
    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\z", RegexOptions.Compiled)]
    public static partial Regex JednostkaEwidencyjnaRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\z", RegexOptions.Compiled)]
    public static partial Regex ObrebEwidencyjnyRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.[0-9]+(?:/[0-9]+)?\z", RegexOptions.Compiled)]
    public static partial Regex DzialkaEwidencyjnaRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.[0-9]+_BUD\z", RegexOptions.Compiled)]
    public static partial Regex BudynekEwidencyjnyRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.[0-9]+_BUD\.[A-Za-z0-9_]+_LOK\z", RegexOptions.Compiled)]
    public static partial Regex LokalRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.G[1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex JednostkaRejestrowa_GruntRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.B[1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex JednostkaRejestrowa_BudynekRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.L[1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex JednostkaRejestrowa_LokalRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}\.[GBL][1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex JednostkaRejestrowaRegex();

    [GeneratedRegex(@"\A[0-9]+(?:/[0-9]+)?\z", RegexOptions.Compiled)]
    public static partial Regex NumerDzialkiRegex();

    [GeneratedRegex(@"\A[1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex NumerBudynkuRegex();

    [GeneratedRegex(@"\A[A-Za-z0-9_]+\z", RegexOptions.Compiled)]
    public static partial Regex NumerLokaluRegex();

    [GeneratedRegex(@"\A(?:[GBLgbl])?[1-9][0-9]*\z", RegexOptions.Compiled)]
    public static partial Regex NumerJednostkiRejestrowejRegex();

    [GeneratedRegex(@"\A[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+\z", RegexOptions.Compiled)]
    public static partial Regex LikeNumerRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}(?:\.[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+){1,4}\z", RegexOptions.Compiled)]
    public static partial Regex LikeEgibIdentifierRegex();

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}(?:\.[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+){1,2}\z", RegexOptions.Compiled)]
    public static partial Regex LikeDzialkaRegex();

    public static bool IsLikeDzialka(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeDzialkaRegex().IsMatch(value.Trim());

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}(?:\.[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+){1,3}\z", RegexOptions.Compiled)]
    public static partial Regex LikeBudynekRegex();

    public static bool IsLikeBudynek(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeBudynekRegex().IsMatch(value.Trim());

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}(?:\.[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+){2,4}\z", RegexOptions.Compiled)]
    public static partial Regex LikeLokalRegex();

    public static bool IsLikeLokal(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeLokalRegex().IsMatch(value.Trim());

    [GeneratedRegex(@"\A[0-9]{6}_[1234589]\.(?!0000)[0-9]{4}(?:\.[A-Za-zĄĆĘŁŃÓŚŹŻąćęłńóśźż0-9_/-]+){1}\z", RegexOptions.Compiled)]
    public static partial Regex LikeJednostkaRejestrowaRegex();

    public static bool IsLikeJednostkaRejestrowa(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeJednostkaRejestrowaRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaEwidencyjna(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaEwidencyjnaRegex().IsMatch(value.Trim());

    public static bool IsValidObreb(string? value)
        => !string.IsNullOrWhiteSpace(value) && ObrebEwidencyjnyRegex().IsMatch(value.Trim());

    public static bool IsValidDzialka(string? value)
        => !string.IsNullOrWhiteSpace(value) && DzialkaEwidencyjnaRegex().IsMatch(value.Trim());

    public static bool IsValidBudynek(string? value)
        => !string.IsNullOrWhiteSpace(value) && BudynekEwidencyjnyRegex().IsMatch(value.Trim());

    public static bool IsValidLokal(string? value)
        => !string.IsNullOrWhiteSpace(value) && LokalRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaRejestrowa_Grunt(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaRejestrowa_GruntRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaRejestrowa_Budynek(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaRejestrowa_BudynekRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaRejestrowa_Lokal(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaRejestrowa_LokalRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaRejestrowa(string? value)
        => !string.IsNullOrWhiteSpace(value) && JednostkaRejestrowaRegex().IsMatch(value.Trim());

    public static bool IsValidNumerDzialki(string? value)
        => !string.IsNullOrWhiteSpace(value) && NumerDzialkiRegex().IsMatch(value.Trim());

    public static bool IsValidNumerBudynku(string? value)
        => !string.IsNullOrWhiteSpace(value) && NumerBudynkuRegex().IsMatch(value.Trim());

    public static bool IsValidNumerLokalu(string? value)
        => !string.IsNullOrWhiteSpace(value) && NumerLokaluRegex().IsMatch(value.Trim());

    public static bool IsValidNumerJednostkiRejestrowej(string? value)
        => !string.IsNullOrWhiteSpace(value) && NumerJednostkiRejestrowejRegex().IsMatch(value.Trim());

    public static bool IsLikeNumer(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeNumerRegex().IsMatch(value.Trim());

    public static bool IsLikeEgibIdentifier(string? value)
        => !string.IsNullOrWhiteSpace(value) && LikeEgibIdentifierRegex().IsMatch(value.Trim());

    public static bool IsValidJednostkaPodzialuDlaCelowEGiBWniosekP12346(string? value)
        => IsValidJednostkaEwidencyjna(value)
        || IsValidObreb(value)
        || IsValidDzialka(value);

    public static bool IsValidJednostkaPodzialuDlaCelowEGiBWniosekP5(string? value)
        => IsValidJednostkaEwidencyjna(value)
        || IsValidObreb(value);
}

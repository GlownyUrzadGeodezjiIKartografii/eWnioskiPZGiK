using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public partial class KWRegexPatterns
{
    [GeneratedRegex(@"^\d+$", RegexOptions.Compiled)]
    public static partial Regex LikeNumerKwRegex();

    [GeneratedRegex(@"^[A-Z]{2}[1-9]{1}[A-Z]{1}/[0-9]{8}/[0-9]{1}$", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    public static partial Regex NumerKwRegex();

    public static bool IsLikeNumerKw(string? value)
        => !string.IsNullOrWhiteSpace(value)
        && LikeNumerKwRegex().IsMatch(value.Trim());
    public static bool IsValidNumerKw(string? value)
        => !string.IsNullOrWhiteSpace(value)
        && NumerKwRegex().IsMatch(value.Trim());
}

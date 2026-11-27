using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

internal static class GmlBoolParser
{
    public static bool? ParseNullable(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        value = value.Trim();

        if (value == "1")
        {
            return true;
        }

        if (value == "0")
        {
            return false;
        }

        if (bool.TryParse(value, out var result))
        {
            return result;
        }

        return null;
    }
}

using System;
using System.Text;
using System.Text.RegularExpressions;

namespace GUGiK.PZGiK.Gml;

public static partial class OsobaRules
{
    public static void Apply(
         OsobaValid v,
         bool wymagajImieINazwiskoPesel)
    {
        ArgumentNullException.ThrowIfNull(v);

        OsobaDoKontaktuRules.Apply(v, wymagajImieINazwiskoPesel);

        ValidatePesel(v, wymagajImieINazwiskoPesel);
    }

    private static void ValidatePesel(OsobaValid v, bool required)
    {
        var pesel = v.Pesel.Value;

        if (string.IsNullOrWhiteSpace(pesel))
        {
            if (required)
            {
                v.Pesel.SetFail("Brak numeru PESEL.", CodeValidation.MissingData);
            }

            return;
        }

        if (CommonRegexPatterns.IsValidPesel(pesel))
        {
            v.Pesel.SetPass();
        }
        else
        {
            v.Pesel.SetFail("Nieprawidłowy format numeru PESEL.", CodeValidation.InvalidFormat);
        }
    }
}

using System;

namespace GUGiK.PZGiK.Gml;

public class OsobaDoKontaktuRules
{
    public static void Apply(
        OsobaDoKontaktuValid v,
        bool wymagajImieINazwisko)
    {
        ArgumentNullException.ThrowIfNull(v);

        if (wymagajImieINazwisko)
        {
            if (v.Imie.Value?.HasValue() == true)
            {
                v.Imie.SetPass();
            }
            else
            {
                v.Imie.SetFail(
                    "Nie podano imienia.",
                    CodeValidation.MissingData);
            }

            if (v.Nazwisko.Value?.HasValue() == true)
            {
                v.Nazwisko.SetPass();
            }
            else
            {
                v.Nazwisko.SetFail(
                    "Nie podano nazwiska.",
                    CodeValidation.MissingData);
            }
        }
        else
        {
            if (v.Imie.Value?.HasValue() == true)
            {
                v.Imie.SetPass();
            }

            if (v.Nazwisko.Value?.HasValue() == true)
            {
                v.Nazwisko.SetPass();
            }
        }

        if (v.Email.Value?.HasValue() == true)
        {
            if (CommonRegexPatterns.IsValidEmail(v.Email.Value))
            {
                v.Email.SetPass();
            }
            else
            {
                v.Email.SetFail(
                    "Nieprawidłowy format adresu email.",
                    CodeValidation.InvalidData);
            }
        }

        if (v.NrTelefonu.Value?.HasValue() == true)
        {
            if (CommonRegexPatterns.IsValidTel(v.NrTelefonu.Value))
            {
                v.NrTelefonu.SetPass();
            }
            else
            {
                v.NrTelefonu.SetFail(
                    "Nieprawidłowy format numeru telefonu.",
                    CodeValidation.InvalidData);
            }
        }
    }
}

using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1ValidationHandler
    : IValidationHandler<WniosekP1Validation, WniosekP1Valid>
{
    public Task<WniosekP1Valid> Handle(WniosekP1Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP1Valid v = validation.Valid;

        if (v.RodzajMapy.Value is null)
        {
            v.RodzajMapy.SetFail("Brak rodzaju mapu.", CodeValidation.MissingData);
        }
        else
        {
            v.RodzajMapy.SetPass();
        }

        if (v.PostacMapy.Value is null)
        {
            v.PostacMapy.SetFail("Brak postaci mapy.", CodeValidation.MissingData);
        }
        else if (v.PostacMapy.Value == WniosekP1PostacMapy.Drukowana)
        {
            if (v.FormatWydrukuMapy.Value is null)
            {
                v.FormatWydrukuMapy.SetFail("Brak formatu wydruku mapy.", CodeValidation.MissingData);
            }
            else
            {
                v.FormatWydrukuMapy.SetPass();
            }

            if (v.KolorystykaWydrukuMapy.Value is null)
            {
                v.KolorystykaWydrukuMapy.SetFail("Brak kolorystyki wydruku mapy.", CodeValidation.MissingData);
            }
            else
            {
                v.KolorystykaWydrukuMapy.SetPass();
            }

            if (v.LiczbaEgzemplarzyMapyDrukowanej.Value is null)
            {
                v.LiczbaEgzemplarzyMapyDrukowanej.SetFail("Brak liczby egzemplarzy.", CodeValidation.MissingData);
            }
            else if (v.LiczbaEgzemplarzyMapyDrukowanej.Value < 1 ||
                     v.LiczbaEgzemplarzyMapyDrukowanej.Value > 100)
            {
                v.LiczbaEgzemplarzyMapyDrukowanej.SetFail("Liczba egzemplarzy musi mieścić się w zakresie od 1 do 100.", CodeValidation.InvalidData);
            }
            else
            {
                v.LiczbaEgzemplarzyMapyDrukowanej.SetPass();
            }

            v.PostacMapy.SetPass();
        }
        else
        {
            if (v.LiczbaEgzemplarzyMapyDrukowanej.Value > 0)
            {
                v.LiczbaEgzemplarzyMapyDrukowanej.SetFail("Liczba egzemplarzy może tylko wystąpić dla postaci drukowanej.", CodeValidation.InvalidData);
            }

            v.PostacMapy.SetPass();
        }

        if (v.SkalaMapy.Value is null)
        {
            v.SkalaMapy.SetFail("Brak skali mapy.", CodeValidation.MissingData);
        }
        else
        {
            v.SkalaMapy.SetPass();
        }

        DaneIdentyfikujaceObszarRules.Apply(v.DaneIdentyfikujaceObszar);

        if (v.DodatkoweWyjasnienia.Value is not null)
        {
            v.DodatkoweWyjasnienia.SetPass();
        }

        v.SetStatus();

        return Task.FromResult(v);
    }
}

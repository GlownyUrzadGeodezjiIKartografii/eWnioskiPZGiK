using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4ValidationHandler
    : IValidationHandler<WniosekP4Validation, WniosekP4Valid>
{
    public Task<WniosekP4Valid> Handle(WniosekP4Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP4Valid v = validation.Valid;

        if (v.ZakresBazy.Value is null)
        {
            v.ZakresBazy.SetFail(
                "Brak wskazanego zakresu bazy danych.",
                CodeValidation.MissingData);
        }
        else
        {
            if (v.WybraneZbiory.Value.Count > 8)
            {
                v.WybraneZbiory.SetFail(
                    "Przekroczono maksymalną liczbę wybranych zbiorów BDOT500. Dozwolone jest maksymalnie 8 pozycji.",
                    CodeValidation.ExceededCardinality);
            }
            else if (v.ZakresBazy.Value ==
                     WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych)
            {
                if (v.WybraneZbiory.Value.Count == 0)
                {
                    v.WybraneZbiory.SetFail(
                        "Brak wybranego zbioru bazy danych BDOT500.",
                        CodeValidation.MissingData);
                }
                else
                {
                    v.WybraneZbiory.SetPassForItems();
                }
            }
            else if (v.WybraneZbiory.Value.Count > 0)
            {
                v.WybraneZbiory.SetPassForItems();
            }

            v.ZakresBazy.SetPass();
        }

        DaneIdentyfikujaceObszarRules.Apply(v.DaneIdentyfikujaceObszar);

        if (v.DodatkoweWyjasnienia.Value?.HasValue() == true)
        {
            v.DodatkoweWyjasnienia.SetPass();
        }

        v.SetStatus();

        return Task.FromResult(v);
    }
}

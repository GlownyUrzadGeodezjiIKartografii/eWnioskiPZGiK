using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3ValidationHandler
    : IValidationHandler<WniosekP3Validation, WniosekP3Valid>
{
    public Task<WniosekP3Valid> Handle(WniosekP3Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP3Valid v = validation.Valid;


        if (v.ZakresBazy.Value is null)
        {
            v.ZakresBazy.SetFail(
                "Brak wskazanego zakresu bazy danych.",
                CodeValidation.MissingData);
        }
        else
        {
            if (v.WybraneKlasy.Value.Count > 10)
            {
                v.WybraneKlasy.SetFail(
                    "Przekroczono maksymalną liczbę wybranych klas obiektów GESUT. Dozwolone jest maksymalnie 10 pozycji.",
                    CodeValidation.ExceededCardinality);
            }
            else if (v.ZakresBazy.Value ==
                     WniosekP3ZakresBazyGESUT.WybraneKlasy)
            {
                if (v.WybraneKlasy.Value.Count == 0)
                {
                    v.WybraneKlasy.SetFail(
                        "Brak wybranych klas obiektów bazy danych GESUT.",
                        CodeValidation.MissingData);
                }
                else
                {
                    v.WybraneKlasy.SetPassForItems();
                }
            }
            else if (v.WybraneKlasy.Value.Count > 0)
            {
                v.WybraneKlasy.SetPassForItems();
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

using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6ValidationHandler
    : IValidationHandler<WniosekP6Validation, WniosekP6Valid>
{
    public Task<WniosekP6Valid> Handle(WniosekP6Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP6Valid v = validation.Valid;

        if (v.ZakresyMaterialow.Value.Count == 0)
        {
            v.ZakresyMaterialow.SetFail(
                "Brak wybranego zakresu materiałów.",
                CodeValidation.MissingData);
        }
        else if (v.ZakresyMaterialow.Value.Count > 2)
        {
            v.ZakresyMaterialow.SetFail(
                "Przekroczono maksymalną liczbę zakresów materiałów. Dozwolone są maksymalnie 2 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            if (v.ZakresyMaterialow.Value
                .Select(s => s.Value)
                .Contains(WniosekP6ZakresMaterialu.InneNiewymienione))
            {
                if (string.IsNullOrWhiteSpace(v.InneNiewymienione.Value))
                {
                    v.InneNiewymienione.SetFail(
                        "Brak - innych niewymienionych.",
                        CodeValidation.MissingData);
                }
                else
                {
                    v.InneNiewymienione.SetPass();
                }
            }

            v.ZakresyMaterialow.SetPassForItems();
        }

        if (v.InneNiewymienione.Value is not null)
        {
            if (v.ZakresyMaterialow.Value
                .Select(s => s.Value)
                .Contains(WniosekP6ZakresMaterialu.InneNiewymienione) == false)
            {
                v.InneNiewymienione.SetFail("Brak zdefiniowanego zakresu InneNiewymienione.", CodeValidation.MissingData);
                v.ZakresyMaterialow.SetFail("Brak zdefiniowanego zakresu InneNiewymienione.", CodeValidation.MissingData);
            }
            else
            {
                v.InneNiewymienione.SetPass();
            }
        }

        if (v.PostacMaterialow.Value.Count == 0)
        {
            v.PostacMaterialow.SetFail(
                "Brak wybranej postaci materiałów.",
                CodeValidation.MissingData);
        }
        else if (v.PostacMaterialow.Value.Count > 2)
        {
            v.PostacMaterialow.SetFail(
                "Przekroczono maksymalną liczbę postaci materiałów. Dozwolone są maksymalnie 2 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            if (v.PostacMaterialow.Value
                .Select(s => s.Value)
                .Contains(WniosekP6PostacMaterialu.Drukowana))
            {
                if (v.LiczbaEgzemplarzy.Value is null)
                {
                    v.LiczbaEgzemplarzy.SetFail("Brak liczby egzemplarzy.", CodeValidation.MissingData);
                }
                else if (v.LiczbaEgzemplarzy.Value < 1 ||
                         v.LiczbaEgzemplarzy.Value > 100)
                {
                    v.LiczbaEgzemplarzy.SetFail("Liczba egzemplarzy musi mieścić się w zakresie od 1 do 100.", CodeValidation.InvalidData);
                }
                else
                {
                    v.LiczbaEgzemplarzy.SetPass();
                }
            }

            v.PostacMaterialow.SetPassForItems();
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

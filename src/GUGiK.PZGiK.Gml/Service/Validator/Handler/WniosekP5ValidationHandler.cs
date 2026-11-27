using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5ValidationHandler
    : IValidationHandler<WniosekP5Validation, WniosekP5Valid>
{
    private static bool CzyWymaganyInteresWnioskodawcy(WniosekP5Valid v)
    {
        foreach (var item in v.KopieRejestrow.Value)
        {
            switch (item.Value)
            {
                case WniosekP5KopiaRejestru.Budynkow:
                case WniosekP5KopiaRejestru.Lokali:
                    return true;

                case WniosekP5KopiaRejestru.Gruntow:
                    if (v.ZakresRejestru.Value ==
                        WniosekP5ZakresRejestru.WPelnymZakresie)
                    {
                        return true;
                    }

                    break;
            }
        }

        if (v.KopieKartotek.Value.Count > 0)
        {
            return true;
        }

        foreach (var item in v.WykazySkorowidze.Value)
        {
            if (item.Value == WniosekP5WykazSkorowidz.PodmiotowEGiB)
            {
                return true;
            }
        }

        return false;
    }

    public Task<WniosekP5Valid> Handle(WniosekP5Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP5Valid v = validation.Valid;

        if (v.KopieRejestrow.Value.Count == 0 &&
            v.KopieKartotek.Value.Count == 0 &&
            v.WykazySkorowidze.Value.Count == 0)
        {
            v.KopieRejestrow.SetFail("Brak wybranej kopii rejestru.", CodeValidation.MissingData);
            v.KopieKartotek.SetFail("Brak wybranej kopii kartoteki.", CodeValidation.MissingData);
            v.WykazySkorowidze.SetFail("Brak wybranego wykazu/skorowidza.", CodeValidation.MissingData);
        }

        if (v.KopieRejestrow.Value.Count > 3)
        {
            v.KopieRejestrow.SetFail(
                "Przekroczono maksymalną liczbę kopii rejestrów. Dozwolone są maksymalnie 3 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else if (v.KopieRejestrow.Value.Count > 0)
        {
            if (v.KopieRejestrow.Value
                .Select(s => s.Value)
                .Contains(WniosekP5KopiaRejestru.Gruntow))
            {
                if (v.ZakresRejestru.Value is null)
                {
                    v.ZakresRejestru.SetFail(
                        "Brak wskazanego zakresu gruntów.",
                        CodeValidation.MissingData);
                }
                else
                {
                    v.ZakresRejestru.SetPass();
                }
            }

            v.KopieRejestrow.SetPassForItems();
        }

        if (v.KopieKartotek.Value.Count > 2)
        {
            v.KopieKartotek.SetFail(
                "Przekroczono maksymalną liczbę kopii kartotek. Dozwolone są maksymalnie 2 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else if (v.KopieKartotek.Value.Count > 0)
        {
            v.KopieKartotek.SetPassForItems();
        }

        if (v.WykazySkorowidze.Value.Count > 2)
        {
            v.WykazySkorowidze.SetFail(
                "Przekroczono maksymalną liczbę wykazów/skorowidzów. Dozwolone są maksymalnie 2 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else if (v.WykazySkorowidze.Value.Count > 0)
        {
            v.WykazySkorowidze.SetPassForItems();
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
            v.PostacMaterialow.SetPassForItems();
        }

        var wymaganyInteresWnioskodawcy = CzyWymaganyInteresWnioskodawcy(v);

        if (v.WnioskodawcaInteres.Value is null)
        {
            if (wymaganyInteresWnioskodawcy)
            {
                v.WnioskodawcaInteres.SetFail(
                    "Brak informacji o interesie wnioskodawcy.",
                    CodeValidation.MissingData);
            }
        }
        else
        {
            if (v.WnioskodawcaInteres.Value ==
                WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
            {
                var interesPrawnyPoprawny = true;

                if (string.IsNullOrWhiteSpace(v.InteresPrawnyWynikajacyZ.Value))
                {
                    v.InteresPrawnyWynikajacyZ.SetFail(
                        "Brak wykazanego interesu prawnego wynikającego z aktu prawnego.",
                        CodeValidation.MissingData);

                    interesPrawnyPoprawny = false;
                }
                else
                {
                    v.InteresPrawnyWynikajacyZ.SetPass();
                }

                if (string.IsNullOrWhiteSpace(v.InteresPrawnyWZwiazkuZ.Value))
                {
                    v.InteresPrawnyWZwiazkuZ.SetFail(
                        "Brak wykazanego interesu prawnego w związku z okolicznościami.",
                        CodeValidation.MissingData);

                    interesPrawnyPoprawny = false;
                }
                else
                {
                    v.InteresPrawnyWZwiazkuZ.SetPass();
                }

                if (interesPrawnyPoprawny)
                {
                    v.WnioskodawcaInteres.SetPass();
                }
                else
                {
                    v.WnioskodawcaInteres.SetFail(
                        "Interes prawny w dostępie do danych wymaga wskazania aktu prawnego oraz okoliczności.",
                        CodeValidation.MissingData);
                }
            }
            else
            {
                v.WnioskodawcaInteres.SetPass();
            }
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

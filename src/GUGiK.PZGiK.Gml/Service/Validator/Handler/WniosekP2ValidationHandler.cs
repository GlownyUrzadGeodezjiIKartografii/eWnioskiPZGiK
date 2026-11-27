using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2ValidationHandler
    : IValidationHandler<WniosekP2Validation, WniosekP2Valid>
{
    private static bool CzyWymaganyInteresWnioskodawcy(WniosekP2Valid v)
    {
        if (v.ZbiorDanych.Value is
            WniosekP2ZbiorDanychEGiB.PelnyZbiorDanychPrzedmiotoweIPodmiotowe
            or WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe
            or WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe)
        {
            return true;
        }

        foreach (var item in v.WybraneObiekty.Value)
        {
            switch (item.Value)
            {
                case WniosekP2WybranyObiektEGiB.PodmiotyWykazaneWEGiB:
                case WniosekP2WybranyObiektEGiB.Lokale:
                    return true;

                case WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne:
                    if (v.ZakresDzialkiEwidencyjne.Value is
                        WniosekP2ZakresEGiB.PelnaInformacja
                        or WniosekP2ZakresEGiB.TylkoDaneOpisowe)
                    {
                        return true;
                    }

                    break;

                case WniosekP2WybranyObiektEGiB.Budynki:
                    if (v.ZakresBudynki.Value is
                        WniosekP2ZakresEGiB.PelnaInformacja
                        or WniosekP2ZakresEGiB.TylkoDaneOpisowe)
                    {
                        return true;
                    }

                    break;
            }
        }

        return false;
    }

    public Task<WniosekP2Valid> Handle(WniosekP2Validation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekP2Valid v = validation.Valid;

        if (v.ZbiorDanych.Value is null)
        {
            v.ZbiorDanych.SetFail("Brak wskazanego zbioru danych.", CodeValidation.MissingData);
        }
        else
        {
            v.ZbiorDanych.SetPass();
        }

        if (v.WybraneObiekty.Value.Count == 0)
        {
            v.WybraneObiekty.SetFail("Brak wskazanych wybranych obiektów zbioru danych EGiB.", CodeValidation.MissingData);
        }
        else if (v.WybraneObiekty.Value.Count > 8)
        {
            v.WybraneObiekty.SetFail(
                "Przekroczono maksymalną liczbę wybranych obiektów. Dozwolone jest maksymalnie 8 pozycji.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            foreach (var fv in v.WybraneObiekty.Value)
            {
                switch (fv.Value)
                {
                    case WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne:
                        {
                            if (v.ZakresDzialkiEwidencyjne.Value is null)
                            {
                                v.ZakresDzialkiEwidencyjne.SetFail(
                                    "Brak wskazanego zakresu działek ewidencyjnych.",
                                    CodeValidation.MissingData);

                                fv.SetFail(
                                    "Brak wskazanego zakresu działek ewidencyjnych.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                v.ZakresDzialkiEwidencyjne.SetPass();

                                fv.SetPass();
                            }

                            break;
                        }

                    case WniosekP2WybranyObiektEGiB.Budynki:
                        {
                            if (v.ZakresBudynki.Value is null)
                            {
                                v.ZakresBudynki.SetFail(
                                    "Brak wskazanego zakresu budynków.",
                                    CodeValidation.MissingData);

                                fv.SetFail(
                                    "Brak wskazanego zakresu budynków.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                v.ZakresBudynki.SetPass();

                                fv.SetPass();
                            }

                            break;
                        }

                    default:
                        {
                            fv.SetPass();
                            break;
                        }
                }
            }

            v.WybraneObiekty.SetStatus();
        }

        var wymaganyInteresWnioskodawcy = CzyWymaganyInteresWnioskodawcy(v);

        if (wymaganyInteresWnioskodawcy)
        {
            if (v.WnioskodawcaInteres.Value is null)
            {
                v.WnioskodawcaInteres.SetFail(
                    "Brak informacji o interesie wnioskodawcy.",
                    CodeValidation.MissingData);
            }
            else if (v.WnioskodawcaInteres.Value ==
                     WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
            {
                var poprawny = true;

                if (string.IsNullOrWhiteSpace(v.InteresPrawnyWynikajacyZ.Value))
                {
                    v.InteresPrawnyWynikajacyZ.SetFail(
                        "Brak wykazanego interesu prawnego wynikającego z aktu prawnego.",
                        CodeValidation.MissingData);

                    poprawny = false;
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

                    poprawny = false;
                }
                else
                {
                    v.InteresPrawnyWZwiazkuZ.SetPass();
                }

                if (poprawny)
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

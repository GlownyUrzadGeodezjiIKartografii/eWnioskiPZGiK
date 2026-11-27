namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPValidationHandler
    : IValidationHandler<WniosekPValidation, WniosekPValid>
{
    private readonly IMessageBus _bus;

    public WniosekPValidationHandler()
        : this(new MessageBus())
    {
    }
    public WniosekPValidationHandler(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public async Task<WniosekPValid> Handle(WniosekPValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekPValid v = validation.Valid;

        if (v.Wnioskodawca.Value is null)
        {
            v.Wnioskodawca.SetFail("Brak wnioskodawcy.", CodeValidation.MissingData);
        }
        else
        {
            await _bus.SendAsync(new WnioskodawcaValidation(v.Wnioskodawca.Value))
                .ConfigureAwait(false);

            v.Wnioskodawca.SetStatus();
        }

        if (v.OznaczenieWniosku.Value?.HasValue() == true)
        {
            v.OznaczenieWniosku.SetPass();
        }

        if (v.Data.Value is null)
        {
            v.Data.SetFail("Brak daty wniosku.", CodeValidation.MissingData);
        }
        else
        {
            v.Data.SetPass();
        }

        if (v.AdresatWniosku.Value is null)
        {
            v.AdresatWniosku.SetFail("Brak adresata wniosku.", CodeValidation.MissingData);
        }
        else
        {
            await _bus.SendAsync(new AdresatWnioskuValidation(v.AdresatWniosku.Value))
                .ConfigureAwait(false);

            v.AdresatWniosku.SetStatus();
        }

        if (v.OznaczenieKancelaryjne.Value?.HasValue() == true)
        {
            v.OznaczenieKancelaryjne.SetPass();
        }

        if (v.WnioskiP1.Value is not null && v.WnioskiP1.Value.Count > 0)
        {
            foreach (var wniosekP1 in v.WnioskiP1.Value)
            {
                if (wniosekP1.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP1Validation(wniosekP1.Value))
                    .ConfigureAwait(false);

                wniosekP1.SetStatus();
            }

            v.WnioskiP1.SetStatus();
        }

        if (v.WnioskiP2.Value is not null && v.WnioskiP2.Value.Count > 0)
        {
            foreach (var wniosekP2 in v.WnioskiP2.Value)
            {
                if (wniosekP2.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP2Validation(wniosekP2.Value))
                    .ConfigureAwait(false);

                wniosekP2.SetStatus();
            }

            v.WnioskiP2.SetStatus();
        }

        if (v.WnioskiP3.Value is not null && v.WnioskiP3.Value.Count > 0)
        {
            foreach (var wniosekP3 in v.WnioskiP3.Value)
            {
                if (wniosekP3.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP3Validation(wniosekP3.Value))
                    .ConfigureAwait(false);

                wniosekP3.SetStatus();
            }

            v.WnioskiP3.SetStatus();
        }

        if (v.WnioskiP4.Value is not null && v.WnioskiP4.Value.Count > 0)
        {
            foreach (var wniosekP4 in v.WnioskiP4.Value)
            {
                if (wniosekP4.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP4Validation(wniosekP4.Value))
                    .ConfigureAwait(false);

                wniosekP4.SetStatus();
            }

            v.WnioskiP4.SetStatus();
        }

        if (v.WnioskiP5.Value is not null && v.WnioskiP5.Value.Count > 0)
        {
            foreach (var wniosekP5 in v.WnioskiP5.Value)
            {
                if (wniosekP5.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP5Validation(wniosekP5.Value))
                    .ConfigureAwait(false);

                wniosekP5.SetStatus();
            }

            v.WnioskiP5.SetStatus();
        }

        if (v.WnioskiP6.Value is not null && v.WnioskiP6.Value.Count > 0)
        {
            foreach (var wniosekP6 in v.WnioskiP6.Value)
            {
                if (wniosekP6.Value is null)
                {
                    continue;
                }

                await _bus.SendAsync(new WniosekP6Validation(wniosekP6.Value))
                    .ConfigureAwait(false);

                wniosekP6.SetStatus();
            }

            v.WnioskiP6.SetStatus();
        }

        bool HasP1() => v.WnioskiP1.Value is { Count: > 0 };
        bool HasP2() => v.WnioskiP2.Value is { Count: > 0 };
        bool HasP3() => v.WnioskiP3.Value is { Count: > 0 };
        bool HasP4() => v.WnioskiP4.Value is { Count: > 0 };
        bool HasP5() => v.WnioskiP5.Value is { Count: > 0 };
        bool HasP6() => v.WnioskiP6.Value is { Count: > 0 };

        bool HasMaterial(WniosekPOkreslenieMaterialow material) =>
            v.OkreslenieMaterialow.Value?.Any(x => x.Value == material) == true;

        bool hasAnyP =
            HasP1() ||
            HasP2() ||
            HasP3() ||
            HasP4() ||
            HasP5() ||
            HasP6();

        bool hasMaterials =
            v.OkreslenieMaterialow.Value is { Count: > 0 };

        bool exceededCardinality =
            v.OkreslenieMaterialow.Value is { Count: > 6 };

        if (!hasMaterials)
        {
            v.OkreslenieMaterialow.SetFail(
                "Brak określenia materiałów.",
                CodeValidation.MissingData);

            if (!hasAnyP)
            {
                const string message =
                    "Co najmniej jeden z wniosków P1-P6 musi być dołączony.";

                v.WnioskiP1.SetFail(message, CodeValidation.MissingData);
                v.WnioskiP2.SetFail(message, CodeValidation.MissingData);
                v.WnioskiP3.SetFail(message, CodeValidation.MissingData);
                v.WnioskiP4.SetFail(message, CodeValidation.MissingData);
                v.WnioskiP5.SetFail(message, CodeValidation.MissingData);
                v.WnioskiP6.SetFail(message, CodeValidation.MissingData);
            }
        }
        else
        {
            if (exceededCardinality)
            {
                v.OkreslenieMaterialow.SetFail(
                    "Przekroczono maksymalną liczbę elementów „Określenie materiałów”. Dozwolone jest maksymalnie 6 pozycji.",
                    CodeValidation.ExceededCardinality);
            }

            foreach (var fv in v.OkreslenieMaterialow.Value)
            {
                switch (fv.Value)
                {
                    case WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow:
                        {
                            if (!HasP1())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P1.",
                                    CodeValidation.MissingData);

                                v.WnioskiP1.SetFail(
                                    "Brak wniosku P1.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    case WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow:
                        {
                            if (!HasP2())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P2.",
                                    CodeValidation.MissingData);

                                v.WnioskiP2.SetFail(
                                    "Brak wniosku P2.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    case WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu:
                        {
                            if (!HasP3())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P3.",
                                    CodeValidation.MissingData);

                                v.WnioskiP3.SetFail(
                                    "Brak wniosku P3.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    case WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych:
                        {
                            if (!HasP4())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P4.",
                                    CodeValidation.MissingData);

                                v.WnioskiP4.SetFail(
                                    "Brak wniosku P4.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    case WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB:
                        {
                            if (!HasP5())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P5.",
                                    CodeValidation.MissingData);

                                v.WnioskiP5.SetFail(
                                    "Brak wniosku P5.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    case WniosekPOkreslenieMaterialow.InneMaterialy:
                        {
                            if (!HasP6())
                            {
                                fv.Validation.SetFail(
                                    "Dla wybranego materiału wymagany jest wniosek P6.",
                                    CodeValidation.MissingData);

                                v.WnioskiP6.SetFail(
                                    "Brak wniosku P6.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                fv.Validation.SetPass();
                            }

                            break;
                        }

                    default:
                        {
                            fv.Validation.SetFail(
                                "Nieprawidłowa wartość określenia materiałów.",
                                CodeValidation.InvalidData);

                            break;
                        }
                }
            }

            if (HasP1() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .MapaZasadniczaLubEwidencjiGruntowIBudynkow))
            {
                v.WnioskiP1.SetFail(
                    "Wniosek P1 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (HasP2() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .BazaDanychEwidencjiGruntowIBudynkow))
            {
                v.WnioskiP2.SetFail(
                    "Wniosek P2 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (HasP3() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu))
            {
                v.WnioskiP3.SetFail(
                    "Wniosek P3 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (HasP4() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .BazaDanychObiektowTopograficznych))
            {
                v.WnioskiP4.SetFail(
                    "Wniosek P4 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (HasP5() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .RaportyTworzoneNaPodstawieBazyDanychEGiB))
            {
                v.WnioskiP5.SetFail(
                    "Wniosek P5 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (HasP6() &&
                !HasMaterial(
                    WniosekPOkreslenieMaterialow
                        .InneMaterialy))
            {
                v.WnioskiP6.SetFail(
                    "Wniosek P6 nie odpowiada żadnemu wskazanemu materiałowi.",
                    CodeValidation.InvalidData);
            }

            if (!exceededCardinality)
            {
                v.OkreslenieMaterialow.SetStatus();
            }
        }

        if (v.CelPobraniaMaterialow.Value is null)
        {
            v.CelPobraniaMaterialow.SetFail("Brak celu pobrania materiałów.", CodeValidation.MissingData);
        }
        else
        {
            v.CelPobraniaMaterialow.SetPass();
        }

        if (v.OsobaWyznaczonaDoKontaktu.Value is not null)
        {
            OsobaDoKontaktuRules.Apply(v.OsobaWyznaczonaDoKontaktu.Value, false);

            v.OsobaWyznaczonaDoKontaktu.SetStatus();
        }

        if (v.SposobyUdostepnienia.Value is null || v.SposobyUdostepnienia.Value.Count == 0)
        {
            v.SposobyUdostepnienia.SetFail(
                "Brak sposobu udostępnienia materiałów.",
                CodeValidation.MissingData);
        }
        else if (v.SposobyUdostepnienia.Value.Count > 7)
        {
            v.SposobyUdostepnienia.SetFail(
                "Przekroczono maksymalną liczbę sposobów udostępnienia. Dozwolone jest maksymalnie 7 pozycji.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            foreach (var fv in v.SposobyUdostepnienia.Value)
            {
                switch (fv.Value)
                {
                    case WniosekPSposobUdostepnienia.WysylkaNaAdresInny:
                        {
                            if (v.WysylkaNaAdresInny.Value is null)
                            {
                                v.WysylkaNaAdresInny.SetFail(
                                    "Brak innego adresu do wysyłki.",
                                    CodeValidation.MissingData);

                                fv.SetFail(
                                    "Brak innego adresu do wysyłki.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                await _bus.SendAsync(
                                        new AdresValidation(v.WysylkaNaAdresInny.Value))
                                    .ConfigureAwait(false);

                                v.WysylkaNaAdresInny.SetStatus();

                                fv.SetPass();
                            }

                            break;
                        }

                    case WniosekPSposobUdostepnienia.WysylkaEmail:
                        {
                            if (string.IsNullOrWhiteSpace(v.EmailDoWysylki.Value))
                            {
                                v.EmailDoWysylki.SetFail(
                                    "Brak adresu e-mail do wysyłki.",
                                    CodeValidation.MissingData);

                                fv.SetFail(
                                    "Brak adresu e-mail do wysyłki.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                if (CommonRegexPatterns.IsValidEmail(v.EmailDoWysylki.Value))
                                {
                                    v.EmailDoWysylki.SetPass();

                                    fv.SetPass();
                                }
                                else
                                {
                                    v.EmailDoWysylki.SetFail(
                                        "Nieprawidłowy format adresu email.",
                                        CodeValidation.InvalidData);

                                    fv.SetFail(
                                        "Nieprawidłowy format adresu email.",
                                        CodeValidation.InvalidData);
                                }
                            }

                            break;
                        }

                    case WniosekPSposobUdostepnienia.InnySposobOdbioru:
                        {
                            if (string.IsNullOrWhiteSpace(v.InnySposobOdbioru.Value))
                            {
                                v.InnySposobOdbioru.SetFail(
                                    "Brak określenia innego sposobu odbioru.",
                                    CodeValidation.MissingData);

                                fv.SetFail(
                                 "Brak określenia innego sosobu odbioru.",
                                 CodeValidation.MissingData);
                            }
                            else
                            {
                                v.InnySposobOdbioru.SetPass();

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

            v.SposobyUdostepnienia.SetStatus();
        }

        if (v.DodatkoweWyjasnienia.Value is not null)
        {
            v.DodatkoweWyjasnienia.SetPass();
        }

        v.SetStatus();

        return v;
    }
}

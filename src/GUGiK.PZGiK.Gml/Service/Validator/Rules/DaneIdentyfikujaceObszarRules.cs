using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public static class DaneIdentyfikujaceObszarRules
{
    public static void Apply(PropertyValid<WniosekP1DaneIdentyfikujaceObszarValid> fv)
    {
        var v = fv.Value;

        if (v is null)
        {
            fv.SetFail("Brak danych identyfikujących obszar.", CodeValidation.MissingData);
            return;
        }

        var rodzaj = v.RodzajDanychIdentyfikujacychObszar;
        var godlo = v.GodloArkuszaMapy;

        var jpk = v.JednostkiPodzialuTerytKraju;
        var jpEGiB = v.JednostkiPodzialuDlaCelowEGiB;
        var wspolrzedne2000 = v.WspolrzedneWielokataWUkl2000;
        var wspolrzedneInnym = v.WspolrzedneWielokataWUklInnym;
        var obszar2000 = v.ObszarOkreslonyWektorowoWUkl2000;
        var obszarInnym = v.ObszarOkreslonyWektorowoWUklInnym;

        if (rodzaj.Value is null)
        {
            rodzaj.SetFail("Rodzaj danych identyfikujących obszar jest wymagany.", CodeValidation.MissingData);

            if (jpk.Value.Count == 0 &&
                jpEGiB.Value.Count == 0 &&
                wspolrzedne2000.Value is null &&
                wspolrzedneInnym.Value is null &&
                obszar2000.Value is null &&
                obszarInnym.Value is null)
            {
                jpk.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                jpEGiB.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                wspolrzedne2000.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                wspolrzedneInnym.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                obszar2000.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                obszarInnym.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
            }
        }
        else
        {
            switch (rodzaj.Value)
            {
                case WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju:
                    {
                        if (jpk.Value.Count == 0)
                        {
                            jpk.SetFail("Pole JednostkiPodzialuTerytKraju jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuTerytorialnegoKraju.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuTerytKraju(jpk);
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB:
                    {
                        if (jpEGiB.Value.Count == 0)
                        {
                            jpEGiB.SetFail("Pole JednostkiPodzialuDlaCelowEGiB jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuDlaCelowEGiB.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuDlaCelowEGiBWniosekP12346(jpEGiB);
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.GodloArkuszaMapy:
                    {
                        if (godlo.Value?.HasValue() != true)
                        {
                            godlo.SetFail("Pole GodloArkuszaMapy jest wymagane, gdy rodzaj danych identyfikujących obszar to GodloArkuszaMapy.", CodeValidation.MissingData);
                        }
                        else
                        {
                            godlo.SetPass();
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000:
                    {
                        if (IsMissingGeometry(wspolrzedne2000.Value))
                        {
                            wspolrzedne2000.SetFail(
                                "Pole WspolrzedneWielokataWUkl2000 jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(wspolrzedne2000.Value))
                        {
                            SetInvalidGeometry(
                                wspolrzedne2000,
                                nameof(WniosekP1DaneIdentyfikujaceObszarValid.WspolrzedneWielokataWUkl2000));
                        }
                        else
                        {
                            wspolrzedne2000.SetPass();
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUklInnym:
                    {
                        if (IsMissingGeometry(wspolrzedneInnym.Value))
                        {
                            wspolrzedneInnym.SetFail(
                                "Pole WspolrzedneWielokataWUklInnym jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(wspolrzedneInnym.Value))
                        {
                            SetInvalidGeometry(
                                wspolrzedneInnym,
                                nameof(WniosekP1DaneIdentyfikujaceObszarValid.WspolrzedneWielokataWUklInnym));
                        }
                        else
                        {
                            wspolrzedneInnym.SetPass();
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuGraficznym:
                    {
                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUkl2000:
                    {
                        if (IsMissingGeometry(obszar2000.Value))
                        {
                            obszar2000.SetFail(
                                "Pole ObszarOkreslonyWZalacznikuWektorowymWUkl2000 jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(obszar2000.Value))
                        {
                            SetInvalidGeometry(
                                obszar2000,
                                nameof(WniosekP1DaneIdentyfikujaceObszarValid.ObszarOkreslonyWektorowoWUkl2000));
                        }
                        else
                        {
                            obszar2000.SetPass();
                        }

                        break;
                    }

                case WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym:
                    {
                        if (IsMissingGeometry(obszarInnym.Value))
                        {
                            obszarInnym.SetFail(
                                "Pole ObszarOkreslonyWZalacznikuWektorowymWUklInnym jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(obszarInnym.Value))
                        {
                            SetInvalidGeometry(
                                obszarInnym,
                                nameof(WniosekP1DaneIdentyfikujaceObszarValid.ObszarOkreslonyWektorowoWUklInnym));
                        }
                        else
                        {
                            obszarInnym.SetPass();
                        }

                        break;
                    }

                default:
                    break;
            }

            rodzaj.SetPass();
        }

        fv.SetStatus();
    }
    public static void Apply(PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid> fv)
    {
        var v = fv.Value;

        if (v is null)
        {
            fv.SetFail("Brak danych identyfikujących obszar.", CodeValidation.MissingData);
            return;
        }

        var rodzaj = v.RodzajDanychIdentyfikujacychObszar;

        var jpk = v.JednostkiPodzialuTerytKraju;
        var jpEGiB = v.JednostkiPodzialuDlaCelowEGiB;
        var wspolrzedne2000 = v.WspolrzedneWielokataWUkl2000;
        var wspolrzedneInnym = v.WspolrzedneWielokataWUklInnym;
        var obszar2000 = v.ObszarOkreslonyWektorowoWUkl2000;
        var obszarInnym = v.ObszarOkreslonyWektorowoWUklInnym;
    
        if (rodzaj.Value is null)
        {
            rodzaj.SetFail("Rodzaj danych identyfikujących obszar jest wymagany.", CodeValidation.MissingData);

            if (jpk.Value.Count == 0 &&
                jpEGiB.Value.Count == 0 &&
                wspolrzedne2000.Value is null &&
                wspolrzedneInnym.Value is null &&
                obszar2000.Value is null &&
                obszarInnym.Value is null)
            {
                jpk.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                jpEGiB.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                wspolrzedne2000.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                wspolrzedneInnym.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                obszar2000.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
                obszarInnym.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju, JednostkiPodzialuDlaCelowEGiB, WspolrzedneWielokataWUkl2000, WspolrzedneWielokataWUklInnym, ObszarOkreslonyWektorowoWUkl2000 lub ObszarOkreslonyWektorowoWUklInnym musi być wybrane.", CodeValidation.MissingData);
            }
        }
        else
        {
            switch (rodzaj.Value)
            {
                case WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju:
                    {
                        if (jpk.Value.Count == 0)
                        {
                            jpk.SetFail("Pole JednostkiPodzialuTerytKraju jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuTerytorialnegoKraju.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuTerytKraju(jpk);
                        }

                        break;
                    }

                case WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB:
                    {
                        if (jpEGiB.Value.Count == 0)
                        {
                            jpEGiB.SetFail("Pole JednostkiPodzialuDlaCelowEGiB jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuDlaCelowEGiB.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuDlaCelowEGiBWniosekP12346(jpEGiB);
                        }

                        break;
                    }

                case WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000:
                    {
                        if (IsMissingGeometry(wspolrzedne2000.Value))
                        {
                            wspolrzedne2000.SetFail(
                                "Pole WspolrzedneWielokataWUkl2000 jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(wspolrzedne2000.Value))
                        {
                            SetInvalidGeometry(
                                wspolrzedne2000,
                                nameof(WniosekP2346DaneIdentyfikujaceObszarValid.WspolrzedneWielokataWUkl2000));
                        }
                        else
                        {
                            wspolrzedne2000.SetPass();
                        }

                        break;
                    }

                case WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUklInnym:
                    {
                        if (IsMissingGeometry(wspolrzedneInnym.Value))
                        {
                            wspolrzedneInnym.SetFail(
                                "Pole WspolrzedneWielokataWUklInnym jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(wspolrzedneInnym.Value))
                        {
                            SetInvalidGeometry(
                                wspolrzedneInnym,
                                nameof(WniosekP2346DaneIdentyfikujaceObszarValid.WspolrzedneWielokataWUklInnym));
                        }
                        else
                        {
                            wspolrzedneInnym.SetPass();
                        }

                        break;
                    }

                case WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuGraficznym:
                    {
                        break;
                    }



                case WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUkl2000:
                    {
                        if (IsMissingGeometry(obszar2000.Value))
                        {
                            obszar2000.SetFail(
                                "Pole ObszarOkreslonyWZalacznikuWektorowymWUkl2000 jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(obszar2000.Value))
                        {
                            SetInvalidGeometry(
                                obszar2000,
                                nameof(WniosekP2346DaneIdentyfikujaceObszarValid.ObszarOkreslonyWektorowoWUkl2000));
                        }
                        else
                        {
                            obszar2000.SetPass();
                        }

                        break;
                    }

                case WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym:
                    {
                        if (IsMissingGeometry(obszarInnym.Value))
                        {
                            obszarInnym.SetFail(
                                "Pole ObszarOkreslonyWZalacznikuWektorowymWUklInnym jest wymagane.",
                                CodeValidation.MissingData);
                        }
                        else if (IsInvalidGeometry(obszarInnym.Value))
                        {
                            SetInvalidGeometry(
                                obszarInnym,
                                nameof(WniosekP2346DaneIdentyfikujaceObszarValid.ObszarOkreslonyWektorowoWUklInnym));
                        }
                        else
                        {
                            obszarInnym.SetPass();
                        }

                        break;
                    }

                default:
                    break;
            }

            rodzaj.SetPass();
        }

        fv.SetStatus();
    }
    public static void Apply(PropertyValid<WniosekP5DaneIdentyfikujaceObszarValid> fv)
    {
        var v = fv.Value;

        if (v is null)
        {
            fv.SetFail("Brak danych identyfikujących obszar.", CodeValidation.MissingData);
            return;
        }

        var rodzaj = v.RodzajDanychIdentyfikujacychObszar;

        var jpk = v.JednostkiPodzialuTerytKraju;
        var jpEGiB = v.JednostkiPodzialuDlaCelowEGiB;

        if (rodzaj.Value is null)
        {
            rodzaj.SetFail("Rodzaj danych identyfikujących obszar jest wymagany.", CodeValidation.MissingData);

            if (jpk.Value.Count == 0 && jpEGiB.Value.Count == 0)
            {
                jpk.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju lub JednostkiPodzialuDlaCelowEGiB musi być wybrane.", CodeValidation.MissingData);
                jpEGiB.SetFail("Co najmniej jedno z pól: JednostkiPodzialuTerytKraju lub JednostkiPodzialuDlaCelowEGiB musi być wybrane.", CodeValidation.MissingData);
            }
        }
        else
        {
            switch (rodzaj.Value)
            {
                case WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju:
                    {
                        if (jpk.Value.Count == 0)
                        {
                            jpk.SetFail("Pole JednostkiPodzialuTerytKraju jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuTerytorialnegoKraju.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuTerytKraju(jpk);
                        }
                        break;
                    }
                case WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB:
                    {
                        if (jpEGiB.Value.Count == 0)
                        {
                            jpEGiB.SetFail("Pole JednostkiPodzialuDlaCelowEGiB jest wymagane, gdy rodzaj danych identyfikujących obszar to JednostkiPodzialuDlaCelowEGiB.", CodeValidation.MissingData);
                        }
                        else
                        {
                            ValidateJednostkiPodzialuDlaCelowEGiBWniosekP5(jpEGiB);
                        }
                        break;
                    }
                default:
                    break;
            }

            rodzaj.SetPass();
        }

        if(v.DodatkoweWyjasnienia.Value?.HasValue() == true)
        {
            v.DodatkoweWyjasnienia.SetPass();
        }

        fv.SetStatus();
    }

    private static bool IsMissingGeometry(MultiPolygon? geometry)
    {
        return geometry is null;
    }
    private static bool IsInvalidGeometry(MultiPolygon? geometry)
    {
        return geometry is not null &&
               (geometry.IsEmpty ||
                !geometry.IsValid ||
                geometry.Area <= 0);
    }

    private static void SetInvalidGeometry(
        PropertyValid<MultiPolygon?> property,
        string fieldName)
    {
        var geometry = property.Value!;

        var message = geometry.IsEmpty
            ? $"Pole {fieldName} zawiera pustą geometrię."
            : geometry.Area <= 0
                ? $"Pole {fieldName} zawiera geometrię bez dodatniej powierzchni. Powierzchnia musi być większa od 0."
                : $"Pole {fieldName} zawiera geometrię niepoprawną topologicznie.";

        property.SetFail(message, CodeValidation.InvalidData);
    }

    private static void ValidateJednostkiPodzialuTerytKraju(ListPropertyValid<string> jpk)
    {
        if (jpk.Value.Count == 0)
        {
            jpk.SetFail("Pole JednostkiPodzialuTerytKraju jest wymagane.", CodeValidation.MissingData);
            return;
        }

        foreach (var item in jpk.Value)
        {
            if (TERYTRegexPatterns.IsValidJednostkaPodzialuTerytKrajuPowGmi(item.Value))
            {
                item.SetPass();
            }
            else
            {
                item.SetFail(
                    $"Nieprawidłowy identyfikator TERYT: {item.Value}. Wymagany format: powiat 4 cyfry albo gmina 7 cyfr.",
                    CodeValidation.InvalidFormat);
            }
        }

        jpk.SetStatus();
    }
    private static void ValidateJednostkiPodzialuDlaCelowEGiBWniosekP12346(ListPropertyValid<string> jpEGiB)
    {
        if (jpEGiB.Value.Count == 0)
        {
            jpEGiB.SetFail("Pole JednostkiPodzialuDlaCelowEGiB jest wymagane.", CodeValidation.MissingData);
            return;
        }

        foreach (var item in jpEGiB.Value)
        {
            if (EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP12346(item.Value))
            {
                item.SetPass();
            }
            else if(LegacyEGiBRegexPatterns.IsValidDzialka(item.Value))
            {
                item.SetWarning(
                    "Identyfikator działki jest zgodny ze starym wzorem identyfikatora działki ewidencyjnej.",
                    CodeValidation.InvalidData);
            }
            else
            {
                item.SetFail(
                    $"Nieprawidłowy identyfikator jednostki podziału dla celów EGiB: {item.Value}.",
                    CodeValidation.InvalidData);
            }
        }

        jpEGiB.SetStatus();
    }
    private static void ValidateJednostkiPodzialuDlaCelowEGiBWniosekP5(ListPropertyValid<string> jpEGiB)
    {
        if (jpEGiB.Value.Count == 0)
        {
            jpEGiB.SetFail("Pole JednostkiPodzialuDlaCelowEGiB jest wymagane.", CodeValidation.MissingData);
            return;
        }

        foreach (var item in jpEGiB.Value)
        {
            if (EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP5(item.Value))
            {
                item.SetPass();
            }
            else
            {
                item.SetFail(
                    $"Nieprawidłowy identyfikator jednostki podziału dla celów EGiB: {item.Value}.",
                    CodeValidation.InvalidData);
            }
        }

        jpEGiB.SetStatus();
    }
}

using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBValidationHandler
    : IValidationHandler<WniosekEGiBValidation, WniosekEGiBValid>
{
    private readonly IMessageBus _bus;

    public WniosekEGiBValidationHandler()
        : this(new MessageBus())
    {
    }
    public WniosekEGiBValidationHandler(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    private class DaneIdentyfikujaceNieruchomoscFlags
    {
        public bool Powiat { get; init; }

        public bool Gmina { get; init; }

        public bool Obreb { get; init; }

        public bool Adres { get; init; }

        public bool NrJednostkiRejestrowej { get; init; }

        public bool NumeryDzialek { get; init; }

        public bool NumeryBudynkow { get; init; }

        public bool NumeryLokali { get; init; }

        public bool NumeryKw { get; init; }

        public static DaneIdentyfikujaceNieruchomoscFlags Create(
            WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v)
        {
            return new DaneIdentyfikujaceNieruchomoscFlags
            {
                Powiat = v.Powiat.Value?.HasValue() == true,
                Gmina = v.Gmina.Value?.HasValue() == true,
                Obreb = v.Obreb.Value?.HasValue() == true,
                Adres = v.Adres.Value is not null,
                NrJednostkiRejestrowej = v.NrJednostkiRejestrowej.Value?.HasValue() == true,
                NumeryDzialek = v.NumeryDzialekEwidencyjnych.Value.Count > 0,
                NumeryBudynkow = v.NumeryBudynkow.Value.Count > 0,
                NumeryLokali = v.NumeryLokali.Value.Count > 0,
                NumeryKw = v.NumeryKw.Value.Count > 0
            };
        }
    }

    private sealed class DaneIdentyfikujaceNieruchomoscAnaliza
    {
        public int LiczbaPodanychObrebow { get; init; }

        public int LiczbaNumerow { get; init; }

        public int MaksLiczbaNumerowJednegoRodzaju { get; init; }

        public int LiczbaIdentyfikatorow { get; init; }

        public bool CzyMieszaneNumeryIIdentyfikatory => LiczbaNumerow > 0 && LiczbaIdentyfikatorow > 0;

        public int LiczbaWszystkichPozycji => LiczbaNumerow + LiczbaIdentyfikatorow;

        public HashSet<string> PodaneObreby { get; init; } = [];

        public HashSet<string> ObrebyZIdentyfikatorow { get; init; } = [];

        public bool CzyObrebyZgodne => PodaneObreby.SetEquals(ObrebyZIdentyfikatorow);

        public HashSet<string> ObrebyZDzialek { get; init; } = [];

        public HashSet<string> PodaneGminy { get; init; } = [];

        public HashSet<string> GminyZObrebow { get; init; } = [];

        public HashSet<string> GminyZDzialek { get; init; } = [];
    }

    private static DaneIdentyfikujaceNieruchomoscAnaliza AnalizujDaneIdentyfikujaceNieruchomosc(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v)
    {
        var liczbaNumerow = 0;
        var liczbaIdentyfikatorow = 0;

        var obrebyZIdentyfikatorow =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var obrebyZDzialek = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var gminyZDzialek = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Analizuj(
            string? wartosc,
            Func<string, bool> czyNumer,
            Func<string, bool> czyIdentyfikator)
        {
            if (string.IsNullOrWhiteSpace(wartosc))
            {
                return;
            }

            wartosc = wartosc.Trim();

            if (czyIdentyfikator(wartosc))
            {
                liczbaIdentyfikatorow++;

                var obreb = PobierzIdentyfikatorObrebu(wartosc);

                if (obreb is not null)
                {
                    obrebyZIdentyfikatorow.Add(obreb);
                }
            }
            else if (czyNumer(wartosc))
            {
                liczbaNumerow++;
            }
        }

        // Jednostka rejestrowa jest odrębnym kryterium wyszukiwania.
        // Nie zwiększa liczby numerów działek, budynków ani lokali,
        // od której zależy obowiązek podania obrębu.

        foreach (var item in v.NumeryDzialekEwidencyjnych.Value)
        {
            Analizuj(
                item.Value,
                x => CzyDopuszczalnyNumer(x, RodzajNumeru.Dzialka),
                x => CzyDopuszczalnyIdentyfikator(x, RodzajNumeru.Dzialka));

            var dzialka = item.Value?.Trim();

            if (dzialka is null ||
                !(CzyDopuszczalnyIdentyfikator(dzialka, RodzajNumeru.Dzialka)))
            {
                continue;
            }

            var obrebDzialki = PobierzIdentyfikatorObrebu(dzialka);

            if (obrebDzialki is not null)
            {
                obrebyZDzialek.Add(obrebDzialki);
                gminyZDzialek.Add(obrebDzialki[..obrebDzialki.IndexOf('.')]);
            }
        }

        foreach (var item in v.NumeryBudynkow.Value)
        {
            Analizuj(
                item.Value,
                x => CzyDopuszczalnyNumer(x, RodzajNumeru.Budynek),
                x => CzyDopuszczalnyIdentyfikator(x, RodzajNumeru.Budynek));
        }

        foreach (var item in v.NumeryLokali.Value)
        {
            Analizuj(
                item.Value,
                x => CzyDopuszczalnyNumer(x, RodzajNumeru.Lokal),
                x => CzyDopuszczalnyIdentyfikator(x, RodzajNumeru.Lokal));
        }

        var listaObrebow = (v.Obreb.Value ?? string.Empty)
            .Split(',',
            StringSplitOptions.TrimEntries |
            StringSplitOptions.RemoveEmptyEntries);

        var podaneObreby = listaObrebow
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var podaneGminy = (v.Gmina.Value ?? string.Empty)
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var gminyZObrebow = podaneObreby
            .Where(CzyPoprawnyIdentyfikatorObrebu)
            .Select(x => x[..x.IndexOf('.')])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new DaneIdentyfikujaceNieruchomoscAnaliza
        {
            LiczbaNumerow = liczbaNumerow,
            MaksLiczbaNumerowJednegoRodzaju = Math.Max(
                v.NumeryDzialekEwidencyjnych.Value.Count(x => CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Dzialka)),
                Math.Max(
                    v.NumeryBudynkow.Value.Count(x => CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Budynek)),
                    v.NumeryLokali.Value.Count(x => CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Lokal)))),
            LiczbaIdentyfikatorow = liczbaIdentyfikatorow,
            LiczbaPodanychObrebow = listaObrebow.Length,
            PodaneObreby = podaneObreby,
            ObrebyZIdentyfikatorow = obrebyZIdentyfikatorow,
            ObrebyZDzialek = obrebyZDzialek,
            PodaneGminy = podaneGminy,
            GminyZObrebow = gminyZObrebow,
            GminyZDzialek = gminyZDzialek
        };
    }

    private static bool CzyPoprawnyIdentyfikatorObrebu(string identyfikator)
    {
        return EGiBRegexPatterns.IsValidObreb(identyfikator);
    }

    private static bool CzyPoprawnyIdentyfikatorGminy(string identyfikator)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(
            identyfikator,
            @"^[0-9]{6}_[1234589]$|^[0-9]{6}[1234589]$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    }

    private static bool CzyGminaZgodnaZJednostka(string gmina, string jednostka)
    {
        if (gmina.Length == 7)
        {
            return jednostka.StartsWith(gmina[..6], StringComparison.OrdinalIgnoreCase);
        }

        return string.Equals(gmina, jednostka, StringComparison.OrdinalIgnoreCase);
    }

    private static bool CzyGminyZgodneZeZbiorem(
        HashSet<string> podaneGminy,
        HashSet<string> jednostkiEwidencyjne)
    {
        return jednostkiEwidencyjne.All(jednostka =>
                podaneGminy.Any(gmina => CzyGminaZgodnaZJednostka(gmina, jednostka)))
            && podaneGminy.All(gmina =>
                jednostkiEwidencyjne.Any(jednostka => CzyGminaZgodnaZJednostka(gmina, jednostka)));
    }

    private static void WalidujSpojnoscGminIObrebow(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        if (analiza.PodaneGminy.Any(x => !CzyPoprawnyIdentyfikatorGminy(x)))
        {
            v.Gmina.SetFail(
                "Każda gmina musi mieć identyfikator TERYT, np. 2410054, albo identyfikator jednostki ewidencyjnej, np. 241005_4.",
                CodeValidation.InvalidData);
            return;
        }

        if (analiza.PodaneGminy.Count == 0)
        {
            return;
        }

        if (analiza.GminyZObrebow.Count > 0 &&
            analiza.PodaneObreby.All(CzyPoprawnyIdentyfikatorObrebu) &&
            !CzyGminyZgodneZeZbiorem(analiza.PodaneGminy, analiza.GminyZObrebow))
        {
            v.Gmina.SetFail(
                "Podane gminy są niezgodne z gminami wynikającymi z obrębów.",
                CodeValidation.InvalidData);
            return;
        }

        // Pełne identyfikatory działek, budynków i lokali zawierają jednostkę
        // ewidencyjną. Sprawdzamy ją także wtedy, gdy obręb nie został podany osobno.
        var gminyZIdentyfikatorow = analiza.ObrebyZIdentyfikatorow
            .Select(obreb => obreb[..obreb.IndexOf('.')])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (gminyZIdentyfikatorow.Count > 0 &&
            !CzyGminyZgodneZeZbiorem(analiza.PodaneGminy, gminyZIdentyfikatorow))
        {
            v.Gmina.SetFail(
                "Podane gminy są niezgodne z jednostkami ewidencyjnymi wynikającymi z pełnych identyfikatorów EGiB.",
                CodeValidation.InvalidData);
            return;
        }

        if (analiza.GminyZDzialek.Count > 0 &&
            !CzyGminyZgodneZeZbiorem(analiza.PodaneGminy, analiza.GminyZDzialek))
        {
            v.Gmina.SetFail(
                "Podane gminy są niezgodne z gminami wynikającymi z identyfikatorów działek.",
                CodeValidation.InvalidData);
            return;
        }

        var powiat = v.Powiat.Value?.Trim();

        if (!string.IsNullOrWhiteSpace(powiat) &&
            System.Text.RegularExpressions.Regex.IsMatch(powiat, @"^[0-9]{4}$") &&
            analiza.PodaneGminy.Any(x => !x.StartsWith(powiat, StringComparison.Ordinal)))
        {
            v.Gmina.SetFail(
                "Podane gminy nie należą do wskazanego powiatu.",
                CodeValidation.InvalidData);
        }
    }

    private static bool CzyWymaganyObrebDlaWieluNumerow(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        // Adres wystarcza przy wielu zwykłych numerach budynków lub lokali,
        // o ile nie podano numerów działek. Dla wielu numerów działek
        // nadal wymagamy jednego obrębu.
        if (v.Adres.Value is not null &&
            v.NumeryDzialekEwidencyjnych.Value.Count == 0 &&
            (v.NumeryBudynkow.Value.Count > 0 || v.NumeryLokali.Value.Count > 0) &&
            v.NumeryBudynkow.Value.All(x =>
                CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Budynek)) &&
            v.NumeryLokali.Value.All(x =>
                CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Lokal)))
        {
            return false;
        }

        return analiza.MaksLiczbaNumerowJednegoRodzaju > 1;
    }

    private static void WalidujJednaGmineIObrebDlaNumerow(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        if (analiza.LiczbaNumerow == 0 || analiza.CzyMieszaneNumeryIIdentyfikatory)
        {
            return;
        }

        var liczbaGmin = (v.Gmina.Value ?? string.Empty)
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Length;

        if (liczbaGmin != 1 && !v.Gmina.Validation.IsFail())
        {
            v.Gmina.SetFail(
                "Dla zwykłych numerów działek lub innych obiektów wymagane jest podanie dokładnie jednej gminy.",
                liczbaGmin == 0 ? CodeValidation.MissingData : CodeValidation.InvalidData);
        }

        var wymaganyObreb = CzyWymaganyObrebDlaWieluNumerow(v, analiza);
        var niepoprawnaLiczbaObrebow = analiza.LiczbaPodanychObrebow > 1 ||
            (wymaganyObreb && analiza.LiczbaPodanychObrebow == 0);

        if (niepoprawnaLiczbaObrebow && !v.Obreb.Validation.IsFail())
        {
            v.Obreb.SetFail(
                "Dla wielu zwykłych numerów wymagany jest dokładnie jeden obręb; przy jednym numerze i adresie obręb może być pominięty.",
                analiza.LiczbaPodanychObrebow == 0 ? CodeValidation.MissingData : CodeValidation.InvalidData);
        }
    }

    private static void WalidujObrebyZDzialkami(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        // Zgodność sprawdzamy tylko wtedy, gdy obręb został jawnie podany.
        // Pełny identyfikator działki sam zawiera identyfikator obrębu.
        if (analiza.ObrebyZDzialek.Count == 0 ||
            analiza.PodaneObreby.Count == 0 ||
            analiza.PodaneObreby.Any(x => !CzyPoprawnyIdentyfikatorObrebu(x)) ||
            v.Obreb.Validation.IsFail())
        {
            return;
        }

        if (!analiza.PodaneObreby.SetEquals(analiza.ObrebyZDzialek))
        {
            v.Obreb.SetFail(
                "Podane obręby są niezgodne z obrębami wynikającymi z identyfikatorów działek.",
                CodeValidation.InvalidData);
        }
    }

    private static void WalidujFormatObrebow(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        if (analiza.PodaneObreby.Any(obreb => !CzyPoprawnyIdentyfikatorObrebu(obreb)))
        {
            v.Obreb.SetFail(
                "Każdy obręb musi być podany jako pełny identyfikator EGiB, np. 141201_1.0001.",
                CodeValidation.InvalidData);
        }
    }

    private static void WalidujObreby(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        // Nie nadpisuj komunikatu o błędnym formacie komunikatem o liczbie obrębów.
        if (analiza.PodaneObreby.Any(obreb => !CzyPoprawnyIdentyfikatorObrebu(obreb)))
        {
            return;
        }

        var liczbaObrebow = analiza.LiczbaPodanychObrebow;
        var czyAdres = v.Adres.Value is not null;

        if (analiza.CzyMieszaneNumeryIIdentyfikatory)
        {
            return;
        }

        if (analiza.LiczbaWszystkichPozycji == 0)
        {
            return;
        }

        if (analiza.LiczbaWszystkichPozycji == 1)
        {
            if (liczbaObrebow == 0 && !czyAdres && analiza.LiczbaIdentyfikatorow == 0 && v.NumeryKw.Value.Count == 0)
            {
                v.Obreb.SetFail(
                    "Wymagane jest podanie obrębu lub adresu nieruchomości.",
                    CodeValidation.MissingData);
                return;
            }

            if (liczbaObrebow > 1)
            {
                v.Obreb.SetFail(
                    "Dla jednego numeru lub identyfikatora można podać maksymalnie jeden obręb.",
                    CodeValidation.InvalidData);
                return;
            }
        }

        if (CzyWymaganyObrebDlaWieluNumerow(v, analiza) && liczbaObrebow != 1)
        {
            v.Obreb.SetFail(
                "Dla wielu numerów wymagane jest podanie dokładnie jednego obrębu.",
                liczbaObrebow == 0 ? CodeValidation.MissingData : CodeValidation.InvalidData);
            return;
        }

        if (analiza.LiczbaIdentyfikatorow > 0 &&
            liczbaObrebow > 0 &&
            analiza.PodaneObreby.All(CzyPoprawnyIdentyfikatorObrebu) &&
            !analiza.CzyObrebyZgodne)
        {
            v.Obreb.SetFail(
                "Podane obręby są niezgodne z obrębami wynikającymi z identyfikatorów EGiB.",
                CodeValidation.InvalidData);
        }
    }

    private static string? PobierzIdentyfikatorObrebu(string identyfikator)
    {
        if (string.IsNullOrWhiteSpace(identyfikator))
        {
            return null;
        }

        var wartosc = identyfikator.Trim();

        var pierwszaKropka = wartosc.IndexOf('.');

        if (pierwszaKropka < 0)
        {
            return null;
        }

        var drugaKropka = wartosc.IndexOf('.', pierwszaKropka + 1);

        if (drugaKropka < 0)
        {
            return null;
        }

        return wartosc[..drugaKropka];
    }

    private static bool HasAnyAllowedLayout(
        ListPropertyValid<WniosekEGiBPrzedmiotWniosku> przedmiotyWniosku,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        foreach (var item in przedmiotyWniosku.Value)
        {
            if (IsAllowedLayout(item.Value, flags))
            {
                return true;
            }
        }

        return false;
    }

    private static void SetMissingRequiredLayoutFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        ListPropertyValid<WniosekEGiBPrzedmiotWniosku> przedmiotyWniosku,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        foreach (var item in przedmiotyWniosku.Value)
        {
            if (SetMissingRequiredLayoutFields(v, item.Value, flags))
            {
                return;
            }
        }
    }

    private static bool IsAllowedLayout(
        WniosekEGiBPrzedmiotWniosku przedmiot,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.Powiat || !flags.Gmina)
        {
            return false;
        }

        if (IsGruntowyPrzedmiot(przedmiot))
        {
            return IsGruntowyLayout(flags);
        }

        return przedmiot switch
        {
            WniosekEGiBPrzedmiotWniosku.WypisZWykazuDzialekEwidencyjnych => IsGruntowyLayout(flags),
            WniosekEGiBPrzedmiotWniosku.WypisZKartotekiBudynkow => IsKartotekaBudynkowLayout(flags),
            WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow => IsRejestrBudynkowLayout(flags),
            WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali => IsKartotekaLokaliLayout(flags),
            WniosekEGiBPrzedmiotWniosku.WypisZRejestruLokali => IsRejestrLokaliLayout(flags),
            WniosekEGiBPrzedmiotWniosku.WypisZWykazuPodmiotow => IsPodmiotowyLayout(flags),
            _ => false
        };
    }

    private static bool IsKartotekaBudynkowLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, obreb: true, numeryDzialek: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, adres: true, numeryBudynkow: true)
            || Match(flags, adres: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, obreb: true, adres: true);
    }

    private static bool IsRejestrBudynkowLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, obreb: true, numeryDzialek: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true)
            || Match(flags, adres: true)
            || Match(flags, adres: true, numeryBudynkow: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true);
    }

    private static bool IsKartotekaLokaliLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, numeryLokali: true, numeryKw: true)
            || Match(flags, numeryBudynkow: true, numeryLokali: true, numeryKw: true)
            || Match(flags, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true, numeryKw: true)
            || Match(flags, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true, numeryKw: true)
            || Match(flags, adres: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryLokali: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true)
            || Match(flags, obreb: true, numeryDzialek: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryBudynkow: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true);
    }

    private static bool IsRejestrLokaliLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true)
            || Match(flags, adres: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true)
            || Match(flags, adres: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, adres: true, numeryLokali: true)
            || Match(flags, adres: true, numeryDzialek: true);
    }

    private static bool IsGruntowyPrzedmiot(WniosekEGiBPrzedmiotWniosku przedmiot)
    {
        return przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow
            || przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej
            || przedmiot == WniosekEGiBPrzedmiotWniosku.WyrysZMapyEwidencyjnej
            || przedmiot == WniosekEGiBPrzedmiotWniosku.UproszczonyWypisZRejestruGruntow
            || przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych;
    }

    private static bool IsGruntowyLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true)
            || Match(flags, obreb: true, numeryDzialek: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true)
            || Match(flags, adres: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true)
            || Match(flags, adres: true, numeryDzialek: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true);
    }

    private static bool IsPodmiotowyLayout(DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        return Match(flags, numeryKw: true)
            || Match(flags, nrJednostkiRejestrowej: true, numeryKw: true)
            || Match(flags, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryKw: true)
            || Match(flags, obreb: true)
            || Match(flags, obreb: true, numeryDzialek: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, obreb: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, obreb: true, numeryLokali: true)
            || Match(flags, obreb: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, obreb: true, numeryBudynkow: true)
            || Match(flags, obreb: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, adres: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true)
            || Match(flags, adres: true, nrJednostkiRejestrowej: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryLokali: true)
            || Match(flags, adres: true, numeryBudynkow: true)
            || Match(flags, adres: true, numeryDzialek: true)
            || Match(flags, adres: true, numeryBudynkow: true, numeryLokali: true)
            || Match(flags, adres: true, numeryDzialek: true, numeryBudynkow: true, numeryLokali: true);
    }

    private static bool SetMissingPodmiotoweFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.Obreb &&
            !flags.Adres &&
            !flags.NumeryKw &&
            !flags.NrJednostkiRejestrowej &&
            !flags.NumeryDzialek &&
            !flags.NumeryBudynkow &&
            !flags.NumeryLokali)
        {
            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest obręb, adres albo inne dane identyfikujące.", CodeValidation.MissingData);
            v.Adres.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest adres, obręb albo inne dane identyfikujące.", CodeValidation.MissingData);
            v.NumeryKw.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer KW albo inne dane identyfikujące.", CodeValidation.MissingData);

            return true;
        }

        return false;
    }

    private static bool SetMissingGruntoweFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.NumeryKw &&
            !flags.Adres &&
            !(flags.Obreb && flags.NrJednostkiRejestrowej) &&
            !(flags.Obreb && flags.NumeryDzialek))
        {
            // Zachowaj bardziej szczegółowy błąd ustalony przez WalidujObreby().
            if (v.Obreb.Validation.IsFail())
            {
                return true;
            }

            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest obręb albo adres nieruchomości albo numer KW.", CodeValidation.MissingData);
            v.Adres.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest adres nieruchomości albo obręb albo numer KW.", CodeValidation.MissingData);
            v.NumeryKw.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer KW albo obręb/adres z danymi identyfikującymi.", CodeValidation.MissingData);
            return true;
        }

        return false;
    }

    private static bool Match(
        DaneIdentyfikujaceNieruchomoscFlags flags,
        bool obreb = false,
        bool adres = false,
        bool nrJednostkiRejestrowej = false,
        bool numeryDzialek = false,
        bool numeryBudynkow = false,
        bool numeryLokali = false,
        bool numeryKw = false)
    {
        return (!obreb || flags.Obreb)
            && (!adres || flags.Adres)
            && flags.NrJednostkiRejestrowej == nrJednostkiRejestrowej
            && flags.NumeryDzialek == numeryDzialek
            && flags.NumeryBudynkow == numeryBudynkow
            && flags.NumeryLokali == numeryLokali
            && (!numeryKw || flags.NumeryKw);
    }

    private static bool SetMissingRequiredLayoutFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        WniosekEGiBPrzedmiotWniosku przedmiot,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.Powiat)
        {
            v.Powiat.SetFail("Zgodnie z wybranym przedmiotem wniosku pole Powiat jest wymagane.", CodeValidation.MissingData);
            return true;
        }

        if (!flags.Gmina)
        {
            v.Gmina.SetFail("Zgodnie z wybranym przedmiotem wniosku pole Gmina jest wymagane.", CodeValidation.MissingData);
            return true;
        }

        if (IsGruntowyPrzedmiot(przedmiot) ||
            przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZWykazuDzialekEwidencyjnych)
        {
            return SetMissingGruntoweFields(v, flags);
        }

        if (przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZKartotekiBudynkow)
        {
            return SetMissingKartotekaBudynkowFields(v, flags);
        }

        if (przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow)
        {
            return SetMissingRejestrBudynkowFields(v, flags);
        }

        if (przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali)
        {
            return SetMissingKartotekaLokaliFields(v, flags);
        }

        if (przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZRejestruLokali)
        {
            return SetMissingRejestrLokaliFields(v, flags);
        }

        if (przedmiot == WniosekEGiBPrzedmiotWniosku.WypisZWykazuPodmiotow)
        {
            return SetMissingPodmiotoweFields(v, flags);
        }

        return false;
    }

    private static bool SetMissingKartotekaBudynkowFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.NumeryKw &&
            !flags.Obreb &&
            !flags.Adres)
        {
            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest obręb, adres albo numer KW.", CodeValidation.MissingData);
            v.Adres.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest adres, obręb albo numer KW.", CodeValidation.MissingData);
            v.NumeryKw.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer KW, adres albo obręb.", CodeValidation.MissingData);
            return true;
        }

        return false;
    }

    private static bool SetMissingRejestrBudynkowFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
        => SetMissingKartotekaBudynkowFields(v, flags);

    private static bool SetMissingKartotekaLokaliFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.NumeryKw &&
            !flags.Adres &&
            !flags.Obreb &&
            !flags.NumeryLokali &&
            !flags.NumeryBudynkow &&
            !flags.NumeryDzialek &&
            !flags.NrJednostkiRejestrowej)
        {
            v.Adres.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest adres, obręb, numer KW albo dane identyfikujące lokal.", CodeValidation.MissingData);
            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest obręb, adres, numer KW albo dane identyfikujące lokal.", CodeValidation.MissingData);
            v.NumeryKw.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer KW albo dane identyfikujące lokal.", CodeValidation.MissingData);
            v.NumeryLokali.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer lokalu albo inny dopuszczalny zestaw danych.", CodeValidation.MissingData);
            return true;
        }

        return false;
    }

    private static bool SetMissingRejestrLokaliFields(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        if (!flags.NumeryKw &&
            !flags.Adres &&
            !flags.Obreb)
        {
            v.Adres.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest adres, obręb albo numer KW.", CodeValidation.MissingData);
            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest obręb, adres albo numer KW.", CodeValidation.MissingData);
            v.NumeryKw.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagany jest numer KW, adres albo obręb.", CodeValidation.MissingData);
            return true;
        }

        return false;
    }

    private static void SetInvalidLayoutField(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscFlags flags)
    {
        const string message = "Układ danych identyfikujących nieruchomość nie jest zgodny z wybranym przedmiotem wniosku.";

        if (flags.NumeryLokali)
        {
            v.NumeryLokali.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.NumeryBudynkow)
        {
            v.NumeryBudynkow.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.NumeryDzialek)
        {
            v.NumeryDzialekEwidencyjnych.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.NrJednostkiRejestrowej)
        {
            v.NrJednostkiRejestrowej.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.NumeryKw)
        {
            v.NumeryKw.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.Adres)
        {
            v.Adres.SetFail(message, CodeValidation.InvalidData);
        }
        else if (flags.Obreb)
        {
            v.Obreb.SetFail(message, CodeValidation.InvalidData);
        }
        else
        {
            v.Obreb.SetFail("Zgodnie z wybranym przedmiotem wniosku wymagane są dodatkowe dane identyfikujące nieruchomość.", CodeValidation.MissingData);
        }
    }

    private static void WalidujMieszaneNumeryIIdentyfikatory(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        DaneIdentyfikujaceNieruchomoscAnaliza analiza)
    {
        if (!analiza.CzyMieszaneNumeryIIdentyfikatory)
        {
            return;
        }

        const string komunikat =
            "Nie można jednocześnie podawać numerów i pełnych identyfikatorów EGiB.";

        if (!string.IsNullOrWhiteSpace(v.NrJednostkiRejestrowej.Value))
        {
            v.NrJednostkiRejestrowej.SetFail(
                komunikat,
                CodeValidation.InvalidData);
        }

        if (v.NumeryDzialekEwidencyjnych.Value.Any(x =>
            !string.IsNullOrWhiteSpace(x.Value)))
        {
            v.NumeryDzialekEwidencyjnych.SetFail(
                komunikat,
                CodeValidation.InvalidData);
        }

        if (v.NumeryBudynkow.Value.Any(x =>
            !string.IsNullOrWhiteSpace(x.Value)))
        {
            v.NumeryBudynkow.SetFail(
                komunikat,
                CodeValidation.InvalidData);
        }

        if (v.NumeryLokali.Value.Any(x =>
            !string.IsNullOrWhiteSpace(x.Value)))
        {
            v.NumeryLokali.SetFail(
                komunikat,
                CodeValidation.InvalidData);
        }

    }

    private async Task ApplyAsync(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        ListPropertyValid<WniosekEGiBPrzedmiotWniosku> przedmiotyWniosku)
    {
        await WalidujPolaLokalizacjiAsync(v).ConfigureAwait(false);
        WalidujNumeryIIdentyfikatory(v);
        WalidujRegulyDanych(v, przedmiotyWniosku);
        v.SetStatus();
    }

    private async Task WalidujPolaLokalizacjiAsync(WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v)
    {

        var powiat = v.Powiat.Value;
        var gmina = v.Gmina.Value;
        var obreb = v.Obreb.Value;
        var adres = v.Adres.Value;

        if (powiat?.HasValue() == true)
        {
            v.Powiat.SetPass();
        }
        else
        {
            v.Powiat.SetFail("Pole Powiat jest wymagane.", CodeValidation.MissingData);
        }

        if (gmina?.HasValue() == true)
        {
            v.Gmina.SetPass();
        }
        else
        {
            v.Gmina.SetFail("Pole Gmina jest wymagane.", CodeValidation.MissingData);
        }

        if (obreb?.HasValue() == true)
        {
            v.Obreb.SetPass();
        }

        if (adres is not null)
        {
            await _bus.SendAsync(new AdresValidation(adres))
                .ConfigureAwait(false);

            v.Adres.SetStatus();
        }

    }

    private enum RodzajNumeru { Jednostka, Dzialka, Budynek, Lokal }
    private enum OcenaNumeru { Pass, PodobnyId, PodobnyNumer, Fail }

    private static OcenaNumeru SprawdzNumer(string? wartosc, RodzajNumeru rodzaj)
    {
        if (string.IsNullOrWhiteSpace(wartosc))
        {
            return OcenaNumeru.Fail;
        }
        var x = wartosc.Trim();
        bool aktualny, stary, numer;
        switch (rodzaj)
        {
            case RodzajNumeru.Jednostka:
                aktualny = EGiBRegexPatterns.IsValidJednostkaRejestrowa(x);
                stary = LegacyEGiBRegexPatterns.IsValidJednostkaRejestrowa(x);
                numer = EGiBRegexPatterns.IsValidNumerJednostkiRejestrowej(x);
                break;
            case RodzajNumeru.Dzialka:
                aktualny = EGiBRegexPatterns.IsValidDzialka(x);
                stary = LegacyEGiBRegexPatterns.IsValidDzialka(x);
                numer = EGiBRegexPatterns.IsValidNumerDzialki(x);
                break;
            case RodzajNumeru.Budynek:
                aktualny = EGiBRegexPatterns.IsValidBudynek(x);
                stary = LegacyEGiBRegexPatterns.IsValidBudynek(x);
                numer = EGiBRegexPatterns.IsValidNumerBudynku(x);
                break;
            default:
                aktualny = EGiBRegexPatterns.IsValidLokal(x);
                stary = LegacyEGiBRegexPatterns.IsValidLokal(x);
                numer = EGiBRegexPatterns.IsValidNumerLokalu(x);
                break;
        }
        if (CzyIdentyfikatorPoluzowany(x, rodzaj))
        {
            if (aktualny || stary)
            {
                return OcenaNumeru.Pass;
            }

            return OcenaNumeru.PodobnyId;
        }

        if (EGiBRegexPatterns.IsLikeNumer(x))
        {
            return numer ? OcenaNumeru.Pass : OcenaNumeru.PodobnyNumer;
        }

        return OcenaNumeru.Fail;
    }

    private static bool CzyIdentyfikatorPoluzowany(string? wartosc, RodzajNumeru rodzaj)
    {
        return rodzaj switch
        {
            RodzajNumeru.Jednostka => EGiBRegexPatterns.IsLikeJednostkaRejestrowa(wartosc),
            RodzajNumeru.Dzialka => EGiBRegexPatterns.IsLikeDzialka(wartosc),
            RodzajNumeru.Budynek => EGiBRegexPatterns.IsLikeBudynek(wartosc),
            RodzajNumeru.Lokal => EGiBRegexPatterns.IsLikeLokal(wartosc),
            _ => false
        };
    }

    private static bool CzyDopuszczalnyIdentyfikator(string? wartosc, RodzajNumeru rodzaj)
    {
        return CzyIdentyfikatorPoluzowany(wartosc, rodzaj)
            && SprawdzNumer(wartosc, rodzaj) != OcenaNumeru.Fail;
    }

    private static bool CzyDopuszczalnyNumer(string? wartosc, RodzajNumeru rodzaj)
    {
        return EGiBRegexPatterns.IsLikeNumer(wartosc)
            && SprawdzNumer(wartosc, rodzaj) != OcenaNumeru.Fail;
    }

    private static void UstawOceneNumeru(
        OcenaNumeru ocena, string nazwa,
        Action pass, Action<string> warning, Action<string> fail)
    {
        switch (ocena)
        {
            case OcenaNumeru.Pass:
                pass();
                break;
            case OcenaNumeru.PodobnyId:
                warning($"{nazwa} przypomina identyfikator, ale nie jest zgodny z aktualnym ani historycznym wzorem.");
                break;
            case OcenaNumeru.PodobnyNumer:
                warning($"{nazwa} przypomina numer, ale nie jest zgodny z wymaganym wzorem.");
                break;
            default:
                fail($"{nazwa} zawiera niedozwolone znaki albo nie jest zgodny z wymaganym wzorem.");
                break;
        }
    }

    private static void WalidujNumeryIIdentyfikatory(WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v)
    {
        if (!string.IsNullOrWhiteSpace(v.NrJednostkiRejestrowej.Value))
        {
            UstawOceneNumeru(
                SprawdzNumer(v.NrJednostkiRejestrowej.Value, RodzajNumeru.Jednostka),
                "Numer jednostki rejestrowej",
                () => v.NrJednostkiRejestrowej.SetPass(),
                m => v.NrJednostkiRejestrowej.SetWarning(m, CodeValidation.InvalidData),
                m => v.NrJednostkiRejestrowej.SetFail(m, CodeValidation.InvalidData));
        }

        foreach (var item in v.NumeryDzialekEwidencyjnych.Value)
        {
            UstawOceneNumeru(SprawdzNumer(item.Value, RodzajNumeru.Dzialka), "Numer działki",
                () => item.SetPass(), m => item.SetWarning(m, CodeValidation.InvalidData),
                m => item.SetFail(m, CodeValidation.InvalidData));
        }
        if (v.NumeryDzialekEwidencyjnych.Value.Count > 0)
        {
            v.NumeryDzialekEwidencyjnych.SetStatus();
        }

        foreach (var item in v.NumeryBudynkow.Value)
        {
            UstawOceneNumeru(SprawdzNumer(item.Value, RodzajNumeru.Budynek), "Numer budynku",
                () => item.SetPass(), m => item.SetWarning(m, CodeValidation.InvalidData),
                m => item.SetFail(m, CodeValidation.InvalidData));
        }
        if (v.NumeryBudynkow.Value.Count > 0)
        {
            v.NumeryBudynkow.SetStatus();
        }

        foreach (var item in v.NumeryLokali.Value)
        {
            UstawOceneNumeru(SprawdzNumer(item.Value, RodzajNumeru.Lokal), "Numer lokalu",
                () => item.SetPass(), m => item.SetWarning(m, CodeValidation.InvalidData),
                m => item.SetFail(m, CodeValidation.InvalidData));
        }
        if (v.NumeryLokali.Value.Count > 0)
        {
            v.NumeryLokali.SetStatus();
        }

        foreach (var item in v.NumeryKw.Value)
        {
            if (KWRegexPatterns.IsValidNumerKw(item.Value))
            {
                item.SetPass();
            }
            else if (KWRegexPatterns.IsLikeNumerKw(item.Value))
            {
                item.SetWarning("Wartość przypomina numer księgi wieczystej, ale nie jest zgodna z wymaganym formatem.", CodeValidation.InvalidData);
            }
            else
            {
                item.SetFail("Numer księgi wieczystej zawiera niedozwolone znaki albo nie jest zgodny z wymaganym formatem.", CodeValidation.InvalidData);
            }
        }
        if (v.NumeryKw.Value.Count > 0)
        {
            v.NumeryKw.SetStatus();
        }
    }

    private static void WalidujZaleznosciZwyklychNumerow(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v)
    {
        bool adres = v.Adres.Value is not null;
        bool obreb = !string.IsNullOrWhiteSpace(v.Obreb.Value);
        bool jr = !string.IsNullOrWhiteSpace(v.NrJednostkiRejestrowej.Value);
        bool dzialka = v.NumeryDzialekEwidencyjnych.Value.Count > 0;
        bool budynek = v.NumeryBudynkow.Value.Count > 0;
        bool kw = v.NumeryKw.Value.Count > 0;

        bool zwyklyNumerDzialki = v.NumeryDzialekEwidencyjnych.Value.Any(x =>
            CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Dzialka));

        bool zwyklyNumerBudynku = v.NumeryBudynkow.Value.Any(x =>
            CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Budynek));

        bool zwyklyNumerLokalu = v.NumeryLokali.Value.Any(x =>
            CzyDopuszczalnyNumer(x.Value, RodzajNumeru.Lokal));

        // 1. Działka: obręb, adres lub KW.
        if (zwyklyNumerDzialki && !obreb && !adres && !kw &&
            !v.Obreb.Validation.IsFail())
        {
            v.Obreb.SetFail(
                "Zwykły numer działki wymaga obrębu, adresu lub numeru KW.",
                CodeValidation.MissingData);
        }

        // 2. Budynek: adres, działka, KW albo obręb + JR.
        // Pełny identyfikator budynku jest samodzielny.
        if (zwyklyNumerBudynku &&
            !adres &&
            !dzialka &&
            !kw &&
            !(obreb && jr) &&
            !v.NumeryBudynkow.Validation.IsFail())
        {
            v.NumeryBudynkow.SetFail(
                "Zwykły numer budynku wymaga adresu, działki, KW albo obrębu wraz z jednostką rejestrową.",
                CodeValidation.MissingData);
        }

        // 3. Lokal: adres, działka + budynek lub KW.
        // Pełny identyfikator lokalu jest samodzielny.
        if (zwyklyNumerLokalu &&
            !adres &&
            !(dzialka && budynek) &&
            !kw &&
            !v.NumeryLokali.Validation.IsFail())
        {
            v.NumeryLokali.SetFail(
                "Zwykły numer lokalu wymaga adresu, działki wraz z budynkiem lub numeru KW.",
                CodeValidation.MissingData);
        }
    }

    private static void WalidujRegulyDanych(
        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid v,
        ListPropertyValid<WniosekEGiBPrzedmiotWniosku> przedmiotyWnioskuListPropertyValid)
    {
        var analiza = AnalizujDaneIdentyfikujaceNieruchomosc(v);

        WalidujFormatObrebow(v, analiza);

        WalidujObreby(v, analiza);

        WalidujObrebyZDzialkami(v, analiza);

        WalidujSpojnoscGminIObrebow(v, analiza);

        WalidujJednaGmineIObrebDlaNumerow(v, analiza);

        WalidujMieszaneNumeryIIdentyfikatory(v, analiza);

        WalidujZaleznosciZwyklychNumerow(v);

        var flags = DaneIdentyfikujaceNieruchomoscFlags.Create(v);

        // Pełne identyfikatory działek samodzielnie wskazują obręby.
        // Nie wymagamy powtarzania obrębów w osobnym polu.
        var pelneIdDzialekBezObrebu =
            flags.Powiat && flags.Gmina && !flags.Obreb &&
            !flags.Adres && !flags.NrJednostkiRejestrowej &&
            flags.NumeryDzialek && !flags.NumeryBudynkow &&
            !flags.NumeryLokali &&
            v.NumeryDzialekEwidencyjnych.Value.All(item =>
                CzyDopuszczalnyIdentyfikator(item.Value, RodzajNumeru.Dzialka));

        // Pełne identyfikatory budynków zawierają obręb; pole Obręb jest opcjonalne.
        // Zgodność podanych obrębów jest nadal sprawdzana w WalidujObreby().
        var pelneIdBudynkow =
            flags.Powiat && flags.Gmina &&
            !flags.Adres && !flags.NrJednostkiRejestrowej &&
            !flags.NumeryDzialek && flags.NumeryBudynkow &&
            !flags.NumeryLokali &&
            v.NumeryBudynkow.Value.All(item =>
                CzyDopuszczalnyIdentyfikator(item.Value, RodzajNumeru.Budynek));

        var materialBudynkowy = przedmiotyWnioskuListPropertyValid.Value.Any(item =>
            item.Value == WniosekEGiBPrzedmiotWniosku.WypisZKartotekiBudynkow ||
            item.Value == WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow);

        // Pełny identyfikator lokalu jest samodzielnym kryterium identyfikacji.
        // Opcjonalny obręb i gmina nadal podlegają kontroli zgodności powyżej.
        var pelneIdLokali =
            flags.Powiat && flags.Gmina &&
            !flags.Adres && !flags.NrJednostkiRejestrowej &&
            !flags.NumeryDzialek && !flags.NumeryBudynkow &&
            flags.NumeryLokali &&
            v.NumeryLokali.Value.All(item =>
                CzyDopuszczalnyIdentyfikator(item.Value, RodzajNumeru.Lokal));

        var materialLokalowy = przedmiotyWnioskuListPropertyValid.Value.Any(item =>
            item.Value == WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali ||
            item.Value == WniosekEGiBPrzedmiotWniosku.WypisZRejestruLokali);

        var materialDzialkowy = przedmiotyWnioskuListPropertyValid.Value.Any(item =>
            IsGruntowyPrzedmiot(item.Value) ||
            item.Value == WniosekEGiBPrzedmiotWniosku.WypisZWykazuDzialekEwidencyjnych);

        if (!HasAnyAllowedLayout(przedmiotyWnioskuListPropertyValid, flags) &&
            !(pelneIdDzialekBezObrebu && materialDzialkowy) &&
            !(pelneIdBudynkow && materialBudynkowy) &&
            !(pelneIdLokali && materialLokalowy))
        {
            SetMissingRequiredLayoutFields(v, przedmiotyWnioskuListPropertyValid, flags);

            v.SetStatus();

            if (v.Validation.Status != ValidationStatus.Fail)
            {
                SetInvalidLayoutField(v, flags);
            }
        }

    }

    private static bool CzyWymaganyInteresWnioskodawcy(
       ListPropertyValid<WniosekEGiBPrzedmiotWniosku> przedmiotyWniosku)
    {
        foreach (var item in przedmiotyWniosku.Value)
        {
            if (item.Value is
                WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow
                or WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowOrazWyrysZMapyEwidencyjnej
                or WniosekEGiBPrzedmiotWniosku.UproszczonyWypisZRejestruGruntow
                or WniosekEGiBPrzedmiotWniosku.WypisZKartotekiBudynkow
                or WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali
                or WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow
                or WniosekEGiBPrzedmiotWniosku.WypisZRejestruLokali
                or WniosekEGiBPrzedmiotWniosku.WypisZWykazuPodmiotow)
            {
                return true;
            }
        }

        return false;
    }

    public async Task<WniosekEGiBValid> Handle(WniosekEGiBValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);
        var v = validation.Valid;

        await WalidujPodstawoweAsync(v).ConfigureAwait(false);
        WalidujPrzedmioty(v);
        await WalidujNieruchomoscAsync(v).ConfigureAwait(false);
        WalidujInteres(v);
        WalidujKontaktIPostac(v);
        await WalidujOdbiorAsync(v).ConfigureAwait(false);
        WalidujWyjasnienia(v);

        v.SetStatus();

        return v;
    }

    private async Task WalidujPodstawoweAsync(WniosekEGiBValid v)
    {
        if (v.Wnioskodawca.Value is null)
        {
            v.Wnioskodawca.SetFail("Brak wnioskodawcy.", CodeValidation.MissingData);
        }
        else
        {
            v.SetCzyWlasicicelLubWladajacy();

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

    }

    private static void WalidujPrzedmioty(WniosekEGiBValid v)
    {
        if (v.PrzedmiotyWniosku.Value.Count == 0)
        {
            v.PrzedmiotyWniosku.SetFail(
                "Brak przedmiotu wniosku.",
                CodeValidation.MissingData);
        }
        else if (v.PrzedmiotyWniosku.Value.Count > 11)
        {
            v.PrzedmiotyWniosku.SetFail(
                "Przekroczono maksymalną liczbę przedmiotów wniosku. Dozwolone jest maksymalnie 11 pozycji.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            v.PrzedmiotyWniosku.SetPassForItems();
        }

    }

    private async Task WalidujNieruchomoscAsync(WniosekEGiBValid v)
    {
        if (v.DaneIdentyfikujaceNieruchomosc.Value is null)
        {
            v.DaneIdentyfikujaceNieruchomosc.SetFail("Brak danych identyfikujących nieruchomość.", CodeValidation.MissingData);
        }
        else
        {
            await ApplyAsync(v.DaneIdentyfikujaceNieruchomosc.Value, v.PrzedmiotyWniosku);

            v.DaneIdentyfikujaceNieruchomosc.SetStatus();
        }

    }

    private static void WalidujInteres(WniosekEGiBValid v)
    {
        var wymaganyInteresWnioskodawcy = CzyWymaganyInteresWnioskodawcy(v.PrzedmiotyWniosku);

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
                WniosekEGiBWnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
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

    }

    private static void WalidujKontaktIPostac(WniosekEGiBValid v)
    {
        if (v.OsobaWyznaczonaDoKontaktu.Value is not null)
        {
            OsobaDoKontaktuRules.Apply(v.OsobaWyznaczonaDoKontaktu.Value, false);

            v.OsobaWyznaczonaDoKontaktu.SetStatus();
        }

        if (v.PostacDokumentow.Value.Count == 0)
        {
            v.PostacDokumentow.SetFail(
                "Brak postaci dokumentów.",
                CodeValidation.MissingData);
        }
        else if (v.PostacDokumentow.Value.Count > 2)
        {
            v.PostacDokumentow.SetFail(
                "Przekroczono maksymalną liczbę postaci dokumentów. Dozwolone są maksymalnie 2 pozycje.",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            v.PostacDokumentow.SetPassForItems();
        }

    }

    private async Task WalidujOdbiorAsync(WniosekEGiBValid v)
    {
        if (v.SposobyOdbioru.Value.Count == 0)
        {
            v.SposobyOdbioru.SetFail(
                "Brak sposobu odbioru.",
                CodeValidation.MissingData);
        }
        else if (v.SposobyOdbioru.Value.Count > 5)
        {
            v.SposobyOdbioru.SetFail(
                "Przekroczono maksymalną liczbę sposobów odbioru (6).",
                CodeValidation.ExceededCardinality);
        }
        else
        {
            foreach (var item in v.SposobyOdbioru.Value)
            {
                switch (item.Value)
                {
                    case WniosekEGiBSposobOdbioru.OdbiorOsobisty:
                        {
                            item.SetPass();
                            break;
                        }

                    case WniosekEGiBSposobOdbioru.WysylkaNaAdresWnioskodawcy:
                        {
                            if (v.Wnioskodawca.Value?.Adres.Value is null)
                            {
                                item.SetFail(
                                    "Wybrano wysyłkę na adres wnioskodawcy, ale nie podano adresu wnioskodawcy.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                item.SetPass();
                            }

                            break;
                        }

                    case WniosekEGiBSposobOdbioru.WysylkaNaAdresInny:
                        {
                            if (v.WysylkaNaAdresInny.Value is null)
                            {
                                v.WysylkaNaAdresInny.SetFail(
                                    "Brak innego adresu do wysyłki.",
                                    CodeValidation.MissingData);

                                item.SetFail(
                                    "Wybrano wysyłkę na inny adres, ale nie podano tego adresu.",
                                    CodeValidation.MissingData);
                            }
                            else
                            {
                                await _bus.SendAsync(
                                    new AdresValidation(v.WysylkaNaAdresInny.Value))
                                    .ConfigureAwait(false);

                                v.WysylkaNaAdresInny.SetStatus();

                                if (v.WysylkaNaAdresInny.Validation.IsPass())
                                {
                                    item.SetPass();
                                }
                                else
                                {
                                    item.SetFail(
                                        "Adres wskazany do wysyłki jest nieprawidłowy.",
                                        CodeValidation.InvalidData);
                                }
                            }

                            break;
                        }

                    case WniosekEGiBSposobOdbioru.InnySposobOdbioru:
                        {
                            if (v.InnySposobOdbioru.Value?.HasValue() == true)
                            {
                                v.InnySposobOdbioru.SetPass();
                                item.SetPass();
                            }
                            else
                            {
                                v.InnySposobOdbioru.SetFail(
                                    "Brak opisu innego sposobu odbioru.",
                                    CodeValidation.MissingData);

                                item.SetFail(
                                    "Wybrano inny sposób odbioru, ale nie podano jego opisu.",
                                    CodeValidation.MissingData);
                            }

                            break;
                        }

                    case WniosekEGiBSposobOdbioru.EDoreczenie:
                        {
                            if (v.Wnioskodawca.Value?
                                .Adres.Value?
                                .EDoreczenie.Validation.IsPass() == true)
                            {
                                item.SetPass();
                            }
                            else
                            {
                                item.SetFail(
                                    "Wybrano e-Doręczenie, ale nie podano poprawnego adresu do e-Doręczeń w danych wnioskodawcy.",
                                    CodeValidation.MissingData);
                            }

                            break;
                        }
                }
            }

            v.SposobyOdbioru.SetStatus();
        }

    }

    private static void WalidujWyjasnienia(WniosekEGiBValid v)
    {
        if (v.DodatkoweWyjasnienia.Value?.HasValue() == true)
        {
            v.DodatkoweWyjasnienia.SetPass();
        }

    }
}

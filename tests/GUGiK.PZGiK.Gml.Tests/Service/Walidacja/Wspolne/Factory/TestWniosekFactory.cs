using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

public static class TestWniosekFactory
{
    public static Wniosek CreateValidWniosekP()
    {
        return new Wniosek
        {
            WewnetrznyId = "7ce648d3-e806-4889-92d5-191ec871716d",
            WniosekEGiB = null,
            WniosekP = CreateValidP()
        };
    }

    public static Wniosek CreateValidWniosekEGiB()
    {
        return new Wniosek
        {
            WewnetrznyId = "07a3dc5b-1d1d-42e4-bc83-a729d21d425c",
            WniosekP = null,
            WniosekEGiB = CreateValidEGiB()
        };
    }

    public static Wniosek CreateValidWniosekPAndEGiB()
    {
        return new Wniosek
        {
            WewnetrznyId = "07a3dc5b-1d1d-42e4-bc83-a729d21d425c",
            WniosekP = CreateValidP(),
            WniosekEGiB = CreateValidEGiB()
        };
    }

    public static WniosekP CreateValidP()
    {
        return new WniosekP
        {
            Wnioskodawca = CreateValidWnioskodawca(),
            OznaczenieWniosku = "P/TEST/2026/0001",
            Data = new DateOnly(2026, 1, 30),
            AdresatWniosku = CreateValidAdresatWniosku(),
            OkreslenieMaterialow =
            [
                WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow,
                WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow,
                WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu,
                WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych,
                WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB,
                WniosekPOkreslenieMaterialow.InneMaterialy
            ],
            CelPobraniaMaterialow = WniosekPCelPobraniaMaterialow.DlaPotrzebWlasnych,
            OsobaWyznaczonaDoKontaktu = CreateValidOsobaDoKontaktu(),
            SposobyUdostepnienia =
            [
                WniosekPSposobUdostepnienia.WysylkaEmail
            ],
            EmailDoWysylki = "anna.nowak@test.pl",
            DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia.",
            WnioskiP1 = [CreateValidP1()],
            WnioskiP2 = [CreateValidP2()],
            WnioskiP3 = [CreateValidP3()],
            WnioskiP4 = [CreateValidP4()],
            WnioskiP5 = [CreateValidP5()],
            WnioskiP6 = [CreateValidP6()]
        };
    }

    public static WniosekEGiB CreateValidEGiB()
    {
        return new WniosekEGiB
        {
            Wnioskodawca = CreateValidWnioskodawcaWithPesel(),
            OznaczenieWniosku = "EGIB/TEST/2026/0001",
            Data = new DateOnly(2026, 1, 30),
            AdresatWniosku = CreateValidAdresatWniosku(),
            PrzedmiotyWniosku =
            [
                WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow,
                WniosekEGiBPrzedmiotWniosku.WyrysZMapyEwidencyjnej
            ],
            DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
            {
                Powiat = "2410",
                Gmina = "241005_4",
                Obreb = "241005_4.0001",
                NumeryDzialekEwidencyjnych =
                [
                    "241005_4.0001.1131",
                    "241005_4.0001.876/38"
                ],
            },
            WnioskodawcaInteres = WniosekEGiBWnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
            InteresPrawnyWynikajacyZ = "pełnomocnictwa",
            InteresPrawnyWZwiazkuZ = "-",
            OsobaWyznaczonaDoKontaktu = CreateValidOsobaDoKontaktu(),
            PostacDokumentow =
            [
                WniosekEGiBPostacDokumentu.Papierowa,
                WniosekEGiBPostacDokumentu.Elektroniczna
            ],
            SposobyOdbioru = [WniosekEGiBSposobOdbioru.InnySposobOdbioru],
            InnySposobOdbioru = "Wysyłka na e-mail."
        };
    }

    public static WniosekP1 CreateValidP1()
    {
        return new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow,
            PostacMapy = WniosekP1PostacMapy.Rastrowa,
            SkalaMapy = WniosekP1SkalaMapy.S1000,
            DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
            {
                RodzajDanychIdentyfikujacychObszar =
                    WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju,
                JednostkiPodzialuTerytKraju =
                [
                    "2410054"
                ]
            },
            DodatkoweWyjasnienia = "Wyjaśnienia P1."
        };
    }

    public static WniosekP2 CreateValidP2()
    {
        return new WniosekP2
        {
            ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe,
            WybraneObiekty =
            [
                WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne
            ],
            ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.PelnaInformacja,
            WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
            InteresPrawnyWynikajacyZ = "pełnomocnictwa",
            InteresPrawnyWZwiazkuZ = "-",
            DaneIdentyfikujaceObszar = CreateValidDane2345(),
            DodatkoweWyjasnienia = "Wyjaśnienia P2."
        };
    }

    public static WniosekP3 CreateValidP3()
    {
        return new WniosekP3
        {
            ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy,
            WybraneKlasy =
            [
                WniosekP3WybranaKlasaGESUT.SiecWodociagowa,
                WniosekP3WybranaKlasaGESUT.SiecKanalizacyjna
            ],
            DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
            {
                RodzajDanychIdentyfikujacychObszar =
                    WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000()
            }
        };
    }

    public static WniosekP4 CreateValidP4()
    {
        return new WniosekP4
        {
            ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych,
            WybraneZbiory =
            [
                WniosekP4WybranyZbiorDanychBDOT500.SportRekreacja,
                WniosekP4WybranyZbiorDanychBDOT500.Budowle
            ],
            DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
            {
                RodzajDanychIdentyfikujacychObszar =
                    WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000()
            }
        };
    }

    public static WniosekP5 CreateValidP5()
    {
        return new WniosekP5
        {
            KopieRejestrow =
            [
                WniosekP5KopiaRejestru.Gruntow
            ],
            ZakresRejestru = WniosekP5ZakresRejestru.WPelnymZakresie,
            KopieKartotek =
            [
                WniosekP5KopiaKartoteki.Lokali
            ],
            WykazySkorowidze =
            [
                WniosekP5WykazSkorowidz.PodmiotowEGiB
            ],
            PostacMaterialow =
            [
                WniosekP5PostacMaterialu.Elektroniczna
            ],
            WnioskodawcaInteres = WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
            InteresPrawnyWynikajacyZ = "pełnomocnictwa",
            InteresPrawnyWZwiazkuZ = "-",
            DaneIdentyfikujaceObszar = new WniosekP5DaneIdentyfikujaceObszar
            {
                RodzajDanychIdentyfikujacychObszar =
                    WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                JednostkiPodzialuDlaCelowEGiB =
                [
                    "241005_4",
                    "241005_4.0001"
                ],
                DodatkoweWyjasnienia = "Obszar P5."
            },
            DodatkoweWyjasnienia = "Wyjaśnienia P5."
        };
    }

    public static WniosekP6 CreateValidP6()
    {
        return new WniosekP6
        {
            ZakresyMaterialow =
            [
                WniosekP6ZakresMaterialu.InneNiewymienione
            ],
            InneNiewymienione = "Archiwalna mapa katastralna",
            PostacMaterialow =
            [
                WniosekP6PostacMaterialu.Elektroniczna
            ],
            DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
            {
                RodzajDanychIdentyfikujacychObszar =
                    WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
                ObszarOkreslonyWektorowoWUklInnym = GetMultiPolygonSridOther()
            },
            DodatkoweWyjasnienia = "Wyjaśnienia P6."
        };
    }

    public static WniosekP2346DaneIdentyfikujaceObszar CreateValidDane2345()
    {
        return new WniosekP2346DaneIdentyfikujaceObszar
        {
            RodzajDanychIdentyfikujacychObszar =
                WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
            JednostkiPodzialuDlaCelowEGiB =
            [
                "246301_1.0004.3964/164",
                "246301_1.0004.3964/165"
            ]
        };
    }

    public static Wnioskodawca CreateValidWnioskodawca()
    {
        return new Wnioskodawca
        {
            RodzajWnioskodawcy = RodzajWnioskodawcy.OsobaFizyczna,
            Imie = "Jan",
            Nazwisko = "Kowalski",
            Email = "jan.kowalski@test.pl",
            NrTelefonu = "+48 600 700 800",
            Adres = CreateAdres("Kraków", "30-001", "Testowa", "10", "2")
        };
    }

    public static Wnioskodawca CreateValidWnioskodawcaWithPesel()
    {
        var wnioskodawca = CreateValidWnioskodawca();
        wnioskodawca.Pesel = "80010112345";
        return wnioskodawca;
    }

    public static OsobaDoKontaktu CreateValidOsobaDoKontaktu()
    {
        return new OsobaDoKontaktu
        {
            Imie = "Anna",
            Nazwisko = "Nowak",
            Email = "anna.nowak@test.pl",
            NrTelefonu = "+48 500 600 700"
        };
    }

    public static AdresatWniosku CreateValidAdresatWniosku()
    {
        return new AdresatWniosku
        {
            RodzajAdresata = RodzajAdresata.Organ,
            Teryt = "2410",
            NazwaOrganu = "Starosta Pszczyński",
            Adres = CreateAdres("Pszczyna", "43-200", "3 Maja", "10", null)
        };
    }

    public static Adres CreateAdres(
        string miejscowosc,
        string kodPocztowy,
        string ulica,
        string numerBudynku,
        string? numerLokalu)
    {
        return new Adres
        {
            Miejscowosc = miejscowosc,
            KodPocztowy = kodPocztowy,
            Ulica = ulica,
            NumerBudynku = numerBudynku,
            NumerLokalu = numerLokalu,
            EDoreczenie = "AE:PL-63401-21422-FIEJF-29"
        };
    }

    public static MultiPolygon GetMultiPolygonSrid2000()
    {
        return CreateSampleMultiPolygon(2177, 5539002.84, 6570888.99);
    }

    public static MultiPolygon GetMultiPolygonSridOther()
    {
        return CreateSampleMultiPolygon(2180, 230141.06, 502515.63);
    }

    public static Wniosek CreateValidWniosekP(WniosekPOkreslenieMaterialow material)
    {
        var wniosek = CreateValidWniosekP();
        var p = wniosek.WniosekP!;

        p.OkreslenieMaterialow = [material];

        p.WnioskiP1 = [];
        p.WnioskiP2 = [];
        p.WnioskiP3 = [];
        p.WnioskiP4 = [];
        p.WnioskiP5 = [];
        p.WnioskiP6 = [];

        switch (material)
        {
            case WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow:
                p.WnioskiP1 = [CreateValidP1()];
                break;

            case WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow:
                p.WnioskiP2 = [CreateValidP2()];
                break;

            case WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu:
                p.WnioskiP3 = [CreateValidP3()];
                break;

            case WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych:
                p.WnioskiP4 = [CreateValidP4()];
                break;

            case WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB:
                p.WnioskiP5 = [CreateValidP5()];
                break;

            case WniosekPOkreslenieMaterialow.InneMaterialy:
                p.WnioskiP6 = [CreateValidP6()];
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(material));
        }

        return wniosek;
    }

    private static MultiPolygon CreateSampleMultiPolygon(
        int srid,
        double ox,
        double oy)
    {
        var gf = NtsGeometryServices.Instance.CreateGeometryFactory(srid);

        var shell = gf.CreateLinearRing(
        [
            new Coordinate(ox, oy),
            new Coordinate(ox + 100, oy),
            new Coordinate(ox + 100, oy + 100),
            new Coordinate(ox, oy + 100),
            new Coordinate(ox, oy)
        ]);

        var polygon = gf.CreatePolygon(shell);
        var multiPolygon = gf.CreateMultiPolygon([polygon]);

        multiPolygon.SRID = srid;

        return multiPolygon;
    }
}

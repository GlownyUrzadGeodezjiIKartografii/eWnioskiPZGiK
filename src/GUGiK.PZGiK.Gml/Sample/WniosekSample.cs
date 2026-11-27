using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public static class WniosekSample
{
    public static GeometryFactory CreateGeometryFactory(int srid)
         => NtsGeometryServices.Instance.CreateGeometryFactory(srid);
    public static MultiPolygon CreateSampleMultiPolygon(int srid, double ox, double oy)
    {
        var gf = CreateGeometryFactory(srid);

        // kwadrat 100x100
        var shell = gf.CreateLinearRing(new[]
        {
                new Coordinate(ox + 0,   oy + 0),
                new Coordinate(ox + 100, oy + 0),
                new Coordinate(ox + 100, oy + 100),
                new Coordinate(ox + 0,   oy + 100),
                new Coordinate(ox + 0,   oy + 0),
            });

        var poly = gf.CreatePolygon(shell);
        var mp = gf.CreateMultiPolygon(new[] { poly });
        mp.SRID = srid;
        return mp;
    }
    public static MultiPolygon GetMultiPolygonSrid2000()
    {
        return CreateSampleMultiPolygon(2177, 5539002.84, 6570888.99);
    }
    public static MultiPolygon GetMultiPolygonSridOther()
    {
        return CreateSampleMultiPolygon(2180, 230141.06, 502515.63);
    }

    public static List<Wniosek> SampleWnioski
    {
        get
        {
            return
            [
                SampleWniosekWniosekEGiB,
                SampleWniosekWniosekP,
            ];
        }
    }
    public static Wniosek SampleWniosekWniosekEGiB
    {
        get
        {
            var wniosek = new Wniosek()
            {
                WewnetrznyId = "07a3dc5b-1d1d-42e4-bc83-a729d21d425c",
                WniosekEGiB = SampleWniosekEGiB,
            };

            return wniosek;
        }
    }
    public static Wniosek SampleWniosekWniosekP
    {
        get
        {
            var wniosek = new Wniosek()
            {
                WewnetrznyId = "7ce648d3-e806-4889-92d5-191ec871716d",
                WniosekP = SampleWniosekP,
            };

            return wniosek;
        }
    }
    public static WniosekEGiB SampleWniosekEGiB
    {
        get
        {
            return new WniosekEGiB()
            {
                Wnioskodawca = new Wnioskodawca
                {
                    RodzajWnioskodawcy = RodzajWnioskodawcy.OsobaFizyczna,
                    Imie = "Jan",
                    Nazwisko = "Kowalski",
                    Adres = new Adres
                    {
                        Miejscowosc = "Kraków",
                        KodPocztowy = "30-001",
                        Ulica = "Testowa",
                        NumerBudynku = "10",
                        NumerLokalu = "2",
                        EDoreczenie = "AE:PL-00000-00000-ABCDE-01"
                    },
                    Pesel = "80010112345",
                    NrTelefonu = "+48 600 700 800",
                    Email = "jan.kowalski@test.pl",
                },

                OznaczenieWniosku = "P/TEST/2026/0001",
                Data = new DateOnly(2026, 1, 30),

                AdresatWniosku = new AdresatWniosku
                {
                    RodzajAdresata = RodzajAdresata.Organ,
                    Teryt = "2410",
                    NazwaOrganu = "Starosta Pszczyński",
                    Adres = new Adres
                    {
                        Miejscowosc = "Pszczyna",
                        KodPocztowy = "43-200",
                        Ulica = "3 Maja",
                        NumerBudynku = "10",
                        EDoreczenie = "AE:PL-63401-21422-FIEJF-29"
                    }
                },
                PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow, WniosekEGiBPrzedmiotWniosku.WyrysZMapyEwidencyjnej],
                DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc()
                {
                    Powiat = "2410",
                    Gmina = "241005_4, 241005_5",
                    Obreb = "241005_4.0001, 241005_5.0002",
                    NumeryDzialekEwidencyjnych = [
                        "241005_4.0001.1670/23",
                        "241005_5.0002.591/65"
                    ],
                },
                WnioskodawcaInteres = WniosekEGiBWnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
                InteresPrawnyWynikajacyZ = "pełnomocnictwa",
                InteresPrawnyWZwiazkuZ = "-",

                OsobaWyznaczonaDoKontaktu = new OsobaDoKontaktu
                {
                    Imie = "Anna",
                    Nazwisko = "Nowak",
                    Email = "anna.nowak@test.pl",
                    NrTelefonu = "+48 500 600 700"
                },

                PostacDokumentow =
                [
                    WniosekEGiBPostacDokumentu.Papierowa,
                    WniosekEGiBPostacDokumentu.Elektroniczna
                ],

                SposobyOdbioru =
                [
                    WniosekEGiBSposobOdbioru.OdbiorOsobisty,
                    WniosekEGiBSposobOdbioru.InnySposobOdbioru
                ],
                InnySposobOdbioru = "Dokumenty w postaci papierowej odbiorę osobiście, w postaci elektronicznej proszę wysłać na e-mail",

            };
        }
    }
    public static WniosekP SampleWniosekP
    {
        get
        {
            // P
            return new WniosekP
            {
                Wnioskodawca = new Wnioskodawca
                {
                    RodzajWnioskodawcy = RodzajWnioskodawcy.OsobaFizyczna,
                    Imie = "Jan",
                    Nazwisko = "Kowalski",
                    Adres = new Adres
                    {
                        Miejscowosc = "Kraków",
                        KodPocztowy = "30-001",
                        Ulica = "Testowa",
                        NumerBudynku = "10",
                        NumerLokalu = "2",
                        EDoreczenie = "AE:PL-00000-00000-ABCDE-01"
                    },
                    NrTelefonu = "+48 600 700 800",
                    Email = "jan.kowalski@test.pl",
                    //Pesel = "80010112345",
                },

                OznaczenieWniosku = "P/TEST/2026/0001",
                Data = new DateOnly(2026, 1, 30),

                AdresatWniosku = new AdresatWniosku
                {
                    RodzajAdresata = RodzajAdresata.Organ,
                    Teryt = "2410",
                    NazwaOrganu = "Starosta Pszczyński",
                    Adres = new Adres
                    {
                        Miejscowosc = "Pszczyna",
                        KodPocztowy = "43-200",
                        Ulica = "3 Maja",
                        NumerBudynku = "10",
                        EDoreczenie = "AE:PL-63401-21422-FIEJF-29"
                    }
                },

                OkreslenieMaterialow =
                [
                    WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow,
                    WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow,
                    WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu,
                    WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych,
                    WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB,
                    WniosekPOkreslenieMaterialow.InneMaterialy,
                ],

                CelPobraniaMaterialow = WniosekPCelPobraniaMaterialow.DlaPotrzebWlasnych,

                OsobaWyznaczonaDoKontaktu = new OsobaDoKontaktu
                {
                    Imie = "Anna",
                    Nazwisko = "Nowak",
                    Email = "anna.nowak@test.pl",
                    NrTelefonu = "+48 500 600 700"
                },

                SposobyUdostepnienia = [WniosekPSposobUdostepnienia.WysylkaNaAdresInny],

                WysylkaNaAdresInny = new Adres
                {
                    Miejscowosc = "Warszawa",
                    KodPocztowy = "00-950",
                    Ulica = "Inna",
                    NumerBudynku = "99",
                    NumerLokalu = "12",
                    EDoreczenie = "AE:PL-63401-21422-FIEJF-29"
                },

                EmailDoWysylki = null,
                InnySposobOdbioru = null,
                NosnikWnioskodawcyOdbiorOsobisty = null,
                NosnikWnioskodawcyWskazanyAdres = null,

                DodatkoweWyjasnienia = "To są przykładowe dane pełne do testów frontu.",

                // P1
                WnioskiP1 =
                [
                    new WniosekP1
                    {
                        RodzajMapy = WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow,
                        PostacMapy = WniosekP1PostacMapy.Rastrowa,
                        SkalaMapy = WniosekP1SkalaMapy.S1000,
                        DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju,
                            JednostkiPodzialuTerytKraju = ["2410054"],
                        },
                        DodatkoweWyjasnienia = "Wyjaśnienia nr 1",
                    },
                    new WniosekP1
                    {
                        RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
                        PostacMapy = WniosekP1PostacMapy.Wektorowa,
                        SkalaMapy = WniosekP1SkalaMapy.S500,
                        DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju,
                            JednostkiPodzialuTerytKraju = ["2410054"],
                        },
                        DodatkoweWyjasnienia = "Wyjaśnienia nr 2",
                    },
                    new WniosekP1
                    {
                        RodzajMapy = WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow,
                        PostacMapy = WniosekP1PostacMapy.Drukowana,
                        LiczbaEgzemplarzyMapyDrukowanej = 2,
                        SkalaMapy = WniosekP1SkalaMapy.S2000,
                        FormatWydrukuMapy = WniosekP1FormatWydrukuMapy.A1,
                        KolorystykaWydrukuMapy = WniosekP1KolorystykaWydrukuMapy.CzarnoBiala,
                        DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju,
                            JednostkiPodzialuTerytKraju = ["2410054"],
                        },
                        DodatkoweWyjasnienia = "Wyjaśnienia nr 3",
                    },
                ],

                // P2
                WnioskiP2 =
                [
                    new WniosekP2
                    {
                        ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe,
                        WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne],
                        ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.PelnaInformacja,
                        WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
                        InteresPrawnyWynikajacyZ = "pełnomocnictwa",
                        InteresPrawnyWZwiazkuZ = "-",
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            JednostkiPodzialuDlaCelowEGiB =
                            [
                                "246301_1.0004.3964/164",
                                "246301_1.0004.3964/165"
                            ],
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                        },
                        DodatkoweWyjasnienia = "Punkty graniczne związane z zamówionymi działkami",
                    },
                    new WniosekP2
                    {
                        ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
                        WybraneObiekty = [WniosekP2WybranyObiektEGiB.PunktyGraniczne],
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            JednostkiPodzialuDlaCelowEGiB =
                            [
                                "246301_1.0004.3964/164",
                                "246301_1.0004.3964/165"
                            ],
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                        },
                        DodatkoweWyjasnienia = "Punkty graniczne związane z zamówionymi działkami",
                    },
                ],

                // P3
                WnioskiP3 =
                [
                    new WniosekP3
                    {
                        ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy,
                        WybraneKlasy = [WniosekP3WybranaKlasaGESUT.SiecWodociagowa, WniosekP3WybranaKlasaGESUT.SiecKanalizacyjna],
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                            WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000(),
                        },
                    }
                ],

                // P4
                WnioskiP4 =
                [
                    new WniosekP4
                    {
                        ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych,
                        WybraneZbiory =
                        [
                            WniosekP4WybranyZbiorDanychBDOT500.SportRekreacja,
                            WniosekP4WybranyZbiorDanychBDOT500.Budowle,
                        ],
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                            WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000(),
                        },
                    }
                ],

                // P5
                WnioskiP5 =
                [
                    new WniosekP5
                    {
                        KopieRejestrow = [WniosekP5KopiaRejestru.Budynkow],
                        KopieKartotek = [WniosekP5KopiaKartoteki.Budynkow],
                        WykazySkorowidze = [WniosekP5WykazSkorowidz.PodmiotowEGiB],
                        PostacMaterialow = [WniosekP5PostacMaterialu.Elektroniczna],
                        WnioskodawcaInteres = WniosekP5WnioskodawcaInteres.WlascicielLubWladajacy,
                        InteresPrawnyWynikajacyZ = null,
                        InteresPrawnyWZwiazkuZ = null,
                        DaneIdentyfikujaceObszar = new WniosekP5DaneIdentyfikujaceObszar()
                        {
                            RodzajDanychIdentyfikujacychObszar = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                            JednostkiPodzialuDlaCelowEGiB =
                            [
                                "241005_4.0001",
                                "241005_4.0002"
                                ],
                            DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia związane z obszarem",
                        },
                        DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia i uwagi wnioskodawcy",
                    },
                    new WniosekP5
                    {
                        KopieRejestrow = [WniosekP5KopiaRejestru.Gruntow],
                        ZakresRejestru = WniosekP5ZakresRejestru.WPelnymZakresie,
                        KopieKartotek =  [WniosekP5KopiaKartoteki.Lokali],
                        WykazySkorowidze = [WniosekP5WykazSkorowidz.PodmiotowEGiB],
                        PostacMaterialow = [WniosekP5PostacMaterialu.Elektroniczna],
                        WnioskodawcaInteres = WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
                        InteresPrawnyWynikajacyZ = "pełnomocnictwa",
                        InteresPrawnyWZwiazkuZ = "-",
                        DaneIdentyfikujaceObszar = new WniosekP5DaneIdentyfikujaceObszar
                        {
                            JednostkiPodzialuDlaCelowEGiB =
                            [
                                "241005_4",
                                "241005_5"
                            ],
                            RodzajDanychIdentyfikujacychObszar = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                            DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia związane z obszarem",
                        },
                        DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia i uwagi wnioskodawcy",
                    },
                ],

                // P6
                WnioskiP6 =
                [
                    new WniosekP6
                    {
                        ZakresyMaterialow = [WniosekP6ZakresMaterialu.InneNiewymienione, WniosekP6ZakresMaterialu.InneNiewymienione],
                        InneNiewymienione ="Archiwalna mapa katastralna",
                        PostacMaterialow = [WniosekP6PostacMaterialu.Elektroniczna],
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            ObszarOkreslonyWektorowoWUklInnym = GetMultiPolygonSridOther(),
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
                        },
                        DodatkoweWyjasnienia = "Mapa katastralna w skali 1:2880",
                    },
                    new WniosekP6
                    {
                        ZakresyMaterialow = [WniosekP6ZakresMaterialu.InneNiewymienione],
                        InneNiewymienione = "Pierworysy",
                        PostacMaterialow = [WniosekP6PostacMaterialu.Drukowana],
                        LiczbaEgzemplarzy = 1,
                        DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                        {
                            ObszarOkreslonyWektorowoWUklInnym = GetMultiPolygonSridOther(),
                            RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
                        },
                        DodatkoweWyjasnienia = "Mapa katastralna w skali 1:2880",
                    },
                ],
            };
        }
    }
    public static WniosekP1 SampleWniosekP1
    {
        get
        {
            return new WniosekP1
            {
                RodzajMapy = WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow,
                PostacMapy = WniosekP1PostacMapy.Rastrowa,
                SkalaMapy = WniosekP1SkalaMapy.S1000,
                DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
                {
                    RodzajDanychIdentyfikujacychObszar = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju,
                    JednostkiPodzialuTerytKraju = ["2410054"],
                },
                DodatkoweWyjasnienia = "Wyjaśnienia nr 1",
            };
        }
    }
    public static WniosekP2 SampleWniosekP2
    {
        get
        {
            return new WniosekP2
            {
                ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe,
                WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne],
                ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.PelnaInformacja,
                WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych,
                InteresPrawnyWynikajacyZ = "pełnomocnictwa",
                InteresPrawnyWZwiazkuZ = "-",
                DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                {
                    JednostkiPodzialuDlaCelowEGiB =
                            [
                                "246301_1.0004.3964/164",
                                "246301_1.0004.3964/165"
                            ],
                    RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                },
                DodatkoweWyjasnienia = "Punkty graniczne związane z zamówionymi działkami",
            };
        }
    }
    public static WniosekP3 SampleWniosekP3
    {
        get
        {
            return new WniosekP3
            {
                ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy,
                WybraneKlasy = [WniosekP3WybranaKlasaGESUT.SiecWodociagowa, WniosekP3WybranaKlasaGESUT.SiecKanalizacyjna],
                DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                {
                    RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                    WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000(),
                },
            };
        }
    }
    public static WniosekP4 SampleWniosekP4
    {
        get
        {
            return new WniosekP4
            {
                ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych,
                WybraneZbiory =
                        [
                            WniosekP4WybranyZbiorDanychBDOT500.SportRekreacja,
                            WniosekP4WybranyZbiorDanychBDOT500.Budowle,
                        ],
                DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                {
                    RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
                    WspolrzedneWielokataWUkl2000 = GetMultiPolygonSrid2000(),
                },
            };
        }
    }
    public static WniosekP5 SampleWniosekP5
    {
        get
        {
            return new WniosekP5
            {
                KopieRejestrow = [WniosekP5KopiaRejestru.Gruntow],
                ZakresRejestru = WniosekP5ZakresRejestru.WPelnymZakresie,
                KopieKartotek = [WniosekP5KopiaKartoteki.Lokali],
                WykazySkorowidze = [WniosekP5WykazSkorowidz.PodmiotowEGiB],
                PostacMaterialow = [WniosekP5PostacMaterialu.Elektroniczna],
                WnioskodawcaInteres = WniosekP5WnioskodawcaInteres.WlascicielLubWladajacy,
                InteresPrawnyWynikajacyZ = null,
                InteresPrawnyWZwiazkuZ = null,
                DaneIdentyfikujaceObszar = new WniosekP5DaneIdentyfikujaceObszar
                {
                    JednostkiPodzialuDlaCelowEGiB =
                            [
                                "241005_4.0001"
                            ],
                    RodzajDanychIdentyfikujacychObszar = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB,
                    DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia związane z obszarem",
                },
                DodatkoweWyjasnienia = "Dodatkowe wyjaśnienia i uwagi wnioskodawcy",
            };
        }
    }
    public static WniosekP6 SampleWniosekP6
    {
        get
        {
            return new WniosekP6
            {
                ZakresyMaterialow = [WniosekP6ZakresMaterialu.InneNiewymienione, WniosekP6ZakresMaterialu.InneNiewymienione],
                InneNiewymienione = "Archiwalna mapa katastralna",
                PostacMaterialow = [WniosekP6PostacMaterialu.Elektroniczna],
                DaneIdentyfikujaceObszar = new WniosekP2346DaneIdentyfikujaceObszar
                {
                    ObszarOkreslonyWektorowoWUklInnym = GetMultiPolygonSridOther(),
                    RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
                },
                DodatkoweWyjasnienia = "Mapa katastralna w skali 1:2880",
            };
        }
    }
}

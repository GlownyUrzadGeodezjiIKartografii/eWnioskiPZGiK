using NetTopologySuite.Geometries;
using NUnit.Framework;

namespace GUGiK.PZGiK.Gml.Tests;

internal static class WniosekComparerAndAssertions
{
    private const double Tol = 0.01;

    public static void AssertExampleP1(Wniosek obj)
    {
        Assert.That(obj, Is.Not.Null);
        Assert.That(obj.WewnetrznyId, Is.EqualTo("3f06139e-f591-454b-836c-daea6b2651c3"));

        AssertWniosekP_P1(obj.WniosekP);

        Assert.That(obj.WniosekEGiB, Is.Null);
    }
    public static void AssertExampleP123456(Wniosek obj)
    {
        Assert.That(obj, Is.Not.Null);
        Assert.That(obj.WewnetrznyId, Is.EqualTo("3f06139e-f591-454b-836c-daea6b2651c3"));

        AssertWniosekP_P123456(obj.WniosekP);
        AssertWniosekEGiB_P123456(obj.WniosekEGiB);
    }

    private static void AssertWniosekP_P1(WniosekP? wniosekP)
    {
        Assert.That(wniosekP, Is.Not.Null);
        var w = wniosekP!;

        AssertWnioskodawcaOsobaFizyczna(
            w.Wnioskodawca,
            "Jan",
            "Kowalski",
            "Warszawa",
            "00-508",
            "Aleje Jerozolimskie",
            "1",
            "1A",
            null,
            null,
            "100 200 300",
            "jan.kowalski@ple.pl");

        Assert.That(w.OznaczenieWniosku, Is.EqualTo("ABC.1.1.1"));
        Assert.That(w.Data, Is.EqualTo(new DateOnly(2026, 1, 1)));

        Assert.That(w.AdresatWniosku, Is.Not.Null);
        Assert.That(w.AdresatWniosku!.RodzajAdresata, Is.EqualTo(RodzajAdresata.Organ));
        Assert.That(w.AdresatWniosku.Teryt, Is.EqualTo("2410"));
        Assert.That(w.AdresatWniosku.NazwaOrganu, Is.EqualTo("Starosta Pszczyński"));
        Assert.That(w.AdresatWniosku.NazwaJednostkiOrganizacyjnej, Is.Null);

        AssertAdres(
            w.AdresatWniosku.Adres,
            "Pszczyna",
            "43-200",
            "3 Maja",
            "10",
            null,
            null);

        AssertSequenceEqual(
            w.OkreslenieMaterialow,
            WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow);

        Assert.That(w.CelPobraniaMaterialow, Is.EqualTo(WniosekPCelPobraniaMaterialow.DlaPotrzebWlasnych));

        AssertOsobaDoKontaktu(w.OsobaWyznaczonaDoKontaktu, "Maria", "Kowalska", "maria.kowalska@ple.pl", "200 300 400");

        Assert.That(w.SposobyUdostepnienia.Count, Is.EqualTo(1));
        Assert.That(w.SposobyUdostepnienia[0], Is.EqualTo(WniosekPSposobUdostepnienia.InnySposobOdbioru));
        Assert.That(w.InnySposobOdbioru, Is.EqualTo("odbiór za pomocą gołębia"));

        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Dodatkowe wyjaśnienia"));

        Assert.That(w.WnioskiP1, Is.Not.Null);
        Assert.That(w.WnioskiP1!.Count, Is.EqualTo(3));

        AssertP1_1(w.WnioskiP1[0]);
        AssertP1_2(w.WnioskiP1[1]);
        AssertP1_3(w.WnioskiP1[2]);

        Assert.That(w.WnioskiP2, Is.Empty);
        Assert.That(w.WnioskiP3, Is.Empty);
        Assert.That(w.WnioskiP4, Is.Empty);
        Assert.That(w.WnioskiP5, Is.Empty);
        Assert.That(w.WnioskiP6, Is.Empty);
    }

    private static void AssertWniosekP_P123456(WniosekP? wniosekP)
    {
        Assert.That(wniosekP, Is.Not.Null);
        var w = wniosekP!;

        AssertWnioskodawcaOsobaFizyczna(
            w.Wnioskodawca,
            "Jan",
            "Kowalski",
            "Warszawa",
            "00-508",
            "Aleje Jerozolimskie",
            "1",
            "1A",
            null,
            null,
            "100 200 300",
            "jan.kowalski@ple.pl");

        Assert.That(w.OznaczenieWniosku, Is.EqualTo("ABC.1.1.1"));
        Assert.That(w.Data, Is.EqualTo(new DateOnly(2026, 1, 1)));

        Assert.That(w.AdresatWniosku, Is.Not.Null);
        Assert.That(w.AdresatWniosku!.RodzajAdresata, Is.EqualTo(RodzajAdresata.Organ));
        Assert.That(w.AdresatWniosku.Teryt, Is.EqualTo("2410"));
        Assert.That(w.AdresatWniosku.NazwaOrganu, Is.EqualTo("Starosta Pszczyński"));
        Assert.That(w.AdresatWniosku.NazwaJednostkiOrganizacyjnej, Is.Null);

        AssertAdres(
            w.AdresatWniosku.Adres,
            "Pszczyna",
            "43-200",
            "3 Maja",
            "10",
            null,
            null);

        AssertSequenceEqual(
            w.OkreslenieMaterialow,
            WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow,
            WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow,
            WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu,
            WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych,
            WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB,
            WniosekPOkreslenieMaterialow.InneMaterialy);

        Assert.That(w.CelPobraniaMaterialow, Is.EqualTo(WniosekPCelPobraniaMaterialow.DlaPotrzebWlasnych));

        AssertOsobaDoKontaktu(w.OsobaWyznaczonaDoKontaktu, "Maria", "Kowalska", "maria.kowalska@ple.pl", "200 300 400");

        Assert.That(w.SposobyUdostepnienia.Count, Is.EqualTo(1));
        Assert.That(w.SposobyUdostepnienia[0], Is.EqualTo(WniosekPSposobUdostepnienia.WysylkaNaAdresInny));

        AssertAdres(
            w.WysylkaNaAdresInny,
            "Warszawa",
            "00-653",
            "Nowowiejska",
            "1",
            "1B",
            null);

        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Dodatkowe wyjaśnienia"));

        Assert.That(w.WnioskiP1, Is.Not.Null);
        Assert.That(w.WnioskiP1!.Count, Is.EqualTo(3));

        AssertP1_1(w.WnioskiP1[0]);
        AssertP1_2(w.WnioskiP1[1]);
        AssertP1_3(w.WnioskiP1[2]);

        Assert.That(w.WnioskiP2, Is.Not.Null);
        Assert.That(w.WnioskiP2!.Count, Is.EqualTo(2));

        AssertP2_1(w.WnioskiP2[0]);
        AssertP2_2(w.WnioskiP2[1]);

        Assert.That(w.WnioskiP3, Is.Not.Null);
        Assert.That(w.WnioskiP3!.Count, Is.EqualTo(1));
        AssertP3_1(w.WnioskiP3[0]);

        Assert.That(w.WnioskiP4, Is.Not.Null);
        Assert.That(w.WnioskiP4!.Count, Is.EqualTo(1));
        AssertP4_1(w.WnioskiP4[0]);

        Assert.That(w.WnioskiP5, Is.Not.Null);
        Assert.That(w.WnioskiP5!.Count, Is.EqualTo(2));
        AssertP5_1(w.WnioskiP5[0]);
        AssertP5_2(w.WnioskiP5[1]);

        Assert.That(w.WnioskiP6, Is.Not.Null);
        Assert.That(w.WnioskiP6!.Count, Is.EqualTo(2));
        AssertP6_1(w.WnioskiP6[0]);
        AssertP6_2(w.WnioskiP6[1]);
    }

    private static void AssertWniosekEGiB_P123456(WniosekEGiB? wniosekEGiB)
    {
        Assert.That(wniosekEGiB, Is.Not.Null);
        var w = wniosekEGiB!;

        AssertWnioskodawcaOsobaFizyczna(
            w.Wnioskodawca,
            "Jan",
            "Kowalski",
            "Warszawa",
            "00-508",
            "Aleje Jerozolimskie",
            "1",
            "1A",
            "00210112351",
            null,
            "100 200 300",
            "jan.kowalski@ple.pl");

        Assert.That(w.OznaczenieWniosku, Is.EqualTo("ABC.1.1.2"));
        Assert.That(w.Data, Is.EqualTo(new DateOnly(2026, 2, 3)));

        Assert.That(w.AdresatWniosku, Is.Not.Null);
        Assert.That(w.AdresatWniosku!.RodzajAdresata, Is.EqualTo(RodzajAdresata.Organ));
        Assert.That(w.AdresatWniosku.Teryt, Is.EqualTo("2410"));
        Assert.That(w.AdresatWniosku.NazwaOrganu, Is.EqualTo("Starosta Pszczyński"));
        Assert.That(w.AdresatWniosku.NazwaJednostkiOrganizacyjnej, Is.Null);

        AssertAdres(
            w.AdresatWniosku.Adres,
            "Pszczyna",
            "43-200",
            "3 Maja",
            "10",
            null,
            null);

        Assert.That(w.OznaczenieKancelaryjne, Is.Null);

        AssertSequenceEqual(
            w.PrzedmiotyWniosku,
            WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow,
            WniosekEGiBPrzedmiotWniosku.WyrysZMapyEwidencyjnej);

        Assert.That(w.DaneIdentyfikujaceNieruchomosc, Is.Not.Null);
        Assert.That(w.DaneIdentyfikujaceNieruchomosc!.Powiat, Is.EqualTo("2410"));
        Assert.That(w.DaneIdentyfikujaceNieruchomosc.Gmina, Is.EqualTo("241005_4"));
        Assert.That(w.DaneIdentyfikujaceNieruchomosc.Obreb, Is.EqualTo("241005_4.0001"));
        Assert.That(w.DaneIdentyfikujaceNieruchomosc.Adres, Is.Null);
        Assert.That(w.DaneIdentyfikujaceNieruchomosc.NrJednostkiRejestrowej, Is.Null);

        AssertSequenceEqual(w.DaneIdentyfikujaceNieruchomosc.NumeryDzialekEwidencyjnych, "1131");
        AssertNullOrEmpty(w.DaneIdentyfikujaceNieruchomosc.NumeryBudynkow);
        AssertNullOrEmpty(w.DaneIdentyfikujaceNieruchomosc.NumeryLokali);
        AssertNullOrEmpty(w.DaneIdentyfikujaceNieruchomosc.NumeryKw);

        Assert.That(w.WnioskodawcaInteres, Is.EqualTo(WniosekEGiBWnioskodawcaInteres.WlascicielLubWladajacy));

        AssertOsobaDoKontaktu(w.OsobaWyznaczonaDoKontaktu, "Maria", "Kowalska", "maria.kowalska@ple.pl", "200 300 400");

        Assert.That(w.InteresPrawnyWynikajacyZ, Is.Null);
        Assert.That(w.InteresPrawnyWZwiazkuZ, Is.Null);

        AssertSequenceEqual(
            w.PostacDokumentow,
            WniosekEGiBPostacDokumentu.Elektroniczna,
            WniosekEGiBPostacDokumentu.Papierowa);

        AssertSequenceEqual(w.SposobyOdbioru, WniosekEGiBSposobOdbioru.OdbiorOsobisty);

        Assert.That(w.WysylkaNaAdresInny, Is.Null);
        Assert.That(w.InnySposobOdbioru, Is.Null);
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Wypis w postaci papierowej, wyrys w postaci elektrocznej"));
    }

    private static void AssertP1_1(WniosekP1 w)
    {
        Assert.That(w.RodzajMapy, Is.EqualTo(WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow));
        Assert.That(w.PostacMapy, Is.EqualTo(WniosekP1PostacMapy.Rastrowa));
        Assert.That(w.LiczbaEgzemplarzyMapyDrukowanej, Is.Null);
        Assert.That(w.SkalaMapy, Is.EqualTo(WniosekP1SkalaMapy.S1000));
        Assert.That(w.FormatWydrukuMapy, Is.Null);
        Assert.That(w.KolorystykaWydrukuMapy, Is.Null);
        AssertP1Obszar(w.DaneIdentyfikujaceObszar, "2410054");
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Wyjaśnienia nr 1"));
    }

    private static void AssertP1_2(WniosekP1 w)
    {
        Assert.That(w.RodzajMapy, Is.EqualTo(WniosekP1RodzajMapy.Zasadnicza));
        Assert.That(w.PostacMapy, Is.EqualTo(WniosekP1PostacMapy.Wektorowa));
        Assert.That(w.LiczbaEgzemplarzyMapyDrukowanej, Is.Null);
        Assert.That(w.SkalaMapy, Is.EqualTo(WniosekP1SkalaMapy.S500));
        Assert.That(w.FormatWydrukuMapy, Is.Null);
        Assert.That(w.KolorystykaWydrukuMapy, Is.Null);
        AssertP1Obszar(w.DaneIdentyfikujaceObszar, "2410054");
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Wyjaśnienia nr 2"));
    }

    private static void AssertP1_3(WniosekP1 w)
    {
        Assert.That(w.RodzajMapy, Is.EqualTo(WniosekP1RodzajMapy.EwidencjiGruntowIBudynkow));
        Assert.That(w.PostacMapy, Is.EqualTo(WniosekP1PostacMapy.Drukowana));
        Assert.That(w.LiczbaEgzemplarzyMapyDrukowanej, Is.EqualTo(2));
        Assert.That(w.SkalaMapy, Is.EqualTo(WniosekP1SkalaMapy.S2000));
        Assert.That(w.FormatWydrukuMapy, Is.EqualTo(WniosekP1FormatWydrukuMapy.A1));
        Assert.That(w.KolorystykaWydrukuMapy, Is.EqualTo(WniosekP1KolorystykaWydrukuMapy.CzarnoBiala));
        AssertP1Obszar(w.DaneIdentyfikujaceObszar, "2410054");
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Wyjaśnienia nr 3"));
    }

    private static void AssertP2_1(WniosekP2 w)
    {
        Assert.That(w.ZbiorDanych, Is.EqualTo(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe));
        AssertSequenceEqual(w.WybraneObiekty, WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne);
        Assert.That(w.ZakresDzialkiEwidencyjne, Is.EqualTo(WniosekP2ZakresEGiB.PelnaInformacja));

        Assert.That(w.WnioskodawcaInteres, Is.EqualTo(WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych));
        Assert.That(w.InteresPrawnyWynikajacyZ, Is.EqualTo("pełnomocnictwa"));
        Assert.That(w.InteresPrawnyWZwiazkuZ, Is.EqualTo("-"));

        AssertP2345Obszar_JednostkiEwid(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Punkty graniczne związane z zamówionymi działkami"));
    }

    private static void AssertP2_2(WniosekP2 w)
    {
        Assert.That(w.ZbiorDanych, Is.EqualTo(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe));
        AssertSequenceEqual(w.WybraneObiekty, WniosekP2WybranyObiektEGiB.PunktyGraniczne);
        Assert.That(w.ZakresDzialkiEwidencyjne, Is.Null);

        Assert.That(w.WnioskodawcaInteres, Is.EqualTo(WniosekP2WnioskodawcaInteres.WlascicielLubWladajacy));
        Assert.That(w.InteresPrawnyWynikajacyZ, Is.Null);
        Assert.That(w.InteresPrawnyWZwiazkuZ, Is.Null);

        AssertP2345Obszar_JednostkiEwid(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Punkty graniczne związane z zamówionymi działkami"));
    }

    private static void AssertP3_1(WniosekP3 w)
    {
        Assert.That(w.ZakresBazy, Is.EqualTo(WniosekP3ZakresBazyGESUT.WybraneKlasy));
        AssertSequenceEqual(
            w.WybraneKlasy,
            WniosekP3WybranaKlasaGESUT.SiecTelekomunikacyjna,
            WniosekP3WybranaKlasaGESUT.SiecWodociagowa);
        AssertP3Geometry(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.Null);
    }
    private static void AssertP4_1(WniosekP4 w)
    {
        Assert.That(w.ZakresBazy, Is.EqualTo(WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych));
        AssertSequenceEqual(
            w.WybraneZbiory,
            WniosekP4WybranyZbiorDanychBDOT500.SportRekreacja,
            WniosekP4WybranyZbiorDanychBDOT500.Budowle);
        AssertP4Geometry(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.Null);
    }

    private static void AssertP5_1(WniosekP5 w)
    {
        AssertSequenceEqual(w.KopieRejestrow, WniosekP5KopiaRejestru.Budynkow);
        Assert.That(w.ZakresRejestru, Is.Null);
        AssertSequenceEqual(w.KopieKartotek, WniosekP5KopiaKartoteki.Budynkow);
        AssertSequenceEqual(w.WykazySkorowidze, WniosekP5WykazSkorowidz.PodmiotowEGiB);
        AssertSequenceEqual(w.PostacMaterialow, WniosekP5PostacMaterialu.Elektroniczna);

        Assert.That(w.WnioskodawcaInteres, Is.EqualTo(WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych));
        Assert.That(w.InteresPrawnyWynikajacyZ, Is.EqualTo("pełnomocnictwa"));
        Assert.That(w.InteresPrawnyWZwiazkuZ, Is.EqualTo("-"));

        AssertP5Obszar(w.DaneIdentyfikujaceObszar, "241005_4.0001", "241005_4.0002");
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Dodatkowe wyjaśnienia i uwagi wnioskodawcy"));
    }

    private static void AssertP5_2(WniosekP5 w)
    {
        AssertSequenceEqual(w.KopieRejestrow, WniosekP5KopiaRejestru.Gruntow);
        Assert.That(w.ZakresRejestru, Is.EqualTo(WniosekP5ZakresRejestru.WPelnymZakresie));
        AssertSequenceEqual(w.KopieKartotek, WniosekP5KopiaKartoteki.Lokali);
        AssertSequenceEqual(w.WykazySkorowidze, WniosekP5WykazSkorowidz.PodmiotowEGiB);
        AssertSequenceEqual(w.PostacMaterialow, WniosekP5PostacMaterialu.Elektroniczna);

        Assert.That(w.WnioskodawcaInteres, Is.EqualTo(WniosekP5WnioskodawcaInteres.WlascicielLubWladajacy));
        Assert.That(w.InteresPrawnyWynikajacyZ, Is.Null);
        Assert.That(w.InteresPrawnyWZwiazkuZ, Is.Null);

        AssertP5Obszar(w.DaneIdentyfikujaceObszar, "241005_4", "241005_5");
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Dodatkowe wyjaśnienia i uwagi wnioskodawcy"));
    }

    private static void AssertP6_1(WniosekP6 w)
    {
        AssertSequenceEqual(w.ZakresyMaterialow, WniosekP6ZakresMaterialu.InneNiewymienione);
        Assert.That(w.InneNiewymienione, Is.EqualTo("Archiwalna mapa katastralna"));
        AssertSequenceEqual(w.PostacMaterialow, WniosekP6PostacMaterialu.Elektroniczna);
        Assert.That(w.LiczbaEgzemplarzy, Is.Null);
        AssertP6Geometry(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Mapa katastralna w skali 1:2880"));
    }

    private static void AssertP6_2(WniosekP6 w)
    {
        AssertSequenceEqual(w.ZakresyMaterialow, WniosekP6ZakresMaterialu.InneNiewymienione);
        Assert.That(w.InneNiewymienione, Is.EqualTo("Pierworysy"));
        AssertSequenceEqual(w.PostacMaterialow, WniosekP6PostacMaterialu.Drukowana);
        Assert.That(w.LiczbaEgzemplarzy, Is.EqualTo(1));
        AssertP6Geometry(w.DaneIdentyfikujaceObszar);
        Assert.That(w.DodatkoweWyjasnienia, Is.EqualTo("Mapa katastralna w skali 1:2880"));
    }

    private static void AssertWnioskodawcaOsobaFizyczna(
        Wnioskodawca? w,
        string imie,
        string nazwisko,
        string miejscowosc,
        string kodPocztowy,
        string ulica,
        string numerBudynku,
        string? numerLokalu,
        string? pesel,
        string? regon,
        string nrTelefonu,
        string email)
    {
        Assert.That(w, Is.Not.Null);
        Assert.That(w!.Imie, Is.EqualTo(imie));
        Assert.That(w.Nazwisko, Is.EqualTo(nazwisko));
        Assert.That(w.Nazwa, Is.Null);
        Assert.That(w.RodzajWnioskodawcy, Is.EqualTo(RodzajWnioskodawcy.OsobaFizyczna));

        AssertAdres(w.Adres, miejscowosc, kodPocztowy, ulica, numerBudynku, numerLokalu, null);

        Assert.That(w.Pesel, Is.EqualTo(pesel));
        Assert.That(w.Regon, Is.EqualTo(regon));
        Assert.That(w.NrTelefonu, Is.EqualTo(nrTelefonu));
        Assert.That(w.Email, Is.EqualTo(email));
    }

    private static void AssertAdres(
        Adres? adres,
        string miejscowosc,
        string kodPocztowy,
        string ulica,
        string numerBudynku,
        string? numerLokalu,
        string? eDoreczenie)
    {
        Assert.That(adres, Is.Not.Null);
        Assert.That(adres!.Miejscowosc, Is.EqualTo(miejscowosc));
        Assert.That(adres.KodPocztowy, Is.EqualTo(kodPocztowy));
        Assert.That(adres.Ulica, Is.EqualTo(ulica));
        Assert.That(adres.NumerBudynku, Is.EqualTo(numerBudynku));
        Assert.That(adres.NumerLokalu, Is.EqualTo(numerLokalu));
        Assert.That(adres.EDoreczenie, Is.EqualTo(eDoreczenie));
    }

    private static void AssertOsobaDoKontaktu(OsobaDoKontaktu? osoba, string imie, string nazwisko, string email, string nrTelefonu)
    {
        Assert.That(osoba, Is.Not.Null);
        Assert.That(osoba!.Imie, Is.EqualTo(imie));
        Assert.That(osoba.Nazwisko, Is.EqualTo(nazwisko));
        Assert.That(osoba.Email, Is.EqualTo(email));
        Assert.That(osoba.NrTelefonu, Is.EqualTo(nrTelefonu));
    }

    private static void AssertP1Obszar(WniosekP1DaneIdentyfikujaceObszar? obszar, string jednostkaTeryt)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju));
        Assert.That(obszar.GodloArkuszaMapy, Is.Null);
        AssertSequenceEqual(obszar.JednostkiPodzialuTerytKraju, jednostkaTeryt);
        AssertNullOrEmpty(obszar.JednostkiPodzialuDlaCelowEGiB);
        Assert.That(obszar.WspolrzedneWielokataWUkl2000, Is.Null);
        Assert.That(obszar.WspolrzedneWielokataWUklInnym, Is.Null);
        Assert.That(obszar.LiczbaZalacznikowGraficznych, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUkl2000, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUklInnym, Is.Null);
    }

    private static void AssertP2345Obszar_JednostkiEwid(WniosekP2346DaneIdentyfikujaceObszar? obszar)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB));
        AssertNullOrEmpty(obszar.JednostkiPodzialuTerytKraju);
        AssertSequenceEqual(
            obszar.JednostkiPodzialuDlaCelowEGiB,
            "246301_1.0004.3964/164",
            "246301_1.0004.3964/165");
        Assert.That(obszar.WspolrzedneWielokataWUkl2000, Is.Null);
        Assert.That(obszar.WspolrzedneWielokataWUklInnym, Is.Null);
        Assert.That(obszar.LiczbaZalacznikowGraficznych, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUkl2000, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUklInnym, Is.Null);
    }

    private static void AssertP5Obszar(WniosekP5DaneIdentyfikujaceObszar? obszar, params string[] expected)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB));
        AssertNullOrEmpty(obszar.JednostkiPodzialuTerytKraju);
        AssertSequenceEqual(
            obszar.JednostkiPodzialuDlaCelowEGiB,
            expected);
        Assert.That(obszar.DodatkoweWyjasnienia, Is.EqualTo("Dodatkowe wyjaśnienia związane z obszarem"));
    }

    private static void AssertP3Geometry(WniosekP2346DaneIdentyfikujaceObszar? obszar)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000));
        AssertNullOrEmpty(obszar.JednostkiPodzialuTerytKraju);
        AssertNullOrEmpty(obszar.JednostkiPodzialuDlaCelowEGiB);
        Assert.That(obszar.WspolrzedneWielokataWUklInnym, Is.Null);
        Assert.That(obszar.LiczbaZalacznikowGraficznych, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUkl2000, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUklInnym, Is.Null);

        AssertPolygon(obszar.WspolrzedneWielokataWUkl2000, 2177, 5, new[]
        {
            new Coordinate(5522372.90, 6573620.45),
            new Coordinate(5522372.91, 6573636.62),
            new Coordinate(5522413.49, 6573636.59),
            new Coordinate(5522413.48, 6573620.42),
            new Coordinate(5522372.90, 6573620.45)
        });
    }

    private static void AssertP4Geometry(WniosekP2346DaneIdentyfikujaceObszar? obszar)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUklInnym));
        AssertNullOrEmpty(obszar.JednostkiPodzialuTerytKraju);
        AssertNullOrEmpty(obszar.JednostkiPodzialuDlaCelowEGiB);
        Assert.That(obszar.WspolrzedneWielokataWUkl2000, Is.Null);
        Assert.That(obszar.LiczbaZalacznikowGraficznych, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUkl2000, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUklInnym, Is.Null);

        AssertPolygonStartEnd(obszar.WspolrzedneWielokataWUklInnym, 2180, 11, 509362.34214, 721294.74062);
    }

    private static void AssertP6Geometry(WniosekP2346DaneIdentyfikujaceObszar? obszar)
    {
        Assert.That(obszar, Is.Not.Null);
        Assert.That(obszar!.RodzajDanychIdentyfikujacychObszar, Is.EqualTo(WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym));
        AssertNullOrEmpty(obszar.JednostkiPodzialuTerytKraju);
        AssertNullOrEmpty(obszar.JednostkiPodzialuDlaCelowEGiB);
        Assert.That(obszar.WspolrzedneWielokataWUkl2000, Is.Null);
        Assert.That(obszar.WspolrzedneWielokataWUklInnym, Is.Null);
        Assert.That(obszar.LiczbaZalacznikowGraficznych, Is.Null);
        Assert.That(obszar.ObszarOkreslonyWektorowoWUkl2000, Is.Null);

        AssertPolygonStartEnd(obszar.ObszarOkreslonyWektorowoWUklInnym, 2180, 6, 461388.91, 552053.14);
    }

    private static void AssertPolygon(Geometry? geometry, int srid, int pointCount, Coordinate[] expected)
    {
        Assert.That(geometry, Is.Not.Null);
        Assert.That(geometry!.IsEmpty, Is.False);
        Assert.That(geometry.SRID, Is.EqualTo(srid));
        Assert.That(geometry.NumGeometries, Is.EqualTo(1));
        Assert.That(geometry.IsValid, Is.True);

        var polygon = geometry.GetGeometryN(0) as Polygon;
        Assert.That(polygon, Is.Not.Null);
        Assert.That(polygon!.ExteriorRing.IsClosed, Is.True);

        var coords = polygon.ExteriorRing.Coordinates;
        Assert.That(coords, Is.Not.Null);
        Assert.That(coords.Length, Is.EqualTo(pointCount));

        for (var i = 0; i < expected.Length; i++)
        {
            Assert.That(coords[i].X, Is.EqualTo(expected[i].X).Within(Tol));
            Assert.That(coords[i].Y, Is.EqualTo(expected[i].Y).Within(Tol));
        }
    }

    private static void AssertPolygonStartEnd(Geometry? geometry, int srid, int pointCount, double startX, double startY)
    {
        Assert.That(geometry, Is.Not.Null);
        Assert.That(geometry!.IsEmpty, Is.False);
        Assert.That(geometry.SRID, Is.EqualTo(srid));
        Assert.That(geometry.NumGeometries, Is.EqualTo(1));
        Assert.That(geometry.IsValid, Is.True);

        var polygon = geometry.GetGeometryN(0) as Polygon;
        Assert.That(polygon, Is.Not.Null);
        Assert.That(polygon!.ExteriorRing.IsClosed, Is.True);

        var coords = polygon.ExteriorRing.Coordinates;
        Assert.That(coords, Is.Not.Null);
        Assert.That(coords.Length, Is.EqualTo(pointCount));

        Assert.That(coords[0].X, Is.EqualTo(startX).Within(Tol));
        Assert.That(coords[0].Y, Is.EqualTo(startY).Within(Tol));
        Assert.That(coords[coords.Length - 1].X, Is.EqualTo(startX).Within(Tol));
        Assert.That(coords[coords.Length - 1].Y, Is.EqualTo(startY).Within(Tol));
    }

    private static void AssertNullOrEmpty<T>(ICollection<T>? items)
    {
        if (items == null)
        {
            return;
        }

        Assert.That(items.Count, Is.EqualTo(0));
    }

    private static void AssertSequenceEqual<T>(ICollection<T>? actual, params T[] expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual!.Count, Is.EqualTo(expected.Length));

        var i = 0;

        foreach (var item in actual)
        {
            Assert.That(item, Is.EqualTo(expected[i]));
            i++;
        }
    }


}

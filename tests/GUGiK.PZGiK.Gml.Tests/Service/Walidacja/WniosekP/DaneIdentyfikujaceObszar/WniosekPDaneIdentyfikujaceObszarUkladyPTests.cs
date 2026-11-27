using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekPDaneIdentyfikujaceObszarUkladyPTests
{
    [Test]
    public void PowinienUtworzycPoprawnyP5ObszarIdentyfikatory()
    {
        var p5 = TestWniosekFactory.CreateValidP5();
        var dane = p5.DaneIdentyfikujaceObszar!;

        dane.JednostkiPodzialuDlaCelowEGiB.Should().NotBeEmpty();

        foreach (var value in dane.JednostkiPodzialuDlaCelowEGiB)
        {
            EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP5(value)
                .Should().BeTrue();
        }
    }

    [TestCaseSource(nameof(PLayoutCases))]
    public async Task PowinienPrzejsc_GdyPUkladJestDozwolony(PLayoutCase testCase)
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        var model = GetFirstModelItem(wniosek.WniosekP!, testCase.Form);
        ApplyLayout(model, testCase);

        var valid = await Validate(wniosek);
        var validItem = GetFirstValidItem(valid.WniosekP.Value!, testCase.Form);
        var validation = GetValidation(validItem);

        validation.IsFail().Should().BeFalse(testCase.Name);
    }

    [TestCase("1412")]
    [TestCase("1412011")]
    public void PowinienPrzejsc_GdyP5_TerytJestPowiatLubGmina(string value)
    {
        IsValidP5Teryt(value).Should().BeTrue();
    }

    [TestCase("14")]
    [TestCase("141")]
    [TestCase("14120")]
    [TestCase("141201")]
    [TestCase("14120111")]
    [TestCase("abcd")]
    [TestCase("")]
    [TestCase(null)]
    public void PowinienOdrzucic_GdyP5_TerytJestNiepoprawny(string? value)
    {
        IsValidP5Teryt(value).Should().BeFalse();
    }

    [TestCase("1412")]
    [TestCase("1412011")]
    public void PowinienPrzejsc_GdyP12346_TerytJestPowiatLubGmina(string value)
    {
        IsValidP12346Teryt(value).Should().BeTrue();
    }

    [TestCase("14")]
    [TestCase("141")]
    [TestCase("14120")]
    [TestCase("141201")]
    [TestCase("14120111")]
    [TestCase("abcd")]
    [TestCase("")]
    [TestCase(null)]
    public void PowinienOdrzucic_GdyP12346_TerytJestNiepoprawny(string? value)
    {
        IsValidP12346Teryt(value).Should().BeFalse();
    }

    [TestCase("141201_1")]
    [TestCase("141201_1.0001")]
    public void PowinienPrzejsc_GdyP5_EGiBJestJednostkaLubObreb(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP5(value)
            .Should().BeTrue();
    }

    [TestCase("141201_1.0001.25")]
    [TestCase("141201_1.0001.25/2")]
    [TestCase("14")]
    [TestCase("1412")]
    [TestCase("141201_1.0001.25/2/3")]
    [TestCase("141201_1.001")]
    [TestCase("141201_1.00001")]
    [TestCase("141201_1.0001.")]
    [TestCase("abc")]
    [TestCase("")]
    [TestCase(null)]
    public void PowinienOdrzucic_GdyP5_EGiBJestNiepoprawny(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP5(value)
            .Should().BeFalse();
    }

    [TestCase("141201_1")]
    [TestCase("141201_1.0001")]
    [TestCase("141201_1.0001.25")]
    [TestCase("141201_1.0001.25/2")]
    public void PowinienPrzejsc_GdyP12346_EGiBJestJednostkaObrebLubDzialka(string value)
    {
        EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP12346(value)
            .Should().BeTrue();
    }

    [TestCase("14")]
    [TestCase("1412")]
    [TestCase("141201_1.0001.25/2/3")]
    [TestCase("141201_1.001")]
    [TestCase("141201_1.00001")]
    [TestCase("141201_1.0001.")]
    [TestCase("abc")]
    [TestCase("")]
    [TestCase(null)]
    public void PowinienOdrzucic_GdyP12346_EGiBJestNiepoprawny(string? value)
    {
        EGiBRegexPatterns.IsValidJednostkaPodzialuDlaCelowEGiBWniosekP12346(value)
            .Should().BeFalse();
    }

    private static bool IsValidP5Teryt(string? value)
        => TERYTRegexPatterns.IsValidPowiat(value) || TERYTRegexPatterns.IsValidGmina(value);

    private static bool IsValidP12346Teryt(string? value)
        => TERYTRegexPatterns.IsValidPowiat(value) || TERYTRegexPatterns.IsValidGmina(value);

    private static IEnumerable<TestCaseData> PLayoutCases()
    {
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "D",
            "P1_001_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_MapaGodlo_PlikWektor2000_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.MapaGodlo,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "E",
            "P1_002_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_PlikWektor2000_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.PlikWektor2000,
            F.PlikRastrowyInny);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "F",
            "P1_003_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_JR_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektorInny_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektorInny,
            F.PlikRastrowy2000);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "G",
            "P1_004_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_PlikWektorInny_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "H",
            "P1_005_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "I",
            "P1_006_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "J",
            "P1_007_mapa_zasadnicza_Wojewodztwo_Powiat_Godlo",
            F.Wojewodztwo,
            F.Powiat,
            F.Godlo);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "K",
            "P1_008_mapa_zasadnicza_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "L",
            "P1_009_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "M",
            "P1_010_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "O",
            "P1_011_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "P",
            "P1_012_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "Q",
            "P1_013_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "R",
            "P1_014_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "S",
            "P1_015_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa zasadnicza",
            "T",
            "P1_016_mapa_zasadnicza_Wojewodztwo_Powiat_Gmina_Obreb_Godlo",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Godlo);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "V",
            "P1_017_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_MapaGodlo_PlikWektor2000_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.MapaGodlo,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "W",
            "P1_018_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_PlikWektor2000_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.PlikWektor2000,
            F.PlikRastrowyInny);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "X",
            "P1_019_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_JR_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektorInny_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektorInny,
            F.PlikRastrowy2000);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "Y",
            "P1_020_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_PlikWektorInny_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "Z",
            "P1_021_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AA",
            "P1_022_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AB",
            "P1_023_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat",
            F.Wojewodztwo,
            F.Powiat);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AC",
            "P1_024_mapa_ewidencji_gruntow_i_budynkow_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AD",
            "P1_025_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AE",
            "P1_026_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AG",
            "P1_027_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AH",
            "P1_028_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AI",
            "P1_029_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AJ",
            "P1_030_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AK",
            "P1_031_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P1",
            "mapa ewidencji gruntów i budynków",
            "AL",
            "P1_032_mapa_ewidencji_gruntow_i_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Godlo",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Godlo);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "E",
            "P2_001_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "F",
            "P2_002_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektor2000_Pli",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowyInny);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "G",
            "P2_003_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_JR_PlikWektorInny_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "H",
            "P2_004_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "I",
            "P2_005_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "J",
            "P2_006_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "L",
            "P2_007_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "M",
            "P2_008_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "N",
            "P2_009_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "O",
            "P2_010_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "Q",
            "P2_011_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "R",
            "P2_012_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "S",
            "P2_013_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: pełny zbiór danych (przedmiotowe i podmiotowe)",
            "T",
            "P2_014_zbior_danych_egib_pelny_zbior_danych_przedmiotowe_i_podmiotowe__Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "V",
            "P2_015_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "W",
            "P2_016_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "X",
            "P2_017_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "Y",
            "P2_018_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "Z",
            "P2_019_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AA",
            "P2_020_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AB",
            "P2_021_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AC",
            "P2_022_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AD",
            "P2_023_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AE",
            "P2_024_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AF",
            "P2_025_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AG",
            "P2_026_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AH",
            "P2_027_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AI",
            "P2_028_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AJ",
            "P2_029_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (geometryczne i opisowe)",
            "AK",
            "P2_030_zbior_danych_egib_dane_przedmiotowe_geometryczne_i_opisowe__Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AM",
            "P2_031_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AN",
            "P2_032_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AO",
            "P2_033_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AP",
            "P2_034_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AQ",
            "P2_035_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AR",
            "P2_036_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AS",
            "P2_037_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AT",
            "P2_038_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AU",
            "P2_039_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AV",
            "P2_040_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AW",
            "P2_041_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AX",
            "P2_042_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AY",
            "P2_043_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "AZ",
            "P2_044_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "BA",
            "P2_045_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko geometryczne)",
            "BB",
            "P2_046_zbior_danych_egib_dane_przedmiotowe_tylko_geometryczne__Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BD",
            "P2_047_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BE",
            "P2_048_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BF",
            "P2_049_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BG",
            "P2_050_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BH",
            "P2_051_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BI",
            "P2_052_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BJ",
            "P2_053_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BK",
            "P2_054_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BL",
            "P2_055_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BM",
            "P2_056_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BN",
            "P2_057_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BO",
            "P2_058_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BP",
            "P2_059_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BQ",
            "P2_060_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BR",
            "P2_061_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "zbiór danych egib: dane przedmiotowe (tylko opisowe)",
            "BS",
            "P2_062_zbior_danych_egib_dane_przedmiotowe_tylko_opisowe__Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BU",
            "P2_063_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BV",
            "P2_064_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BW",
            "P2_065_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BX",
            "P2_066_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BY",
            "P2_067_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "BZ",
            "P2_068_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CA",
            "P2_069_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CB",
            "P2_070_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CC",
            "P2_071_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CD",
            "P2_072_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CE",
            "P2_073_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CF",
            "P2_074_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CG",
            "P2_075_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CH",
            "P2_076_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CI",
            "P2_077_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: pełna informacja",
            "CJ",
            "P2_078_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CL",
            "P2_079_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CM",
            "P2_080_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CN",
            "P2_081_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CO",
            "P2_082_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CP",
            "P2_083_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CQ",
            "P2_084_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CR",
            "P2_085_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CS",
            "P2_086_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CT",
            "P2_087_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CU",
            "P2_088_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CV",
            "P2_089_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CW",
            "P2_090_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CX",
            "P2_091_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CY",
            "P2_092_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "CZ",
            "P2_093_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane opisowe",
            "DA",
            "P2_094_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DC",
            "P2_095_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DD",
            "P2_096_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DE",
            "P2_097_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DF",
            "P2_098_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DG",
            "P2_099_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DH",
            "P2_100_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DI",
            "P2_101_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DJ",
            "P2_102_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DK",
            "P2_103_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DL",
            "P2_104_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DM",
            "P2_105_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DN",
            "P2_106_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DO",
            "P2_107_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DP",
            "P2_108_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DQ",
            "P2_109_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: działki ewidencyjne: tylko dane geometryczne",
            "DR",
            "P2_110_wybrane_obiekty_zbioru_danych_EGiB_dzialki_ewidencyjne_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DT",
            "P2_111_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DU",
            "P2_112_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DV",
            "P2_113_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DW",
            "P2_114_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Dzialki_Budynki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki,
            F.Budynki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DX",
            "P2_115_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DY",
            "P2_116_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "DZ",
            "P2_117_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EA",
            "P2_118_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EB",
            "P2_119_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EC",
            "P2_120_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "ED",
            "P2_121_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EE",
            "P2_122_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EF",
            "P2_123_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EG",
            "P2_124_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EH",
            "P2_125_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: pełna informacja",
            "EI",
            "P2_126_wybrane_obiekty_zbioru_danych_EGiB_budynki_pelna_informacja_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EK",
            "P2_127_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EL",
            "P2_128_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EM",
            "P2_129_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EN",
            "P2_130_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EO",
            "P2_131_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EP",
            "P2_132_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EQ",
            "P2_133_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "ER",
            "P2_134_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "ES",
            "P2_135_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "ET",
            "P2_136_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EU",
            "P2_137_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EV",
            "P2_138_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EW",
            "P2_139_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EX",
            "P2_140_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EY",
            "P2_141_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane opisowe",
            "EZ",
            "P2_142_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_opisowe_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FB",
            "P2_143_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FC",
            "P2_144_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FD",
            "P2_145_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FE",
            "P2_146_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FF",
            "P2_147_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FG",
            "P2_148_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FH",
            "P2_149_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FI",
            "P2_150_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FJ",
            "P2_151_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FK",
            "P2_152_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FL",
            "P2_153_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FM",
            "P2_154_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FN",
            "P2_155_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FO",
            "P2_156_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FP",
            "P2_157_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: budynki: tylko dane geometryczne",
            "FQ",
            "P2_158_wybrane_obiekty_zbioru_danych_EGiB_budynki_tylko_dane_geometryczne_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FS",
            "P2_159_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FT",
            "P2_160_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FU",
            "P2_161_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FV",
            "P2_162_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FW",
            "P2_163_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FX",
            "P2_164_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FY",
            "P2_165_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "FZ",
            "P2_166_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GA",
            "P2_167_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GB",
            "P2_168_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GC",
            "P2_169_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GD",
            "P2_170_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GE",
            "P2_171_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GF",
            "P2_172_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GG",
            "P2_173_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: podmioty wykazane w EGiB",
            "GH",
            "P2_174_wybrane_obiekty_zbioru_danych_EGiB_podmioty_wykazane_w_EGiB_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GJ",
            "P2_175_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GK",
            "P2_176_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GL",
            "P2_177_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GM",
            "P2_178_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_Dzialki_Budynki_Lokale",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki,
            F.Budynki,
            F.Lokale);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GN",
            "P2_179_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GO",
            "P2_180_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GP",
            "P2_181_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GQ",
            "P2_182_wybrane_obiekty_zbioru_danych_EGiB_lokale_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GR",
            "P2_183_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GS",
            "P2_184_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GT",
            "P2_185_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GU",
            "P2_186_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GV",
            "P2_187_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GW",
            "P2_188_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GX",
            "P2_189_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: lokale",
            "GY",
            "P2_190_wybrane_obiekty_zbioru_danych_EGiB_lokale_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HA",
            "P2_191_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HB",
            "P2_192_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HC",
            "P2_193_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HD",
            "P2_194_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HE",
            "P2_195_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HF",
            "P2_196_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HG",
            "P2_197_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HH",
            "P2_198_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HI",
            "P2_199_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HJ",
            "P2_200_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HK",
            "P2_201_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HL",
            "P2_202_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HM",
            "P2_203_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HN",
            "P2_204_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HO",
            "P2_205_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: punkty graniczne",
            "HP",
            "P2_206_wybrane_obiekty_zbioru_danych_EGiB_punkty_graniczne_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HR",
            "P2_207_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HS",
            "P2_208_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HT",
            "P2_209_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HU",
            "P2_210_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HV",
            "P2_211_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HW",
            "P2_212_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HX",
            "P2_213_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HY",
            "P2_214_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "HZ",
            "P2_215_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IA",
            "P2_216_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IB",
            "P2_217_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IC",
            "P2_218_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "ID",
            "P2_219_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IE",
            "P2_220_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IF",
            "P2_221_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury użytków gruntowych",
            "IG",
            "P2_222_wybrane_obiekty_zbioru_danych_EGiB_kontury_uzytkow_gruntowych_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "II",
            "P2_223_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IJ",
            "P2_224_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IK",
            "P2_225_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IL",
            "P2_226_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IM",
            "P2_227_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IN",
            "P2_228_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IO",
            "P2_229_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IP",
            "P2_230_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IQ",
            "P2_231_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IR",
            "P2_232_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IS",
            "P2_233_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IT",
            "P2_234_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IU",
            "P2_235_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IV",
            "P2_236_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IW",
            "P2_237_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: kontury klasyfikacyjne",
            "IX",
            "P2_238_wybrane_obiekty_zbioru_danych_EGiB_kontury_klasyfikacyjne_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "IZ",
            "P2_239_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JA",
            "P2_240_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JB",
            "P2_241_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JC",
            "P2_242_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JD",
            "P2_243_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JE",
            "P2_244_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JF",
            "P2_245_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JG",
            "P2_246_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Adres_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JH",
            "P2_247_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JI",
            "P2_248_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JJ",
            "P2_249_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JK",
            "P2_250_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JL",
            "P2_251_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JM",
            "P2_252_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JN",
            "P2_253_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P2",
            "wybrane obiekty zbioru danych EGiB: inne obiekty EGiB",
            "JO",
            "P2_254_wybrane_obiekty_zbioru_danych_EGiB_inne_obiekty_EGiB_Wojewodztwo_Powiat_Gmina_JR_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR,
            F.Dzialki);
        yield return Case(
            "P3",
            "GESUT - pełny zbiór danych",
            "D",
            "P3_001_GESUT_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P3",
            "GESUT - pełny zbiór danych",
            "E",
            "P3_002_GESUT_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P3",
            "GESUT - pełny zbiór danych",
            "F",
            "P3_003_GESUT_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_PlikWektorInny_PlikRastrowyInny",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P4",
            "BDOT500 - pełny zbiór danych",
            "D",
            "P4_001_BDOT500_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P4",
            "BDOT500 - pełny zbiór danych",
            "E",
            "P4_002_BDOT500_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Obreb_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P4",
            "BDOT500 - pełny zbiór danych",
            "F",
            "P4_003_BDOT500_pelny_zbior_danych_Wojewodztwo_Powiat_Gmina_Obreb_JR_Mapa2000_MapaWoj_MapaPow_MapaGm_PlikWektorInny_PlikRastrowyInny",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "D",
            "P5_001_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Wojewodztwo_Powiat_Gmina_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektor2000_PlikRastrowy2",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "E",
            "P5_002_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaDzialki_PlikWektor2000_PlikRastrowy2000",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "F",
            "P5_003_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Wojewodztwo_Powiat_Gmina_Obreb_PlikWektorInny_PlikRastrowyInny",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "G",
            "P5_004_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "H",
            "P5_005_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: bez danych ososbowych",
            "I",
            "P5_006_Raporty_EGIB_Kopia_rejestru_gruntow_bez_danych_ososbowych_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "K",
            "P5_007_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "L",
            "P5_008_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "M",
            "P5_009_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "N",
            "P5_010_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "O",
            "P5_011_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru gruntów: w pełnym zakresie",
            "P",
            "P5_012_Raporty_EGIB_Kopia_rejestru_gruntow_w_pelnym_zakresie_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "R",
            "P5_013_Raporty_EGIB_Kopia_rejestru_budynkow_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "S",
            "P5_014_Raporty_EGIB_Kopia_rejestru_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "T",
            "P5_015_Raporty_EGIB_Kopia_rejestru_budynkow_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "U",
            "P5_016_Raporty_EGIB_Kopia_rejestru_budynkow_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "V",
            "P5_017_Raporty_EGIB_Kopia_rejestru_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "W",
            "P5_018_Raporty_EGIB_Kopia_rejestru_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru budynków",
            "X",
            "P5_019_Raporty_EGIB_Kopia_rejestru_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Budynki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Budynki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "Z",
            "P5_020_Raporty_EGIB_Kopia_rejestru_lokali_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AA",
            "P5_021_Raporty_EGIB_Kopia_rejestru_lokali_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AB",
            "P5_022_Raporty_EGIB_Kopia_rejestru_lokali_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AC",
            "P5_023_Raporty_EGIB_Kopia_rejestru_lokali_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AD",
            "P5_024_Raporty_EGIB_Kopia_rejestru_lokali_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AE",
            "P5_025_Raporty_EGIB_Kopia_rejestru_lokali_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia rejestru lokali",
            "AF",
            "P5_026_Raporty_EGIB_Kopia_rejestru_lokali_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Budynki_Lokale",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Budynki,
            F.Lokale);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AH",
            "P5_027_Raporty_EGIB_Kopia_kartoteki_budynkow_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AI",
            "P5_028_Raporty_EGIB_Kopia_kartoteki_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AJ",
            "P5_029_Raporty_EGIB_Kopia_kartoteki_budynkow_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AK",
            "P5_030_Raporty_EGIB_Kopia_kartoteki_budynkow_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AL",
            "P5_031_Raporty_EGIB_Kopia_kartoteki_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AM",
            "P5_032_Raporty_EGIB_Kopia_kartoteki_budynkow_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki budynków",
            "AN",
            "P5_033_Raporty_EGIB_Kopia_kartoteki_budynkow_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Budynki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Budynki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AP",
            "P5_034_Raporty_EGIB_Kopia_kartoteki_lokali_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AQ",
            "P5_035_Raporty_EGIB_Kopia_kartoteki_lokali_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AR",
            "P5_036_Raporty_EGIB_Kopia_kartoteki_lokali_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AS",
            "P5_037_Raporty_EGIB_Kopia_kartoteki_lokali_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AT",
            "P5_038_Raporty_EGIB_Kopia_kartoteki_lokali_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AU",
            "P5_039_Raporty_EGIB_Kopia_kartoteki_lokali_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Kopia kartoteki lokali",
            "AV",
            "P5_040_Raporty_EGIB_Kopia_kartoteki_lokali_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Budynki_Lokale",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Budynki,
            F.Lokale);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "AX",
            "P5_041_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "AY",
            "P5_042_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "AZ",
            "P5_043_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "BA",
            "P5_044_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "BB",
            "P5_045_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "BC",
            "P5_046_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:wykaz działek ewidencyjnych",
            "BD",
            "P5_047_Raporty_EGIB_wykaz_dzialek_ewidencyjnych_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BF",
            "P5_048_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BG",
            "P5_049_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BH",
            "P5_050_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BI",
            "P5_051_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Wojewodztwo_Powiat_Gmina",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BJ",
            "P5_052_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Adres_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BK",
            "P5_053_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P5",
            "Raporty_EGIB:Wykaz podmiotów EGIB - *interes prawny",
            "BL",
            "P5_054_Raporty_EGIB_Wykaz_podmiot_w_EGIB_interes_prawny_Wojewodztwo_Powiat_Gmina_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.JR);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "D",
            "P6_001_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektor2000_PlikRastrow",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "E",
            "P6_002_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR_Mapa2000_MapaWoj_MapaPow_MapaGm_MapaObreb_PlikWektor2000_PlikRastrowy2000",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR,
            F.Mapa2000,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.PlikWektor2000,
            F.PlikRastrowy2000);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "F",
            "P6_003_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Adres_Wojewodztwo_Powiat_Gmina_Obreb_PlikWektor2000_PlikRastrowyInny",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.PlikWektor2000,
            F.PlikRastrowyInny);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "G",
            "P6_004_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki_MapaWoj_MapaPow_MapaGm_MapaObreb_MapaDzialki_PlikWektorInny_PlikRastrowyInny",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb,
            F.MapaDzialki,
            F.PlikWektorInny,
            F.PlikRastrowyInny);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "H",
            "P6_005_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Wojewodztwo_Powiat_Gmina_Obreb_JR_MapaWoj_MapaPow_MapaGm_MapaObreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm,
            F.MapaObreb);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "I",
            "P6_006_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Wojewodztwo_Powiat_Gmina_Obreb_MapaWoj_MapaPow_MapaGm",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.MapaWoj,
            F.MapaPow,
            F.MapaGm);
        yield return Case(
            "P6",
            "Dokument wchodzący w skład operatu technicznego",
            "J",
            "P6_007_Dokument_wchodz_cy_w_sk_ad_operatu_technicznego_Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "M",
            "P6_008_inne_niewymienione_materialy_Adres_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "N",
            "P6_009_inne_niewymienione_materialy_Adres_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "O",
            "P6_010_inne_niewymienione_materialy_Adres_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Adres,
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "P",
            "P6_011_inne_niewymienione_materialy_Wojewodztwo_Powiat_Gmina_Obreb_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.Dzialki);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "Q",
            "P6_012_inne_niewymienione_materialy_Wojewodztwo_Powiat_Gmina_Obreb_JR",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb,
            F.JR);
        yield return Case(
            "P6",
            "inne niewymienione materiały",
            "R",
            "P6_013_inne_niewymienione_materialy_Wojewodztwo_Powiat_Gmina_Obreb",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Obreb);
        yield return Case(
            "P6",
            "(brak przedmiotu)",
            "S",
            "P6_014__brak_przedmiotu__Wojewodztwo_Powiat_Gmina_Dzialki",
            F.Wojewodztwo,
            F.Powiat,
            F.Gmina,
            F.Dzialki);
    }

    private static TestCaseData Case(
        string form,
        string przedmiot,
        string column,
        string name,
        params F[] fields)
    {
        var selected = fields.ToHashSet();

        return new TestCaseData(new PLayoutCase(
            form,
            przedmiot,
            column,
            Has(selected, F.Adres),
            Has(selected, F.Wojewodztwo),
            Has(selected, F.Powiat),
            Has(selected, F.Gmina),
            Has(selected, F.Obreb),
            Has(selected, F.JR),
            Has(selected, F.Dzialki),
            Has(selected, F.Budynki),
            Has(selected, F.Lokale),
            Has(selected, F.Kw),
            Has(selected, F.Godlo),
            Has(selected, F.Mapa2000),
            Has(selected, F.MapaInny),
            Has(selected, F.MapaWoj),
            Has(selected, F.MapaPow),
            Has(selected, F.MapaGm),
            Has(selected, F.MapaObreb),
            Has(selected, F.MapaJR),
            Has(selected, F.MapaDzialki),
            Has(selected, F.MapaGodlo),
            Has(selected, F.PlikWektor2000),
            Has(selected, F.PlikWektorInny),
            Has(selected, F.PlikRastrowy2000),
            Has(selected, F.PlikRastrowyInny)))
            .SetName(name);
    }

    private static bool Has(
        HashSet<F> fields,
        F field)
    {
        return fields.Contains(field);
    }

    private static void ApplyLayout(object model, PLayoutCase testCase)
    {
        var dane = GetPropertyValue(model, "DaneIdentyfikujaceObszar");

        if (dane is null)
        {
            return;
        }
        SetPropertyIfExists(dane, "Adres", testCase.Adres ? CreateValidAdres() : null);
        SetPropertyIfExists(dane, "Wojewodztwo", testCase.Wojewodztwo ? "14" : null);
        SetPropertyIfExists(dane, "Powiat", testCase.Powiat ? "1412" : null);
        SetPropertyIfExists(dane, "Gmina", testCase.Gmina ? "141201_1" : null);
        SetPropertyIfExists(dane, "Obreb", testCase.Obreb ? "0001" : null);
        SetPropertyIfExists(dane, "NrJednostkiRejestrowej", testCase.JR ? "G1" : null);
        SetPropertyIfExists(dane, "NumeryDzialekEwidencyjnych", testCase.Dzialki ? new List<string> { "100" } : new List<string>());
        SetPropertyIfExists(dane, "NumeryBudynkow", testCase.Budynki ? new List<string> { "1" } : new List<string>());
        SetPropertyIfExists(dane, "NumeryLokali", testCase.Lokale ? new List<string> { "1" } : new List<string>());
        SetPropertyIfExists(dane, "NumeryKw", testCase.Kw ? new List<string> { "KR1P/00012345/6" } : new List<string>());
        SetPropertyIfExists(dane, "GodloMapy", testCase.Godlo || testCase.MapaGodlo ? "M-34-1-A-a-1" : null);
        SetPropertyIfExists(dane, "ObszarOkreslonyWZalacznikuWektorowymWUkl2000", testCase.Mapa2000 || testCase.PlikWektor2000 ? "POLYGON((0 0,1 0,1 1,0 1,0 0))" : null);
        SetPropertyIfExists(dane, "ObszarOkreslonyWZalacznikuWektorowymWInnymUkladzie", testCase.MapaInny || testCase.PlikWektorInny ? "POLYGON((0 0,1 0,1 1,0 1,0 0))" : null);
        SetPropertyIfExists(dane, "ObszarOkreslonyWZalacznikuGraficznym", testCase.PlikRastrowy2000 || testCase.PlikRastrowyInny ? "zalacznik.png" : null);
    }

    private static object? GetPropertyValue(object source, string propertyName)
    {
        return source.GetType().GetProperty(propertyName)?.GetValue(source);
    }

    private static void SetPropertyIfExists(object source, string propertyName, object? value)
    {
        var property = source.GetType().GetProperty(propertyName);

        if (property is null || !property.CanWrite)
        {
            return;
        }

        property.SetValue(source, value);
    }

    private static object GetFirstModelItem(WniosekP p, string form)
    {
        var list = GetPropertyValue(p, "Wnioski" + form) as System.Collections.IEnumerable;
        return list!.Cast<object>().First();
    }

    private static object GetFirstValidItem(WniosekPValid p, string form)
    {
        var listValid = GetPropertyValue(p, "Wnioski" + form)!;
        var value = GetPropertyValue(listValid, "Value") as System.Collections.IEnumerable;
        var itemValid = value!.Cast<object>().First();
        return GetPropertyValue(itemValid, "Value")!;
    }

    private static StatusValidation GetValidation(object valid)
    {
        return (StatusValidation)GetPropertyValue(valid, "Validation")!;
    }

    private static Adres CreateValidAdres()
    {
        return new Adres
        {
            Miejscowosc = "Warszawa",
            Ulica = "Testowa",
            NumerBudynku = "1",
            KodPocztowy = "00-001"
        };
    }

    private static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();
        return await validator.ValidateAsync(wniosek).ConfigureAwait(false);
    }

    private enum F
    {
        Adres,
        Wojewodztwo,
        Powiat,
        Gmina,
        Obreb,
        JR,
        Dzialki,
        Budynki,
        Lokale,
        Kw,
        Godlo,
        Mapa2000,
        MapaInny,
        MapaWoj,
        MapaPow,
        MapaGm,
        MapaObreb,
        MapaJR,
        MapaDzialki,
        MapaGodlo,
        PlikWektor2000,
        PlikWektorInny,
        PlikRastrowy2000,
        PlikRastrowyInny
    }

    public sealed record PLayoutCase(
        string Form,
        string Przedmiot,
        string Column,
        bool Adres,
        bool Wojewodztwo,
        bool Powiat,
        bool Gmina,
        bool Obreb,
        bool JR,
        bool Dzialki,
        bool Budynki,
        bool Lokale,
        bool Kw,
        bool Godlo,
        bool Mapa2000,
        bool MapaInny,
        bool MapaWoj,
        bool MapaPow,
        bool MapaGm,
        bool MapaObreb,
        bool MapaJR,
        bool MapaDzialki,
        bool MapaGodlo,
        bool PlikWektor2000,
        bool PlikWektorInny,
        bool PlikRastrowy2000,
        bool PlikRastrowyInny
    )
    {
        public string Name => $"{Form} {Column} - {Przedmiot}";
        public override string ToString() => Name;
    }
}

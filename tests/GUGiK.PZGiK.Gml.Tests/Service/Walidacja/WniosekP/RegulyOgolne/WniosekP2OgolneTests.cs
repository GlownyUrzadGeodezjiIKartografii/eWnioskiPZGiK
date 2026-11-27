using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekP2OgolneTests
{
    private static Wniosek UtworzPoprawnyWniosek()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();
        wniosek.WniosekP!.WnioskiP2 = [TestWniosekFactory.CreateValidP2()];
        return wniosek;
    }

    private static Wniosek UtworzWniosekZDanymiGeometrycznymi()
    {
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne;
        p2.WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne];
        p2.ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.TylkoDaneGeometryczne;
        return wniosek;
    }

    private static async Task<WniosekP2Valid> WalidujP2(Wniosek wniosek)
    {
        var wynik = await new WniosekValidator().ValidateAsync(wniosek).ConfigureAwait(false);
        return wynik.WniosekP.Value!.WnioskiP2.Value[0].Value!;
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPodanoPoprawneDaneP2()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDaneGeometryczneNieMajaInteresuAniUzasadnienia()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeFalse();
        wynik.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDaneGeometryczneMajaInteresIUzasadnienie()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDaneGeometryczneIOpisoweNieMajaInteresu()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDzialkiNieMajaOkreslonegoZakresu()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        wniosek.WniosekP!.WnioskiP2![0].ZakresDzialkiEwidencyjne = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();
        wynik.ZakresDzialkiEwidencyjne.Validation.Code.Should().Be(CodeValidation.MissingData);
        wynik.WybraneObiekty.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDzialkiGeometryczneNieMajaOkreslonegoZakresu()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        wniosek.WniosekP!.WnioskiP2![0].ZakresDzialkiEwidencyjne = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNieWybranoObiektowEGiB()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        wniosek.WniosekP!.WnioskiP2![0].WybraneObiekty = [];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WybraneObiekty.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNieWybranoZbioruDanych()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        wniosek.WniosekP!.WnioskiP2![0].ZbiorDanych = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZbiorDanych.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNiePodanoDanychIdentyfikujacychObszar()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        wniosek.WniosekP!.WnioskiP2![0].DaneIdentyfikujaceObszar = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.DaneIdentyfikujaceObszar.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWybranoJednostkiEGiBBezWskazaniaJednostek()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var dane = wniosek.WniosekP!.WnioskiP2![0].DaneIdentyfikujaceObszar!;
        dane.RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        dane.JednostkiPodzialuDlaCelowEGiB = [];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        var walidacja = wynik.DaneIdentyfikujaceObszar.Value!;
        walidacja.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
        walidacja.JednostkiPodzialuDlaCelowEGiB.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDaneGeometryczneMajaPoprawnyZakresDzialek()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZbiorDanych.Validation.IsFail().Should().BeFalse();
        wynik.WybraneObiekty.Validation.IsFail().Should().BeFalse();
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWybranoPelneDaneDzialekIZlozonoUzasadnienie()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZbiorDanych.Validation.IsFail().Should().BeFalse();
        wynik.WybraneObiekty.Validation.IsFail().Should().BeFalse();
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeFalse();
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWybranoInteresPrawnyIBrakujePodstawyPrawnej()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWynikajacyZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWybranoInteresPrawnyIBrakujeOkolicznosciFaktycznych()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInteresPrawnyWynikajacyZJestPuste()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWynikajacyZ = "";

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInteresPrawnyWynikajacyZZawieraTylkoSpacje()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWynikajacyZ = "   ";

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInteresPrawnyWZwiazkuZJestPuste()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWZwiazkuZ = "";

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInteresPrawnyWZwiazkuZZawieraTylkoSpacje()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWZwiazkuZ = "   ";

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneINieOkreslonoZbiorDanych()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZbiorDanych.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneINieOkreslonoWybraneObiekty()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne;
        p2.WybraneObiekty = [];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WybraneObiekty.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneIOpisoweINieOkreslonoZbiorDanych()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZbiorDanych.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneIOpisoweINieOkreslonoWybraneObiekty()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;
        p2.WybraneObiekty = [];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WybraneObiekty.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneIDzialkiNieMajaZakresu()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne;
        p2.ZakresDzialkiEwidencyjne = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDanePrzedmiotoweGeometryczneIOpisoweIDzialkiNieMajaZakresu()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;
        p2.ZakresDzialkiEwidencyjne = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyTylkoDaneGeometryczneIBrakWnioskodawcaInteres()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyTylkoGeometriaNieWymagaUzasadnienia()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne;
        p2.ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.TylkoDaneGeometryczne;
        p2.InteresPrawnyWynikajacyZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDaneOpisoweIBrakWnioskodawcaInteres()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDaneOpisoweIBrakInteresPrawnyWynikajacyZ()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWynikajacyZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDaneOpisoweIBrakInteresPrawnyWZwiazkuZ()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyTylkoDaneGeometryczneINiePodanoZadnegoUzasadnienia()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeFalse();
        wynik.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNieWybranoRodzajuDanychIdentyfikujacychObszar()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.DaneIdentyfikujaceObszar!.RodzajDanychIdentyfikujacychObszar = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.DaneIdentyfikujaceObszar.Value!.RodzajDanychIdentyfikujacychObszar.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDaneIdentyfikujaceObszarNieZawierajaJednostekEGiB()
    {
        // Arrange
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.DaneIdentyfikujaceObszar!.RodzajDanychIdentyfikujacychObszar = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        p2.DaneIdentyfikujaceObszar.JednostkiPodzialuDlaCelowEGiB = [];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.DaneIdentyfikujaceObszar.Value!.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDzialkiGeometryczneNieMajaUzasadnienia()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyZbiorGeometrycznyIOpisowyNieMaUzasadnienia()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyZbiorGeometrycznyIOpisowyNieMaPodstawyPrawnej()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;
        p2.InteresPrawnyWynikajacyZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyZbiorGeometrycznyIOpisowyNieMaOkolicznosciFaktycznych()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDaneGeometryczneMajaPodaneUzasadnienie()
    {
        // Arrange
        var wniosek = UtworzWniosekZDanymiGeometrycznymi();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().BeFalse();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().BeFalse();
    }

    private static Wniosek PrzygotujPrzypadek(
        WniosekP2ZbiorDanychEGiB zbior,
        WniosekP2WybranyObiektEGiB obiekt,
        WniosekP2ZakresEGiB? zakres = null)
    {
        var wniosek = UtworzPoprawnyWniosek();
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.ZbiorDanych = zbior;
        p2.WybraneObiekty = [obiekt];
        p2.ZakresDzialkiEwidencyjne = null;
        p2.ZakresBudynki = null;

        if (obiekt == WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne)
            p2.ZakresDzialkiEwidencyjne = zakres;

        if (obiekt == WniosekP2WybranyObiektEGiB.Budynki)
            p2.ZakresBudynki = zakres;
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;
        return wniosek;
    }

    [TestCase(WniosekP2ZbiorDanychEGiB.PelnyZbiorDanychPrzedmiotoweIPodmiotowe, true)]
    [TestCase(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe, true)]
    [TestCase(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe, true)]
    [TestCase(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne, false)]
    public async Task PowinienWymagacInteresu_GdyWybranyZbiorZawieraLubMozeZawieracDaneOsobowe(
        WniosekP2ZbiorDanychEGiB zbior, bool wymagany)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(zbior, WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne,
            WniosekP2ZakresEGiB.TylkoDaneGeometryczne);

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        if (wymagany)
        {
            wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
            wynik.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
        }
        else
        {
            wynik.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
            wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
            wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
        }
    }

    [TestCase(WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.PelnaInformacja, true)]
    [TestCase(WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneOpisowe, true)]
    [TestCase(WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne, false)]
    [TestCase(WniosekP2WybranyObiektEGiB.Budynki, WniosekP2ZakresEGiB.PelnaInformacja, true)]
    [TestCase(WniosekP2WybranyObiektEGiB.Budynki, WniosekP2ZakresEGiB.TylkoDaneOpisowe, true)]
    [TestCase(WniosekP2WybranyObiektEGiB.Budynki, WniosekP2ZakresEGiB.TylkoDaneGeometryczne, false)]
    public async Task PowinienWymagacInteresu_GdyZakresDzialekLubBudynkowMaPrzypisPierwszy(
        WniosekP2WybranyObiektEGiB obiekt, WniosekP2ZakresEGiB zakres, bool wymagany)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne, obiekt, zakres);

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        if (wymagany)
        {
            wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
            wynik.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
        }
        else
        {
            wynik.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
            wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
            wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
        }
    }

    [TestCase(WniosekP2WybranyObiektEGiB.Lokale)]
    [TestCase(WniosekP2WybranyObiektEGiB.PodmiotyWykazaneWEGiB)]
    public async Task PowinienOdrzucic_GdyWybranoObiektZPrzypisemPierwszymBezInteresu(
        WniosekP2WybranyObiektEGiB obiekt)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne, obiekt);

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        wynik.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [TestCase(WniosekP2ZakresEGiB.PelnaInformacja)]
    [TestCase(WniosekP2ZakresEGiB.TylkoDaneOpisowe)]
    public async Task PowinienOdrzucic_GdyWsrodDzialekIBudynkowJedenZakresWymagaInteresu(
        WniosekP2ZakresEGiB zakresBudynkow)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne);
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2WybranyObiektEGiB.Budynki];
        p2.ZakresBudynki = zakresBudynkow;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        wynik.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDzialkiIBudynkiZawierajaTylkoGeometrieBezInteresu()
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne);
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2WybranyObiektEGiB.Budynki];
        p2.ZakresBudynki = WniosekP2ZakresEGiB.TylkoDaneGeometryczne;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
    }

    [TestCase(WniosekP2WybranyObiektEGiB.Lokale)]
    [TestCase(WniosekP2WybranyObiektEGiB.PodmiotyWykazaneWEGiB)]
    public async Task PowinienOdrzucic_GdyDoGeometrycznychDzialekDodanoObiektWymagajacyInteresu(
        WniosekP2WybranyObiektEGiB dodatkowyObiekt)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne);
        wniosek.WniosekP!.WnioskiP2![0].WybraneObiekty =
            [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, dodatkowyObiekt];

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        wynik.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWybranoBudynkiBezZakresu()
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.Budynki);

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.ZakresBudynki.Validation.IsFail().Should().BeTrue();
        wynik.ZakresBudynki.Validation.Code.Should().Be(CodeValidation.MissingData);
        wynik.WybraneObiekty.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWybranoWiecejNizOsiemObiektow()
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne);
        wniosek.WniosekP!.WnioskiP2![0].WybraneObiekty =
            Enumerable.Repeat(WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, 9).ToList();

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WybraneObiekty.Validation.IsFail().Should().BeTrue();
        wynik.WybraneObiekty.Validation.Code.Should().Be(CodeValidation.ExceededCardinality);
    }

    [TestCase(null, null)]
    [TestCase("", "")]
    [TestCase("   ", "   ")]
    [TestCase("Podstawa prawna", null)]
    [TestCase(null, "Okoliczności")]
    public async Task PowinienPrzejsc_GdyDaneGeometryczneMajaNiekompletnyInteresPrawny(
        string? podstawa, string? okolicznosci)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneGeometryczne);
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        p2.InteresPrawnyWynikajacyZ = podstawa;
        p2.InteresPrawnyWZwiazkuZ = okolicznosci;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
    }

    [TestCase(null, "Okolicznosci", true, false)]
    [TestCase("Podstawa prawna", null, false, true)]
    [TestCase("", "Okolicznosci", true, false)]
    [TestCase("Podstawa prawna", "   ", false, true)]
    [TestCase("Podstawa prawna", "Okolicznosci", false, false)]
    public async Task PowinienSprawdzicObaPolaInteresuPrawnego_GdyDaneWymagajaUzasadnienia(
        string? podstawa, string? okolicznosci, bool bladPodstawy, bool bladOkolicznosci)
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneOpisowe);
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        p2.InteresPrawnyWynikajacyZ = podstawa;
        p2.InteresPrawnyWZwiazkuZ = okolicznosci;

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.InteresPrawnyWynikajacyZ.Validation.IsFail().Should().Be(bladPodstawy);
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsFail().Should().Be(bladOkolicznosci);
        wynik.WnioskodawcaInteres.Validation.IsFail().Should().Be(bladPodstawy || bladOkolicznosci);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDaneWymagajaInteresuIPodanoPoprawneUzasadnienie()
    {
        // Arrange
        var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe,
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneOpisowe);
        var p2 = wniosek.WniosekP!.WnioskiP2![0];
        p2.WnioskodawcaInteres = WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        p2.InteresPrawnyWynikajacyZ = "Ustawa i przepis";
        p2.InteresPrawnyWZwiazkuZ = "Okolicznosci faktyczne";

        // Act
        var wynik = await WalidujP2(wniosek);

        // Assert
        wynik.WnioskodawcaInteres.Validation.IsPass().Should().BeTrue();
        wynik.InteresPrawnyWynikajacyZ.Validation.IsPass().Should().BeTrue();
        wynik.InteresPrawnyWZwiazkuZ.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWymaganyInteresWskazanoWInnejDopuszczalnejPostaci()
    {
        // Arrange
        var inneInteresy = Enum.GetValues<WniosekP2WnioskodawcaInteres>()
            .Where(x => x != WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
            .ToArray();

        // Assert
        inneInteresy.Should().NotBeEmpty();

        // Arrange
        foreach (var interes in inneInteresy)
        {
            var wniosek = PrzygotujPrzypadek(WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe,
                WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne, WniosekP2ZakresEGiB.TylkoDaneOpisowe);
            var p2 = wniosek.WniosekP!.WnioskiP2![0];
            p2.WnioskodawcaInteres = interes;

            // Act
            var wynik = await WalidujP2(wniosek);

            // Assert
            wynik.WnioskodawcaInteres.Validation.IsPass().Should().BeTrue();
            wynik.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
            wynik.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
        }
    }
}

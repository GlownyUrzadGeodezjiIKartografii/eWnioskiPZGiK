using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscPelneIdentyfikatoryDzialekIObrebyTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [Test]
    public async Task PowinienPrzejsc_GdyPelneIdentyfikatoryDzialekIObrebySaWInnejKolejnosci()
    {
        var result = await Validate(" 241005_5 , 241005_4 ", $" {B} , {A} ", DzialkaA, DzialkaB);
        result.Gmina.Validation.IsFail().Should().BeFalse();
        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [TestCase("141201_9.0001")]
    public async Task PowinienPrzejsc_GdyIdentyfikatorMaDozwolonyRodzajJednostki(string obreb)
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.Obreb = obreb;
        dane.NumeryDzialekEwidencyjnych = ["100"];

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWielePelnychIdentyfikatorowNieMaObrebu()
    {
        var wniosek = Create();

        wniosek.WniosekEGiB!
            .DaneIdentyfikujaceNieruchomosc!
            .NumeryDzialekEwidencyjnych =
            [
                IdDzialkiA,
            IdDzialkiB
            ];

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.IsFail().Should().BeFalse();
        result.NumeryDzialekEwidencyjnych.Validation.IsFail()
            .Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyIdentyfikatorySaZgodneZObrebamiNiezaleznieOdKolejnosciISpacji()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryDzialekEwidencyjnych = [IdDzialkiA, IdDzialkiB];
        dane.Obreb = $" {ObrebB} , , {ObrebA} , ";

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [TestCase("2410054", A, DzialkaB)]
    [TestCase("241005_4", B, DzialkaA)]
    [TestCase("241005_4", C, DzialkaA)]
    public async Task PowinnaNiePrzejscWalidacjaObrebu_GdyObrebJestNiezgodnyZIdentyfikatoremDzialki(
        string gmina, string obreb, string dzialka)
    {
        var result = await Validate(gmina, obreb, dzialka);
        result.Obreb.Validation.IsFail().Should().BeTrue();
        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [TestCase("141201_1.10000")]
    public async Task PowinienOdrzucic_GdyObrebNieJestPoprawnymPelnymIdentyfikatorem(string obreb)
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.Obreb = obreb;
        dane.NumeryDzialekEwidencyjnych = ["100"];

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.IsFail().Should().BeTrue();
        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
        result.Obreb.Validation.Message.Should().Be(
            "Każdy obręb musi być podany jako pełny identyfikator EGiB, np. 141201_1.0001.");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyIdentyfikatorySaNiezgodneZObrebami()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryDzialekEwidencyjnych = [IdDzialkiA, IdDzialkiB];
        dane.Obreb = ObrebA;

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
        result.Obreb.Validation.Message.Should().Be(
            "Podane obręby są niezgodne z obrębami wynikającymi z identyfikatorów EGiB.");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWymieszanoZwykleNumeryIPelneIdentyfikatory()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.Obreb = ObrebA;
        dane.NumeryDzialekEwidencyjnych = ["100", IdDzialkiA];

        var result = await ValidateDane(wniosek);

        result.NumeryDzialekEwidencyjnych.Validation.IsFail().Should().BeTrue();
    }
}

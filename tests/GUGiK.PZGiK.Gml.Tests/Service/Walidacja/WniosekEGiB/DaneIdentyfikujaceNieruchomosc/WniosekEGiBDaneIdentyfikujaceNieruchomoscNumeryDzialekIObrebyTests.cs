using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscNumeryDzialekIObrebyTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [TestCase("2410054", A, "1670/23")]
    [TestCase("241005_4", A, "1670/23")]
    [TestCase("2410055", B, "591/65")]
    [TestCase("241005_5", B, "591/65")]
    public async Task PowinienPrzejsc_GdyJedenNumerDzialkiMaZgodnaGmineIObreb(
        string gmina, string obreb, string numer)
    {
        var result = await Validate(gmina, obreb, numer);
        result.Gmina.Validation.IsFail().Should().BeFalse();
        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWieleNumerowDzialekMaJedenObreb()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryDzialekEwidencyjnych = ["100", "101"];
        dane.Obreb = ObrebA;

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinnaNiePrzejscWalidacjaObrebu_GdyDzialkiWymagajaDwochObrebowPodanoJeden()
    {
        var result = await Validate("2410054", A, DzialkaA, DzialkaB);
        result.Obreb.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinnaNiePrzejscWalidacjaObrebu_GdyDodatkowyObrebNieMaOdpowiadajacejDzialki()
    {
        var result = await Validate("2410054", $"{A}, {C}", DzialkaA);
        result.Obreb.Validation.IsFail().Should().BeTrue();
    }

    [TestCase("2410054")]
    [TestCase("241005_4")]
    public async Task PowinnaNiePrzejscWalidacjaObrebu_GdyNumeryDzialekMajaWieleObrebow(string gmina)
    {
        var result = await Validate(gmina, $"{A}, {B}", "1670/23", "591/65");
        result.Obreb.Validation.IsFail().Should().BeTrue();
        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [TestCase("2410054")]
    [TestCase("241005_4")]
    public async Task PowinnaNiePrzejscWalidacjaObrebu_GdyWieleNumerowDzialekNieMaObrebu(string gmina)
    {
        var result = await Validate(gmina, null, "1670/23", "591/65");
        result.Obreb.Validation.IsFail().Should().BeTrue();
    }

    [TestCase("2410054")]
    [TestCase("241005_4")]
    public async Task PowinnaNiePrzejscWalidacjaDzialek_GdyWymieszanoNumeryDzialekIPelneIdentyfikatory(string gmina)
    {
        var result = await Validate(gmina, A, "1670/23", DzialkaA);
        result.NumeryDzialekEwidencyjnych.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyJedenNumerDzialkiNieMaObrebuAniAdresu()
    {
        var wniosek = Create();
        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.NumeryDzialekEwidencyjnych = ["100"];

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.Code.Should().Be(CodeValidation.MissingData);
        result.Obreb.Validation.Message.Should().Be(
            "Wymagane jest podanie obrębu lub adresu nieruchomości.");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyJedenNumerDzialkiMaWieleObrebow()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryDzialekEwidencyjnych = ["100"];
        dane.Obreb = $"{ObrebA},{ObrebB}";

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
        result.Obreb.Validation.Message.Should().Be(
            "Dla jednego numeru lub identyfikatora można podać maksymalnie jeden obręb.");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleNumerowDzialekNieMaObrebu()
    {
        var wniosek = Create();
        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.NumeryDzialekEwidencyjnych = ["100", "101"];

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.Code.Should().Be(CodeValidation.MissingData);
        result.Obreb.Validation.Message.Should().Be(
            "Dla wielu numerów wymagane jest podanie dokładnie jednego obrębu.");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleNumerowDzialekMaWieleObrebow()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryDzialekEwidencyjnych = ["100", "101"];
        dane.Obreb = $"{ObrebA},{ObrebB}";

        var result = await ValidateDane(wniosek);

        result.Obreb.Validation.Code.Should().Be(CodeValidation.InvalidData);
        result.Obreb.Validation.Message.Should().Be(
            "Dla wielu numerów wymagane jest podanie dokładnie jednego obrębu.");
    }
}

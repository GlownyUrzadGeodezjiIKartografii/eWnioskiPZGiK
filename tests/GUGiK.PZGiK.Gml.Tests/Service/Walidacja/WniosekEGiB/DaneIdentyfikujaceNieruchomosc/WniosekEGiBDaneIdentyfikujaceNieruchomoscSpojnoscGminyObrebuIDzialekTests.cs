using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscSpojnoscGminyObrebuIDzialekTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [TestCase("2410054", A, DzialkaA)]
    [TestCase("2410053", A, DzialkaA)]
    [TestCase("2410055", A, DzialkaA)]
    [TestCase("241005_4", A, DzialkaA)]
    [TestCase("241005_5", B, DzialkaB)]
    [TestCase("2410054", B, DzialkaB)]
    [TestCase("241005_4", C, DzialkaC)]
    public async Task PowinienPrzejsc_GdyGminaJestZgodnaZPelnymIdentyfikatoremDzialki(
        string gmina, string obreb, string dzialka)
    {
        var result = await Validate(gmina, obreb, dzialka);
        result.Gmina.Validation.IsFail().Should().BeFalse();
        result.Obreb.Validation.IsFail().Should().BeFalse();
        result.NumeryDzialekEwidencyjnych.Validation.IsFail().Should().BeFalse();
    }

    [TestCase("2410054", A)]
    [TestCase("241005_4", A)]
    [TestCase("2410055", B)]
    [TestCase("241005_5", B)]
    public async Task PowinienPrzejsc_GdyWieleNumerowDzialekMaJednaGmineIJedenObreb(
        string gmina, string obreb)
    {
        var result = await Validate(gmina, obreb, "1670/23", "591/65");
        result.Gmina.Validation.IsFail().Should().BeFalse();
        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [TestCase("2410054", A, B)]
    [TestCase("2410053", A, B)]
    [TestCase("2410055", A, B)]
    [TestCase("241005_4, 241005_5", A, B)]
    [TestCase("241005_5, 241005_4", B, A)]
    public async Task PowinienPrzejsc_GdyPelneIdentyfikatoryObejmujaObieJednostki(
        string gmina, string obreb1, string obreb2)
    {
        var result = await Validate(gmina, $"{obreb1}, {obreb2}", DzialkaA, DzialkaB);
        result.Gmina.Validation.IsFail().Should().BeFalse();
        result.Obreb.Validation.IsFail().Should().BeFalse();
    }

    [TestCase("241005_4", A, DzialkaB)]
    [TestCase("241005_5", A, DzialkaA)]
    [TestCase("2410064", A, DzialkaA)]
    [TestCase("241006_4", A, DzialkaA)]
    [TestCase("241005_4, 241005_5", A, DzialkaA)]
    [TestCase("241005_4, 241005_5", B, DzialkaB)]
    public async Task PowinnaNiePrzejscWalidacjaGminy_GdyGminaJestNiezgodnaZObrebemLubDzialka(
        string gmina, string obreb, string dzialka)
    {
        var result = await Validate(gmina, obreb, dzialka);
        result.Gmina.Validation.IsFail().Should().BeTrue();
        result.Gmina.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [TestCase("241005_4", A, B)]
    [TestCase("241005_5", A, B)]
    [TestCase("241005_4, 241005_6", A, B)]
    public async Task PowinnaNiePrzejscWalidacjaGminy_GdyGminyNieObejmujaWszystkichObrebow(
        string gmina, string obreb1, string obreb2)
    {
        var result = await Validate(gmina, $"{obreb1}, {obreb2}", DzialkaA, DzialkaB);
        result.Gmina.Validation.IsFail().Should().BeTrue();
    }

    [TestCase("2410054, 2410055", A)]
    [TestCase("241005_4, 241005_5", A)]
    public async Task PowinnaNiePrzejscWalidacjaGminy_GdyNumeryDzialekMajaWieleGmin(
        string gmina, string obreb)
    {
        var result = await Validate(gmina, obreb, "1670/23", "591/65");
        result.Gmina.Validation.IsFail().Should().BeTrue();
        result.Gmina.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [TestCase("241005")]
    [TestCase("241005_7")]
    [TestCase("2410057")]
    [TestCase("241005_4.0001")]
    [TestCase("241005_4.0001.100")]
    public async Task PowinnaNiePrzejscWalidacjaGminy_GdyIdentyfikatorGminyMaNiepoprawnyFormat(string gmina)
    {
        var result = await Validate(gmina, A, DzialkaA);
        result.Gmina.Validation.IsFail().Should().BeTrue();
        result.Gmina.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [Test]
    public async Task PowinnaNiePrzejscWalidacjaGminy_GdyGminaNieNalezyDoPowiatu()
    {
        var result = await Validate("1412011", A, DzialkaA);
        result.Gmina.Validation.IsFail().Should().BeTrue();
    }

    [TestCase(false, true)]
    public async Task PowinienOdrzucic_GdyDlaSamejKWBrakujePowiatuLubGminy(bool missingPowiat, bool missingGmina)
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.NumeryKw = ["KR1P/00012345/6"];
        if (missingPowiat) dane.Powiat = null;
        if (missingGmina) dane.Gmina = null;

        var result = await ValidateDane(wniosek);

        var field = missingPowiat ? result.Powiat : result.Gmina;
        field.Validation.IsFail().Should().BeTrue();
        field.Validation.Code.Should().Be(CodeValidation.MissingData);
    }
}

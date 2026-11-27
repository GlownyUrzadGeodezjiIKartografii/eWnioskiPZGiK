using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscNumeryKsiagWieczystychTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [Test]
    public async Task PowinienPrzejsc_GdyNumerKWNieJestTraktowanyJakNumerDzialkiAniIdentyfikatorEGiB()
    {
        var wniosek = Create();
        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;
        dane.Obreb = ObrebA;
        dane.NumeryDzialekEwidencyjnych = [IdDzialkiA];
        dane.NumeryKw = ["KR1P/00012345/6"];

        var result = await ValidateDane(wniosek);

        result.NumeryDzialekEwidencyjnych.Validation.IsFail().Should().BeFalse();
        result.NumeryKw.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPodanoTylkoKWIDaneTerytorialne()
    {
        var wniosek = Create();
        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.NumeryKw = ["KR1P/00012345/6"];

        var result = await ValidateDane(wniosek);

        result.Validation.IsFail().Should().BeFalse();
        result.NumeryKw.Value[0].Validation.IsPass().Should().BeTrue();
    }
}

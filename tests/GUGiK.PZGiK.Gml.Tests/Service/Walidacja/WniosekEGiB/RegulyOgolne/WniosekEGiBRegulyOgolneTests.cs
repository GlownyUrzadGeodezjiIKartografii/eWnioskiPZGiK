using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBRegulyOgolneTests
{
    [Test]
    public async Task PowinienPrzejsc_GdyEGiBJestPoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        valid.WniosekEGiB.Validation.IsPass().Should().BeTrue();
        valid.WniosekP.Validation.IsNone().Should().BeTrue();

        egib.Wnioskodawca.Value!.Validation.IsPass().Should().BeTrue();
        egib.AdresatWniosku.Value!.Validation.IsPass().Should().BeTrue();

        egib.PrzedmiotyWniosku.Validation.IsPass().Should().BeTrue();
        egib.DaneIdentyfikujaceNieruchomosc.Validation.IsPass().Should().BeTrue();

        egib.WnioskodawcaInteres.Validation.IsPass().Should().BeTrue();
        egib.PostacDokumentow.Validation.IsPass().Should().BeTrue();
        egib.SposobyOdbioru.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyEGiBJestPusty()
    {

        var wniosek = new Wniosek
        {
            WewnetrznyId = "7ce648d3-e806-4889-92d5-191ec871716d",
            WniosekP = null,
            WniosekEGiB = new WniosekEGiB()
        };

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        valid.WniosekP.Validation.IsNone().Should().BeTrue();
        valid.WniosekEGiB.Validation.IsFail().Should().BeTrue();

        egib.Wnioskodawca.Validation.IsFail().Should().BeTrue();
        egib.Data.Validation.IsFail().Should().BeTrue();
        egib.AdresatWniosku.Validation.IsFail().Should().BeTrue();
        egib.PrzedmiotyWniosku.Validation.IsFail().Should().BeTrue();
        egib.DaneIdentyfikujaceNieruchomosc.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPrzedmiotyWnioskuSaPuste()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [];

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.PrzedmiotyWniosku.Validation.IsFail().Should().BeTrue();

        egib.PrzedmiotyWniosku.Validation.Code
            .Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWymaganyIdentyfikacjaDaneNiePodano()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.PrzedmiotyWniosku =
        [
            WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow
        ];

        var dane = wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc!;

        dane.Obreb = "0001";
        dane.Adres = null;
        dane.NrJednostkiRejestrowej = null;
        dane.NumeryDzialekEwidencyjnych = [];
        dane.NumeryBudynkow = [];
        dane.NumeryLokali = [];
        dane.NumeryKw = [];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task NiePowinienOdrzucic_GdyWnioskodawcaPeselNiePodano_BecauseAktualnyValidatorDoesNieWymagaTo()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.Wnioskodawca!.Pesel = null;

        var valid = await Validate(wniosek);

        var wnioskodawca = valid.WniosekEGiB.Value!
            .Wnioskodawca.Value!;

        wnioskodawca.Pesel.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWnioskodawcaPeselJestNiepoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.Wnioskodawca!.Pesel = "123";

        var valid = await Validate(wniosek);

        var wnioskodawca = valid.WniosekEGiB.Value!
            .Wnioskodawca.Value!;

        wnioskodawca.Pesel.Validation.IsFail().Should().BeTrue();

        wnioskodawca.Pesel.Validation.Code
            .Should().Be(CodeValidation.InvalidFormat);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInnySposobOdbioruJestWybrany_IOpisNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.SposobyOdbioru = [WniosekEGiBSposobOdbioru.InnySposobOdbioru];

        wniosek.WniosekEGiB.InnySposobOdbioru = null;

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.InnySposobOdbioru.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyInnySposobOdbioruOpisJestPodany()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.SposobyOdbioru = [WniosekEGiBSposobOdbioru.InnySposobOdbioru];

        wniosek.WniosekEGiB!.InnySposobOdbioru =
            "Przyjdę sobie po to osobiście. Pieszo!";

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.InnySposobOdbioru.Validation.IsFail().Should().BeFalse();
    }

    [Test]
    public async Task PowinienPozostawicPolaOpcjonalneJakoNone_GdyBrakWartosci()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.DodatkoweWyjasnienia = null;

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.DodatkoweWyjasnienia.Validation
            .IsNone().Should().BeTrue();
    }

    private static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();

        return await validator.ValidateAsync(wniosek)
            .ConfigureAwait(false);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDzialkaNumerJestSimpleNumer()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryDzialekEwidencyjnych = ["100"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryDzialekEwidencyjnych.Validation
            .IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDzialkaNumerZawieraSlash()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryDzialekEwidencyjnych = ["100/1"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryDzialekEwidencyjnych.Validation
            .IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOstrzec_GdyDzialkaNumerLooksLikeNumer()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryDzialekEwidencyjnych = ["100/1A"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryDzialekEwidencyjnych.Value[0].Validation
            .IsWarning().Should().BeTrue();
    }

    [TestCase("100.1")]
    [TestCase("100@1")]
    [TestCase("100#1")]
    [TestCase("100$1")]
    [TestCase("100%1")]
    [TestCase("100&1")]
    [TestCase("100*1")]
    [TestCase("100+1")]
    [TestCase("100=1")]
    [TestCase("100!1")]
    [TestCase("100?1")]
    [TestCase("100 1")]
    [TestCase("100\\1")]
    [TestCase("100:1")]
    [TestCase("100;1")]
    public async Task PowinienOdrzucic_GdyDzialkaNumerZawieraNiedozwoloneZnaki(
    string numerDzialki)
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryDzialekEwidencyjnych = [numerDzialki];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryDzialekEwidencyjnych.Value[0].Validation
            .IsFail().Should().BeTrue(
                "numer działki '{0}' zawiera niedozwolone znaki",
                numerDzialki);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumerKwJestPoprawny()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryKw = ["KR1P/00012345/6"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryKw.Value[0].Validation
            .IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOstrzec_GdyNumerKwJestTylkoCyfry()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryKw = ["1234567890"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryKw.Value[0].Validation
            .IsWarning().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerKwZawieraNiedozwoloneZnaki()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.NumeryKw = ["KR1P-00012345-6"];

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.NumeryKw.Value[0].Validation
            .IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPowiatNiePodano()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.Powiat = null;

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.Powiat.Validation.IsFail().Should().BeTrue();
        daneValid.Powiat.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyGminaNiePodano()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();

        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.Gmina = null;

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        daneValid.Gmina.Validation.IsFail().Should().BeTrue();
        daneValid.Gmina.Validation.Code.Should().Be(CodeValidation.MissingData);
    }
}

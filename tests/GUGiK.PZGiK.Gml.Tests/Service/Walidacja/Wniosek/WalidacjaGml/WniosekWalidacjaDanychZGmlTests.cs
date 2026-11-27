using FluentAssertions;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekWalidacjaDanychZGmlTests
{
    private string _dataDir = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataDir = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "Files");
    }

    [Test]
    public async Task ValidateZGml_PowinienPrzejsc_GdyP123456IEGiBPlikJestPoprawny()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var valid = await Validate(wniosek);

        valid.Should().NotBeNull();

        valid.Validation.IsPass().Should().BeTrue();

        valid.WniosekP.Validation.IsPass().Should().BeTrue();

        valid.WniosekEGiB.Validation.IsPass().Should().BeTrue();

        var p = valid.WniosekP.Value!;

        p.WnioskiP1.Validation.IsPass().Should().BeTrue();
        p.WnioskiP2.Validation.IsPass().Should().BeTrue();
        p.WnioskiP3.Validation.IsPass().Should().BeTrue();
        p.WnioskiP4.Validation.IsPass().Should().BeTrue();
        p.WnioskiP5.Validation.IsPass().Should().BeTrue();
        p.WnioskiP6.Validation.IsPass().Should().BeTrue();

        AssertListItemsArePass(p.WnioskiP1, "WnioskiP1");
        AssertListItemsArePass(p.WnioskiP2, "WnioskiP2");
        AssertListItemsArePass(p.WnioskiP3, "WnioskiP3");
        AssertListItemsArePass(p.WnioskiP4, "WnioskiP4");
        AssertListItemsArePass(p.WnioskiP5, "WnioskiP5");
        AssertListItemsArePass(p.WnioskiP6, "WnioskiP6");
    }

    [Test]
    public async Task ValidateZGml_PowinienPrzejsc_GdyP12346IEGiBSaPoprawionyWMemory()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        FixP4(wniosek);
        FixP6(wniosek);

        var valid = await Validate(wniosek);

        valid.Should().NotBeNull();

        valid.Validation.IsPass().Should().BeTrue();

        valid.WniosekP.Validation.IsPass().Should().BeTrue();

        valid.WniosekEGiB.Validation.IsPass().Should().BeTrue();

        var p = valid.WniosekP.Value!;

        p.WnioskiP1.Validation.IsPass().Should().BeTrue();
        p.WnioskiP2.Validation.IsPass().Should().BeTrue();
        p.WnioskiP3.Validation.IsPass().Should().BeTrue();
        p.WnioskiP4.Validation.IsPass().Should().BeTrue();
        p.WnioskiP5.Validation.IsPass().Should().BeTrue();
        p.WnioskiP6.Validation.IsPass().Should().BeTrue();

        AssertListItemsArePass(p.WnioskiP1, "WnioskiP1");
        AssertListItemsArePass(p.WnioskiP2, "WnioskiP2");
        AssertListItemsArePass(p.WnioskiP3, "WnioskiP3");
        AssertListItemsArePass(p.WnioskiP4, "WnioskiP4");
        AssertListItemsArePass(p.WnioskiP5, "WnioskiP5");
        AssertListItemsArePass(p.WnioskiP6, "WnioskiP6");

        AssertNoFail(valid.WniosekP.Value!, "WniosekP");
        AssertNoFail(valid.WniosekEGiB.Value!, "WniosekEGiB");
    }

    [Test]
    public async Task ValidateZGml_PowinienPrzejsc_OkreslenieMaterialowElementy()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        p.OkreslenieMaterialow.Validation.IsPass().Should().BeTrue();

        AssertListItemsArePass(
            p.OkreslenieMaterialow,
            "OkreslenieMaterialow");
    }

    [Test]
    public async Task ValidateZGml_PowinienPrzejsc_WnioskiP1Elementy()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        p.WnioskiP1.Validation.IsPass().Should().BeTrue();

        AssertListItemsArePass(p.WnioskiP1, "WnioskiP1");

        foreach (var item in p.WnioskiP1.Value)
        {
            item.Value.Should().NotBeNull();
            item.Value!.Validation.IsPass().Should().BeTrue();

            item.Value.DaneIdentyfikujaceObszar.Validation.IsPass().Should().BeTrue();
        }
    }

    [Test]
    public async Task ValidateZGml_PowinienPrzejsc_WnioskiP2Elementy()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        p.WnioskiP2.Validation.IsPass().Should().BeTrue();

        AssertListItemsArePass(p.WnioskiP2, "WnioskiP2");

        foreach (var item in p.WnioskiP2.Value)
        {
            item.Value.Should().NotBeNull();
            item.Value!.Validation.IsPass().Should().BeTrue();

            item.Value.WybraneObiekty.Validation.IsPass().Should().BeTrue();

            AssertListItemsArePass(
                item.Value.WybraneObiekty,
                "WnioskiP2.WybraneObiekty");

            item.Value.DaneIdentyfikujaceObszar.Validation.IsPass().Should().BeTrue();
        }
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyOkreslenieMaterialowJestPusty()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.OkreslenieMaterialow = [];

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.OkreslenieMaterialow.Validation.IsFail().Should().BeTrue();

        p.OkreslenieMaterialow.Validation.Code.Should()
            .Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyOkreslenieMaterialowMaTooManyElementy()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.OkreslenieMaterialow =
        [
            WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow,
            WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow,
            WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu,
            WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych,
            WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB,
            WniosekPOkreslenieMaterialow.InneMaterialy,
            WniosekPOkreslenieMaterialow.InneMaterialy
        ];

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.OkreslenieMaterialow.Validation.IsFail().Should().BeTrue();

        p.OkreslenieMaterialow.Validation.Code.Should()
            .Be(CodeValidation.ExceededCardinality);
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdySposobyUdostepnieniaJestPusty()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.SposobyUdostepnienia = [];

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.SposobyUdostepnienia.Validation.IsFail().Should().BeTrue();

        p.SposobyUdostepnienia.Validation.Code.Should()
            .Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyWysylkaNaAdresInnyWybranyIAdresNiePodano()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaNaAdresInny
        ];

        wniosek.WniosekP.WysylkaNaAdresInny = null;

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.WysylkaNaAdresInny.Validation.IsFail().Should().BeTrue();

        p.WysylkaNaAdresInny.Validation.Code.Should()
            .Be(CodeValidation.MissingData);

        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailNiePodano()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = null;

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();

        p.EmailDoWysylki.Validation.Code.Should()
            .Be(CodeValidation.MissingData);

        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailJestNiepoprawny()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = "bledny-email";

        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();

        p.EmailDoWysylki.Validation.Code.Should()
            .Be(CodeValidation.InvalidData);

        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyP2WymagaZakresDzialkiIZakresNiePodano()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.WybraneObiekty =
        [
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne
        ];

        p2.ZakresDzialkiEwidencyjne = null;

        var valid = await Validate(wniosek);

        var p2Valid = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p2Valid.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();

        p2Valid.ZakresDzialkiEwidencyjne.Validation.Code.Should()
            .Be(CodeValidation.MissingData);

        p2Valid.WybraneObiekty.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienNieWymagaP2WnioskodawcyInteres_DlaGeometriaTylkoDane()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");
        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczne;
        p2.WybraneObiekty = [WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne];
        p2.ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.TylkoDaneGeometryczne;
        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        var valid = await Validate(wniosek);
        var p2Valid = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        p2Valid.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
        p2Valid.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZgml_PowinienWymagacInteresu_GdyDaneMogaZawieracDaneOsobowe()
    {
        // Arrange
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");
        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.ZbiorDanych =
            WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweGeometryczneIOpisowe;

        p2.WybraneObiekty =
        [
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne
        ];

        p2.ZakresDzialkiEwidencyjne =
            WniosekP2ZakresEGiB.PelnaInformacja;

        p2.WnioskodawcaInteres = null;
        p2.InteresPrawnyWynikajacyZ = null;
        p2.InteresPrawnyWZwiazkuZ = null;

        // Act
        var valid = await Validate(wniosek);
        var p2Valid = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        // Assert
        p2Valid.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        p2Valid.WnioskodawcaInteres.Validation.Code
            .Should().Be(CodeValidation.MissingData);

        p2Valid.InteresPrawnyWynikajacyZ.Validation.IsNone().Should().BeTrue();
        p2Valid.InteresPrawnyWZwiazkuZ.Validation.IsNone().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienWymagaP2WnioskodawcyInteres_DlaDaneOznaczonyZPrzypisJeden()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");
        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.ZbiorDanych = WniosekP2ZbiorDanychEGiB.DanePrzedmiotoweOpisowe;
        p2.WnioskodawcaInteres = null;

        var valid = await Validate(wniosek);
        var p2Valid = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        p2Valid.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        p2Valid.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienNieWymagaP5WnioskodawcyInteres_DlaRaportyBezOsoboweDane()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");
        var p5 = wniosek.WniosekP!.WnioskiP5![0];

        p5.KopieRejestrow = [WniosekP5KopiaRejestru.Gruntow];
        p5.ZakresRejestru = WniosekP5ZakresRejestru.BezDanychOsobowych;
        p5.KopieKartotek = [];
        p5.WykazySkorowidze = [WniosekP5WykazSkorowidz.DzialekEwidencyjnych];
        p5.WnioskodawcaInteres = null;
        p5.InteresPrawnyWynikajacyZ = null;
        p5.InteresPrawnyWZwiazkuZ = null;

        var valid = await Validate(wniosek);
        var p5Valid = valid.WniosekP.Value!.WnioskiP5.Value[0].Value!;

        p5Valid.WnioskodawcaInteres.Validation.IsNone().Should().BeTrue();
        p5Valid.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienWymagaP5WnioskodawcyInteres_DlaRaportOznaczonyZPrzypisDwa()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");
        var p5 = wniosek.WniosekP!.WnioskiP5![0];

        p5.KopieRejestrow = [WniosekP5KopiaRejestru.Budynkow];
        p5.KopieKartotek = [];
        p5.WykazySkorowidze = [];
        p5.WnioskodawcaInteres = null;

        var valid = await Validate(wniosek);
        var p5Valid = valid.WniosekP.Value!.WnioskiP5.Value[0].Value!;

        p5Valid.WnioskodawcaInteres.Validation.IsFail().Should().BeTrue();
        p5Valid.WnioskodawcaInteres.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyEGiBPrzedmiotyWnioskuJestPusty()
    {

        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [];

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        egib.PrzedmiotyWniosku.Validation.IsFail().Should().BeTrue();

        egib.PrzedmiotyWniosku.Validation.Code.Should()
            .Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyEGiBIdentyfikacjaUkladJestNiepoprawny()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        var dane = wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!;

        dane.Adres = null;
        dane.NumeryKw = [];
        dane.NumeryDzialekEwidencyjnych = [];
        dane.NumeryBudynkow = [];
        dane.NumeryLokali = [];
        dane.NrJednostkiRejestrowej = null;

        var valid = await Validate(wniosek);

        var daneValid = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        daneValid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_PowinienOdrzucic_GdyPowiatNiePodano()
    {
        var wniosek = Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml");

        wniosek.WniosekEGiB!.DaneIdentyfikujaceNieruchomosc!.Powiat = null;

        var valid = await Validate(wniosek);

        var dane = valid.WniosekEGiB.Value!
            .DaneIdentyfikujaceNieruchomosc.Value!;

        dane.Powiat.Validation.IsFail().Should().BeTrue();

        dane.Powiat.Validation.Code.Should()
            .Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task ValidateZGml_PowinienZachowacOpcjonalnePolaJakoNone_GdyTheyNiePodano()
    {

        var valid = await Validate(
            Deserialize("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var p = valid.WniosekP.Value!;

        p.OznaczenieKancelaryjne.Validation.IsNone().Should().BeTrue();
        p.EmailDoWysylki.Validation.IsNone().Should().BeTrue();
        p.NosnikWnioskodawcyOdbiorOsobisty.Validation.IsNone().Should().BeTrue();
        p.NosnikWnioskodawcyWskazanyAdres.Validation.IsNone().Should().BeTrue();
    }

    private static readonly string[] EGiBSposobyOdbioruValidFiles =
    {
        "wniosek-EGiB-sposobyOdbioru-pass-1-odbiorOsobisty.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-2-wysylkaNaAdresWnioskodawcy.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-3-wysylkaNaAdresInny.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-4-innySposobOdbioru.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-5-eDoreczenie.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml"
    };

    [TestCaseSource(nameof(EGiBSposobyOdbioruValidFiles))]
    public async Task ValidateZGml_EGiBSposobyOdbioru_PowinienPrzejsc_GdyPoprawny(string fileName)
    {
        var wniosek = Deserialize(fileName);

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.SposobyOdbioru.Validation
            .IsPass()
            .Should().BeTrue();

        egib.SposobyOdbioru.Value
            .Should()
            .OnlyContain(x => x.Validation.IsPass());
    }

    [Test]
    public async Task ValidateZGml_EGiBSposobyOdbioru_Mieszane_PowinienPrzejscKazdyElement()
    {
        var wniosek = Deserialize(
            "wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml");

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.SposobyOdbioru.Value
            .Should().HaveCountGreaterThan(1);

        egib.SposobyOdbioru.Value
            .Should().OnlyContain(x => x.Validation.IsPass());

        egib.SposobyOdbioru.Validation
            .IsPass().Should().BeTrue();
    }

    [TestCase("wniosek-EGiB-sposobyOdbioru-faill-1-empty.gml")]
    [TestCase("wniosek-EGiB-sposobyOdbioru-faill-2-none.gml")]
    [TestCase("wniosek-EGiB-sposobyOdbioru-faill-7-przekroczonaIlosc.gml")]
    public async Task ValidateZGml_EGiBSposobyOdbioru_PowinienOdrzucic_GdyListaJestNiepoprawny(string fileName)
    {
        var wniosek = Deserialize(fileName);

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        egib.SposobyOdbioru.Validation.IsFail()
            .Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_EGiB_WysylkaNaAdresWnioskodawcy_PowinienOdrzucic_GdyAdresBrak()
    {
        var wniosek = Deserialize(
            "wniosek-EGiB-sposobyOdbioru-faill-3-brakAdresuWnioskodawcy.gml");

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        var sposob = egib.SposobyOdbioru.Value.Single(
            x => x.Value ==
                 WniosekEGiBSposobOdbioru.WysylkaNaAdresWnioskodawcy);

        egib.SposobyOdbioru.Validation.IsFail()
            .Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_EGiB_WysylkaNaAdresInny_PowinienOdrzucic_GdyAdresBrak()
    {
        var wniosek = Deserialize(
            "wniosek-EGiB-sposobyOdbioru-faill-4-brakAdresuInnego.gml");

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        var sposob = egib.SposobyOdbioru.Value.Single(
            x => x.Value ==
                 WniosekEGiBSposobOdbioru.WysylkaNaAdresInny);

        sposob.Validation.IsFail()
            .Should().BeTrue();

        egib.WysylkaNaAdresInny.Validation.IsFail()
            .Should().BeTrue();

        egib.SposobyOdbioru.Validation.IsFail()
            .Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_EGiB_InnySposobOdbioru_PowinienOdrzucic_GdyOpisBrak()
    {
        var wniosek = Deserialize(
            "wniosek-EGiB-sposobyOdbioru-faill-5-brakInnegoSposobu.gml");

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        var sposob = egib.SposobyOdbioru.Value.Single(
            x => x.Value ==
                 WniosekEGiBSposobOdbioru.InnySposobOdbioru);

        sposob.Validation.IsFail()
            .Should().BeTrue();

        egib.SposobyOdbioru.Validation.IsFail()
            .Should().BeTrue();
    }

    [Test]
    public async Task ValidateZGml_EGiB_EDoreczenie_PowinienOdrzucic_GdyEDoreczenieAdresBrak()
    {
        var wniosek = Deserialize(
            "wniosek-EGiB-sposobyOdbioru-faill-6-brakEdoreczen.gml");

        var valid = await Validate(wniosek);

        var egib = valid.WniosekEGiB.Value!;

        var sposob = egib.SposobyOdbioru.Value.Single(
            x => x.Value ==
                 WniosekEGiBSposobOdbioru.EDoreczenie);

        egib.SposobyOdbioru.Validation.IsFail()
            .Should().BeTrue();
    }

    private Wniosek Deserialize(string fileName)
    {
        var deserializer = new WniosekDeserializer();

        return deserializer.DeserializeFromFile(PathOf(fileName));
    }

    private static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();

        return await validator.ValidateAsync(wniosek)
            .ConfigureAwait(false);
    }

    private string PathOf(string fileName)
    {
        var path = Path.Combine(_dataDir, fileName);

        if (!File.Exists(path))
        {
            Assert.Fail("Brak pliku testowego: " + path + ".");
        }

        return path;
    }

    private static void AssertListItemsArePass<T>(
        ListPropertyValid<T> list,
        string path)
    {
        list.Value.Should().NotBeEmpty(path);

        foreach (var item in list.Value)
        {
            item.Validation.IsPass().Should().BeTrue(path);

            if (item.Value is ClassValid classValid)
            {
                classValid.Validation.IsPass().Should().BeTrue(path);
            }
        }
    }

    private static void AssertNoFail(
        ClassValid valid,
        string path)
    {
        var statuses = ValidationStatusReader.GetStatuses(valid, path);
        var failures = statuses
            .Where(x => x.Status == ValidationStatus.Fail)
            .ToList();

        failures.Should().BeEmpty(
            "Nie powinno być błędów walidacji. Błędy: {0}",
            string.Join(", ", failures.Select(x => x.Path)));
    }

    private static void FixP4(Wniosek wniosek)
    {
        var p4 = wniosek.WniosekP!.WnioskiP4![0];

        p4.ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych;

        p4.WybraneZbiory =
        [
            WniosekP4WybranyZbiorDanychBDOT500.SportRekreacja
        ];
    }

    private static void FixP6(Wniosek wniosek)
    {
        foreach (var p6 in wniosek.WniosekP!.WnioskiP6!)
        {
            p6.ZakresyMaterialow = [WniosekP6ZakresMaterialu.InneNiewymienione];

            if (string.IsNullOrWhiteSpace(p6.InneNiewymienione))
            {
                p6.InneNiewymienione = "Inne materiały";
            }
        }
    }
}

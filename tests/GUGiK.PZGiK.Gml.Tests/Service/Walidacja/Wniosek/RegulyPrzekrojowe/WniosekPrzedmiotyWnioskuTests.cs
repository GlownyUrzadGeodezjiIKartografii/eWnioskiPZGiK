using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;
[TestFixture]
public sealed class WniosekPrzedmiotyWnioskuTests
{
    private static async Task<WniosekValid> Validate(Wniosek model)
        => await new WniosekValidator()
            .ValidateAsync(model)
            .ConfigureAwait(false);

    [Test]
    public void OkreslenieMaterialow_PowinienZawieracDokladnieSzescWartosci_IBezRcn()
    {
        var names = Enum.GetNames<WniosekPOkreslenieMaterialow>();

        names.Should().HaveCount(6);
        names.Should().NotContain(x =>
            x.Contains("RCN", StringComparison.OrdinalIgnoreCase) ||
            x.Contains("RejestrCen", StringComparison.OrdinalIgnoreCase));
    }

    [Test]
    public void CelPobraniaMaterialow_NiePowinienZawieracStaryWycenaNieruchomosci()
    {
        Enum.GetNames<WniosekPCelPobraniaMaterialow>()
            .Should()
            .NotContain(x => x.Contains(
                "WykonanieWycenyNieruchomosci",
                StringComparison.OrdinalIgnoreCase));
    }

    [TestCase(WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych)]
    [TestCase(WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB)]
    [TestCase(WniosekPOkreslenieMaterialow.InneMaterialy)]
    public async Task WybranyMaterial_PowinienOdrzucic_GdyOdpowiadajacyPSekcjaJestPusty(
        WniosekPOkreslenieMaterialow material)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p = w.WniosekP!;

        p.OkreslenieMaterialow = [material];

        p.WnioskiP1 = [];
        p.WnioskiP2 = [];
        p.WnioskiP3 = [];
        p.WnioskiP4 = [];
        p.WnioskiP5 = [];
        p.WnioskiP6 = [];

        var valid = await Validate(w);
        var pValid = valid.WniosekP.Value!;

        valid.Validation.IsFail()
            .Should().BeTrue(
                $"materiał {material} wymaga odpowiadającej mu sekcji P1-P6");

        pValid.OkreslenieMaterialow.Value[0]
            .Validation.IsFail()
            .Should().BeTrue();

        pValid.OkreslenieMaterialow.Validation
            .IsFail()
            .Should().BeTrue();
    }

    [TestCase(WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychEwidencjiGruntowIBudynkow)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychGeodezyjnejEwidencjiSieciUzbrojeniaTerenu)]
    [TestCase(WniosekPOkreslenieMaterialow.BazaDanychObiektowTopograficznych)]
    [TestCase(WniosekPOkreslenieMaterialow.RaportyTworzoneNaPodstawieBazyDanychEGiB)]
    [TestCase(WniosekPOkreslenieMaterialow.InneMaterialy)]
    public async Task KazdyAktualnyMaterial_PowinienBycAkceptowany(WniosekPOkreslenieMaterialow material)
    {
        var w = TestWniosekFactory.CreateValidWniosekP(material);

        var valid = await Validate(w);
        var p = valid.WniosekP.Value!;

        p.OkreslenieMaterialow.Value
            .Should().ContainSingle(x => x.Value.Equals(material));

        p.OkreslenieMaterialow.Value[0]
            .Validation.IsPass()
            .Should().BeTrue();

        p.OkreslenieMaterialow.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation.IsPass()
            .Should().BeTrue();
    }

    [TestCaseSource(nameof(AllCele))]
    public async Task KazdyAktualnyCelPobraniaMaterialow_PowinienBycHandled(WniosekPCelPobraniaMaterialow value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        w.WniosekP!.CelPobraniaMaterialow = value;

        var valid = await Validate(w);

        valid.WniosekP.Value!.CelPobraniaMaterialow.Value
            .Should().Be(value);

        valid.WniosekP.Value.CelPobraniaMaterialow.Validation
       .IsPass().Should().BeTrue();

        valid.Validation.IsPass()
            .Should().BeTrue();
    }

    [TestCaseSource(nameof(AllSposobyUdostepnienia))]
    public async Task KazdySposobUdostepnienia_PowinienBycHandled(WniosekPSposobUdostepnienia value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p = w.WniosekP!;

        p.SposobyUdostepnienia = [value];
        p.EmailDoWysylki =
            value == WniosekPSposobUdostepnienia.WysylkaEmail
                ? "test@test.pl"
                : null;

        p.WysylkaNaAdresInny =
            value == WniosekPSposobUdostepnienia.WysylkaNaAdresInny
                ? TestWniosekFactory.CreateValidWnioskodawca().Adres
                : null;

        p.InnySposobOdbioru =
            value == WniosekPSposobUdostepnienia.InnySposobOdbioru
                ? "Odbiór przez pełnomocnika"
                : null;

        var valid = await Validate(w);

        valid.WniosekP.Value!.SposobyUdostepnienia.Value
            .Should().ContainSingle(x => x.Value.Equals(value));

        valid.WniosekP.Value.SposobyUdostepnienia.Value[0]
            .Validation.IsPass()
            .Should().BeTrue();

        valid.WniosekP.Value.SposobyUdostepnienia.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation.IsPass()
            .Should().BeTrue();
    }

    [TestCaseSource(nameof(AllP2Interesy))]
    public async Task P2_KazdyWnioskodawcaInteres_PowinienBycHandled(WniosekP2WnioskodawcaInteres value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        p2.WnioskodawcaInteres = value;

        if (value == WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
        {
            p2.InteresPrawnyWynikajacyZ = "ustawy";
            p2.InteresPrawnyWZwiazkuZ = "postępowaniem";
        }
        else
        {
            p2.InteresPrawnyWynikajacyZ = null;
            p2.InteresPrawnyWZwiazkuZ = null;
        }

        var valid = await Validate(w);
        var result = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        result.WnioskodawcaInteres.Value.Should().Be(value);

        result.WnioskodawcaInteres.Validation
            .IsPass().Should().BeTrue();

        result.Validation
            .IsPass().Should().BeTrue();

        valid.Validation
            .IsPass().Should().BeTrue();
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task P2_InteresPrawny_PowinienWymagaObaWyjasnieniePola(bool missingWynikajacyZ, bool missingWZwiazkuZ)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        p2.WnioskodawcaInteres =
            WniosekP2WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        p2.InteresPrawnyWynikajacyZ =
            missingWynikajacyZ ? null : "ustawy";
        p2.InteresPrawnyWZwiazkuZ =
            missingWZwiazkuZ ? null : "postępowaniem";

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [TestCaseSource(nameof(AllP2Obiekty))]
    public async Task P2_KazdyWybranyObiekt_PowinienBycHandled(WniosekP2WybranyObiektEGiB value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        p2.WybraneObiekty = [value];
        p2.ZakresDzialkiEwidencyjne =
            value == WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne
                ? WniosekP2ZakresEGiB.PelnaInformacja
                : null;

        p2.ZakresBudynki =
            value == WniosekP2WybranyObiektEGiB.Budynki
                ? WniosekP2ZakresEGiB.PelnaInformacja
                : null;

        var valid = await Validate(w);
        var result = valid.WniosekP.Value!
            .WnioskiP2.Value[0].Value!;

        result.WybraneObiekty.Value
            .Should().ContainSingle(x => x.Value.Equals(value));

        result.WybraneObiekty.Value[0]
            .Validation.IsPass()
            .Should().BeTrue();

        result.WybraneObiekty.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [Test]
    public async Task P2_Budynki_PowinienOdrzucic_GdyZakresBudynkiNiePodano()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        p2.WybraneObiekty =
        [
            WniosekP2WybranyObiektEGiB.Budynki
        ];
        p2.ZakresDzialkiEwidencyjne = null;
        p2.ZakresBudynki = null;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue(
            "wybranie budynków wymaga zakresBudynki");
    }

    [TestCaseSource(nameof(AllP2Zakresy))]
    public async Task P2_Budynki_PowinienAcceptKazdyZakresBudynki(WniosekP2ZakresEGiB value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        p2.WybraneObiekty =
        [
            WniosekP2WybranyObiektEGiB.Budynki
        ];
        p2.ZakresDzialkiEwidencyjne = null;
        p2.ZakresBudynki = value;

        var valid = await Validate(w);
        var result = valid.WniosekP.Value!
            .WnioskiP2.Value[0].Value!;

        result.ZakresBudynki.Value.Should().Be(value);

        result.ZakresBudynki.Validation
            .IsPass()
            .Should().BeTrue();

        result.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [Test]
    public async Task P2_PowinienOdrzucic_GdyMoreNizOsiemObiektySaPodany()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p2 = w.WniosekP!.WnioskiP2![0];

        var values = Enum.GetValues<WniosekP2WybranyObiektEGiB>().ToList();
        values.Add(values[0]);

        p2.WybraneObiekty = values;
        p2.ZakresDzialkiEwidencyjne = WniosekP2ZakresEGiB.PelnaInformacja;
        p2.ZakresBudynki = WniosekP2ZakresEGiB.PelnaInformacja;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P3_WybraneKlasy_PowinienOdrzucic_GdyListaJestPusty()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p3 = w.WniosekP!.WnioskiP3![0];

        p3.ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy;
        p3.WybraneKlasy = [];

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P3_PowinienAcceptWszystkieDefinedKlasy()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p3 = w.WniosekP!.WnioskiP3![0];

        p3.ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy;
        p3.WybraneKlasy =
            Enum.GetValues<WniosekP3WybranaKlasaGESUT>().ToList();

        var valid = await Validate(w);

        var result = valid.WniosekP.Value!
            .WnioskiP3.Value[0].Value!;

        result.WybraneKlasy.Validation
            .IsPass()
            .Should().BeTrue();

        result.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [Test]
    public async Task P3_PowinienOdrzucic_GdyMoreNizDziesiecKlasySaPodany()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p3 = w.WniosekP!.WnioskiP3![0];

        var values = Enum.GetValues<WniosekP3WybranaKlasaGESUT>().ToList();
        while (values.Count <= 10)
            values.Add(values[0]);

        p3.ZakresBazy = WniosekP3ZakresBazyGESUT.WybraneKlasy;
        p3.WybraneKlasy = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P4_WybranyZbiory_PowinienOdrzucic_GdyListaJestPusty()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p4 = w.WniosekP!.WnioskiP4![0];

        p4.ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych;
        p4.WybraneZbiory = [];

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P4_PowinienAcceptWszystkieDefinedZbiory()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p4 = w.WniosekP!.WnioskiP4![0];

        p4.ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych;
        p4.WybraneZbiory =
            Enum.GetValues<WniosekP4WybranyZbiorDanychBDOT500>().ToList();

        var valid = await Validate(w);

        var result = valid.WniosekP.Value!
            .WnioskiP4.Value[0].Value!;

        result.WybraneZbiory.Validation
            .IsPass()
            .Should().BeTrue();

        result.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [Test]
    public async Task P4_PowinienOdrzucic_GdyMoreNizOsiemZbiorySaPodany()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p4 = w.WniosekP!.WnioskiP4![0];

        var values =
            Enum.GetValues<WniosekP4WybranyZbiorDanychBDOT500>().ToList();
        while (values.Count <= 8)
            values.Add(values[0]);

        p4.ZakresBazy = WniosekP4ZakresBazyBDOT500.WybranyZbiorDanych;
        p4.WybraneZbiory = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [TestCaseSource(nameof(AllP5Interesy))]
    public async Task P5_KazdyWnioskodawcaInteres_PowinienBycHandled(WniosekP5WnioskodawcaInteres value)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        p5.WnioskodawcaInteres = value;

        if (value == WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
        {
            p5.InteresPrawnyWynikajacyZ = "ustawy";
            p5.InteresPrawnyWZwiazkuZ = "postępowaniem";
        }
        else
        {
            p5.InteresPrawnyWynikajacyZ = null;
            p5.InteresPrawnyWZwiazkuZ = null;
        }

        var valid = await Validate(w);
        var result = valid.WniosekP.Value!
            .WnioskiP5.Value[0].Value!;

        result.WnioskodawcaInteres.Value
            .Should().Be(value);

        result.WnioskodawcaInteres.Validation
            .IsPass()
            .Should().BeTrue();

        result.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task P5_InteresPrawny_PowinienWymagaObaWyjasnieniePola(bool missingWynikajacyZ, bool missingWZwiazkuZ)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        p5.WnioskodawcaInteres =
            WniosekP5WnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        p5.InteresPrawnyWynikajacyZ =
            missingWynikajacyZ ? null : "ustawy";
        p5.InteresPrawnyWZwiazkuZ =
            missingWZwiazkuZ ? null : "postępowaniem";

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P5_PowinienOdrzucic_GdyPostacMaterialowJestPusty()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        w.WniosekP!.WnioskiP5![0].PostacMaterialow = [];

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P5_PowinienOdrzucic_GdyMoreNizTrzyKopieRejestrow()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        var values = Enum.GetValues<WniosekP5KopiaRejestru>().ToList();
        while (values.Count <= 3)
            values.Add(values[0]);
        p5.KopieRejestrow = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P5_PowinienOdrzucic_GdyMoreNizDwaKopieKartotek()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        var values = Enum.GetValues<WniosekP5KopiaKartoteki>().ToList();
        while (values.Count <= 2)
            values.Add(values[0]);
        p5.KopieKartotek = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P5_PowinienOdrzucic_GdyMoreNizDwaWykazySkorowidze()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        var values = Enum.GetValues<WniosekP5WykazSkorowidz>().ToList();
        while (values.Count <= 2)
            values.Add(values[0]);
        p5.WykazySkorowidze = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P5_PowinienOdrzucic_GdyMoreNizDwaPostacieMaterialow()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p5 = w.WniosekP!.WnioskiP5![0];

        var values = Enum.GetValues<WniosekP5PostacMaterialu>().ToList();
        while (values.Count <= 2)
            values.Add(values[0]);
        p5.PostacMaterialow = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_PowinienOdrzucic_GdyZakresyMaterialowJestPusty()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        w.WniosekP!.WnioskiP6![0].ZakresyMaterialow = [];

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_PowinienOdrzucic_GdyMoreNizDwaZakresyMaterialow()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p6 = w.WniosekP!.WnioskiP6![0];

        var values = Enum.GetValues<WniosekP6ZakresMaterialu>().ToList();
        while (values.Count <= 2)
            values.Add(values[0]);
        p6.ZakresyMaterialow = values;
        p6.InneNiewymienione = "Inne dane";

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_InneNiewymienione_PowinienOdrzucic_GdyOpisBrak()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p6 = w.WniosekP!.WnioskiP6![0];

        p6.ZakresyMaterialow =
        [
            WniosekP6ZakresMaterialu.InneNiewymienione
        ];
        p6.InneNiewymienione = null;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_PowinienOdrzucic_GdyPostacMaterialowJestPusty()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        w.WniosekP!.WnioskiP6![0].PostacMaterialow = [];

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_PowinienOdrzucic_GdyMoreNizDwaPostacieMaterialow()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p6 = w.WniosekP!.WnioskiP6![0];

        var values = Enum.GetValues<WniosekP6PostacMaterialu>().ToList();
        while (values.Count <= 2)
            values.Add(values[0]);
        p6.PostacMaterialow = values;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task P6_Drukowana_PowinienOdrzucic_GdyLiczbaEgzemplarzyBrak()
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p6 = w.WniosekP!.WnioskiP6![0];
        var drukowana = Enum.GetValues<WniosekP6PostacMaterialu>()
            .Single(x => x.ToString().Equals(
                "Drukowana",
                StringComparison.OrdinalIgnoreCase));

        p6.PostacMaterialow = [drukowana];
        p6.LiczbaEgzemplarzy = null;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public async Task P6_Drukowana_PowinienOdrzucic_GdyLiczbaEgzemplarzyNieDodatnia(int count)
    {
        var w = TestWniosekFactory.CreateValidWniosekP();
        var p6 = w.WniosekP!.WnioskiP6![0];

        var drukowana = Enum.GetValues<WniosekP6PostacMaterialu>()
            .Single(x => x.ToString().Equals(
                "Drukowana",
                StringComparison.OrdinalIgnoreCase));

        p6.PostacMaterialow = [drukowana];
        p6.LiczbaEgzemplarzy = count;

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [TestCaseSource(nameof(AllEGiBInteresy))]
    public async Task EGiB_KazdyWnioskodawcaInteres_PowinienBycHandled(WniosekEGiBWnioskodawcaInteres value)
    {
        var w = TestWniosekFactory.CreateValidWniosekEGiB();
        var e = w.WniosekEGiB!;

        e.WnioskodawcaInteres = value;

        if (value == WniosekEGiBWnioskodawcaInteres.InteresPrawnyWDostepieDoDanych)
        {
            e.InteresPrawnyWynikajacyZ = "ustawy";
            e.InteresPrawnyWZwiazkuZ = "postępowaniem";
        }
        else
        {
            e.InteresPrawnyWynikajacyZ = null;
            e.InteresPrawnyWZwiazkuZ = null;
        }

        var valid = await Validate(w);
        var egib = valid.WniosekEGiB.Value!;

        egib.WnioskodawcaInteres.Value
            .Should().Be(value);

        egib.WnioskodawcaInteres.Validation
            .IsPass()
            .Should().BeTrue();

        egib.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task EGiB_InteresPrawny_PowinienWymagaObaWyjasnieniePola(bool missingWynikajacyZ, bool missingWZwiazkuZ)
    {
        var w = TestWniosekFactory.CreateValidWniosekEGiB();
        var e = w.WniosekEGiB!;

        e.WnioskodawcaInteres =
            WniosekEGiBWnioskodawcaInteres.InteresPrawnyWDostepieDoDanych;
        e.InteresPrawnyWynikajacyZ =
            missingWynikajacyZ ? null : "ustawy";
        e.InteresPrawnyWZwiazkuZ =
            missingWZwiazkuZ ? null : "postępowaniem";

        var valid = await Validate(w);

        valid.Validation.IsFail().Should().BeTrue();
    }

    [TestCaseSource(nameof(AllEGiBPostacie))]
    public async Task EGiB_KazdyPostacDokumentu_PowinienBycHandled(WniosekEGiBPostacDokumentu value)
    {
        var w = TestWniosekFactory.CreateValidWniosekEGiB();
        w.WniosekEGiB!.PostacDokumentow = [value];

        var valid = await Validate(w);
        var egib = valid.WniosekEGiB.Value!;

        egib.PostacDokumentow.Value
            .Should().ContainSingle(x => x.Value.Equals(value));

        egib.PostacDokumentow.Value[0]
            .Validation.IsPass()
            .Should().BeTrue();

        egib.PostacDokumentow.Validation
            .IsPass()
            .Should().BeTrue();

        egib.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [TestCaseSource(nameof(AllEGiBSposobyOdbioru))]
    public async Task EGiB_KazdySposobOdbioru_PowinienBycMapowany(List<WniosekEGiBSposobOdbioru> value)
    {
        var w = TestWniosekFactory.CreateValidWniosekEGiB();
        var e = w.WniosekEGiB!;

        e.SposobyOdbioru = value;

        if (value.Contains(WniosekEGiBSposobOdbioru.WysylkaNaAdresInny))
        {
            e.WysylkaNaAdresInny = TestWniosekFactory.CreateValidWnioskodawca().Adres;
        }
        else
        {
            e.WysylkaNaAdresInny = null;
        }

        if (value.Contains(WniosekEGiBSposobOdbioru.InnySposobOdbioru))
        {
            e.InnySposobOdbioru = "Inny sposób";
        }
        else
        {
            e.InnySposobOdbioru = null;
        }

        var valid = await Validate(w);
        var egib = valid.WniosekEGiB.Value!;

        egib.SposobyOdbioru.Value
            .Select(x => x.Value)
            .Should().Equal(value);

        egib.SposobyOdbioru.Validation
            .IsPass()
            .Should().BeTrue();

        egib.Validation
            .IsPass()
            .Should().BeTrue();

        valid.Validation
            .IsPass()
            .Should().BeTrue();
    }

    [Test]
    public async Task EGiB_WieleSposobyOdbioru_PowinienBycMapowany()
    {
        var w = TestWniosekFactory.CreateValidWniosekEGiB();
        var e = w.WniosekEGiB!;

        e.SposobyOdbioru =
        [
            WniosekEGiBSposobOdbioru.OdbiorOsobisty,
            WniosekEGiBSposobOdbioru.WysylkaNaAdresWnioskodawcy,
            WniosekEGiBSposobOdbioru.EDoreczenie
        ];

        var valid = await Validate(w);
        var egib = valid.WniosekEGiB.Value!;

        egib.SposobyOdbioru.Value
            .Select(x => x.Value)
            .Should().Equal(e.SposobyOdbioru);

        egib.SposobyOdbioru.Value
            .Should().OnlyContain(x => x.Validation.IsPass());

        egib.SposobyOdbioru.Validation
            .IsPass().Should().BeTrue();

        egib.Validation
            .IsPass().Should().BeTrue();

        valid.Validation
            .IsPass().Should().BeTrue();
    }

    private static IEnumerable<WniosekPCelPobraniaMaterialow> AllCele()
        => Enum.GetValues<WniosekPCelPobraniaMaterialow>();

    private static IEnumerable<WniosekPSposobUdostepnienia> AllSposobyUdostepnienia()
        => Enum.GetValues<WniosekPSposobUdostepnienia>();

    private static IEnumerable<WniosekP2WnioskodawcaInteres> AllP2Interesy()
        => Enum.GetValues<WniosekP2WnioskodawcaInteres>();

    private static IEnumerable<WniosekP2WybranyObiektEGiB> AllP2Obiekty()
        => Enum.GetValues<WniosekP2WybranyObiektEGiB>();

    private static IEnumerable<WniosekP2ZakresEGiB> AllP2Zakresy()
        => Enum.GetValues<WniosekP2ZakresEGiB>();

    private static IEnumerable<WniosekP5WnioskodawcaInteres> AllP5Interesy()
        => Enum.GetValues<WniosekP5WnioskodawcaInteres>();

    private static IEnumerable<WniosekEGiBWnioskodawcaInteres> AllEGiBInteresy()
        => Enum.GetValues<WniosekEGiBWnioskodawcaInteres>();

    private static IEnumerable<WniosekEGiBPostacDokumentu> AllEGiBPostacie()
        => Enum.GetValues<WniosekEGiBPostacDokumentu>();

    private static IEnumerable<List<WniosekEGiBSposobOdbioru>> AllEGiBSposobyOdbioru()
        => Enum.GetValues<WniosekEGiBSposobOdbioru>()
        .Select(x => new List<WniosekEGiBSposobOdbioru> { x });
}

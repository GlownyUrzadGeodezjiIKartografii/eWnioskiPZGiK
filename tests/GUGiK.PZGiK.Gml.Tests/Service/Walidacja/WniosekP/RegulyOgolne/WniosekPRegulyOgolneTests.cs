using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekPRegulyOgolneTests
{
    private static async Task<WniosekP1Valid> ValidateP1(WniosekP1 model)
    {
        var validator = new WniosekValidator();

        return await validator.ValidateAsync(model)
            .ConfigureAwait(false);
    }

    private static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();

        return await validator.ValidateAsync(wniosek)
            .ConfigureAwait(false);
    }

    private static void AssertListPass<T>(ListPropertyValid<T> list, string path)
    {
        list.Validation.IsPass().Should().BeTrue(path);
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

    [Test]
    public async Task PowinienPrzejsc_GdyWszystkieSiedemUdostepnieniaSposobySaWybrany()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();
        var p = wniosek.WniosekP!;
        p.SposobyUdostepnienia = Enum.GetValues<WniosekPSposobUdostepnienia>().ToList();
        p.WysylkaNaAdresInny = TestWniosekFactory.CreateValidWnioskodawca().Adres;
        p.InnySposobOdbioru = "Odbiór przez pełnomocnika";

        var valid = await Validate(wniosek);

        valid.Validation.IsPass().Should().BeTrue();
        AssertListPass(valid.WniosekP.Value!.SposobyUdostepnienia, "SposobyUdostepnienia");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWszystkiePSekcjeSaPoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();
        var valid = await Validate(wniosek);

        var p = valid.WniosekP.Value!;

        valid.WniosekP.Validation.IsPass().Should().BeTrue();

        p.Wnioskodawca.Value!.Validation.IsPass().Should().BeTrue();
        p.AdresatWniosku.Value!.Validation.IsPass().Should().BeTrue();

        p.OkreslenieMaterialow.Validation.IsPass().Should().BeTrue();
        p.CelPobraniaMaterialow.Validation.IsPass().Should().BeTrue();
        p.SposobyUdostepnienia.Validation.IsPass().Should().BeTrue();

        AssertListPass(p.WnioskiP1, "WnioskiP1");
        AssertListPass(p.WnioskiP2, "WnioskiP2");
        AssertListPass(p.WnioskiP3, "WnioskiP3");
        AssertListPass(p.WnioskiP4, "WnioskiP4");
        AssertListPass(p.WnioskiP5, "WnioskiP5");
        AssertListPass(p.WnioskiP6, "WnioskiP6");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPJestPusty()
    {

        var wniosek = new Wniosek
        {
            WewnetrznyId = "7ce648d3-e806-4889-92d5-191ec871716d",
            WniosekP = new WniosekP(),
            WniosekEGiB = null
        };

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        valid.WniosekP.Validation.IsFail().Should().BeTrue();

        p.Wnioskodawca.Validation.IsFail().Should().BeTrue();
        p.Data.Validation.IsFail().Should().BeTrue();
        p.AdresatWniosku.Validation.IsFail().Should().BeTrue();
        p.OkreslenieMaterialow.Validation.IsFail().Should().BeTrue();
        p.CelPobraniaMaterialow.Validation.IsFail().Should().BeTrue();
        p.SposobyUdostepnienia.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyOkreslenieMaterialowJestPusty()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();
        wniosek.WniosekP!.OkreslenieMaterialow = [];

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        p.OkreslenieMaterialow.Validation.IsFail().Should().BeTrue();
        p.OkreslenieMaterialow.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyOkreslenieMaterialowMaTooManyElementy()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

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
        p.OkreslenieMaterialow.Validation.Code.Should().Be(CodeValidation.ExceededCardinality);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyMapaMaterialJestWybranyIP1ListaJestPusty()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.OkreslenieMaterialow =
        [
            WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow
        ];
        wniosek.WniosekP.WnioskiP1 = [];

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.OkreslenieMaterialow.Value[0]
            .Validation.IsFail()
            .Should().BeTrue();

        p.WnioskiP1.Value.Should().BeEmpty();
        p.WnioskiP1.Validation
            .IsFail()
            .Should().BeTrue();
    }


    [Test]
    public async Task PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.Code.Should().Be(CodeValidation.MissingData);
        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailJestNiepoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = "bledny-email";

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWysylkaNaAdresInnyWybranyIAdresNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaNaAdresInny
        ];

        wniosek.WniosekP.WysylkaNaAdresInny = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        p.WysylkaNaAdresInny.Validation.IsFail().Should().BeTrue();
        p.WysylkaNaAdresInny.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWnioskodawcaEmailJestNiepoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.Wnioskodawca!.Email = "bledny-email";

        var valid = await Validate(wniosek);
        var wnioskodawca = valid.WniosekP.Value!.Wnioskodawca.Value!;

        wnioskodawca.Email.Validation.IsFail().Should().BeTrue();
        wnioskodawca.Email.Validation.Code.Should().Be(CodeValidation.InvalidData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyP2WymagaZakresDzialkiIZakresNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.WybraneObiekty =
        [
            WniosekP2WybranyObiektEGiB.DzialkiEwidencyjne
        ];

        p2.ZakresDzialkiEwidencyjne = null;

        var valid = await Validate(wniosek);
        var p2Valid = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!;

        valid.Validation.IsFail().Should().BeTrue();
        p2Valid.WnioskodawcaInteres.Validation.IsPass().Should().BeTrue();
        p2Valid.InteresPrawnyWynikajacyZ.Validation.IsPass().Should().BeTrue();
        p2Valid.InteresPrawnyWZwiazkuZ.Validation.IsPass().Should().BeTrue();
        p2Valid.ZakresDzialkiEwidencyjne.Validation.IsFail().Should().BeTrue();
        p2Valid.ZakresDzialkiEwidencyjne.Validation.Code.Should().Be(CodeValidation.MissingData);
        p2Valid.WybraneObiekty.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyP2DaneEGiBJestPusty()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        var p2 = wniosek.WniosekP!.WnioskiP2![0];

        p2.DaneIdentyfikujaceObszar!.RodzajDanychIdentyfikujacychObszar =
            WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;

        p2.DaneIdentyfikujaceObszar.JednostkiPodzialuDlaCelowEGiB = [];

        var valid = await Validate(wniosek);
        var dane = valid.WniosekP.Value!.WnioskiP2.Value[0].Value!
            .DaneIdentyfikujaceObszar.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        dane.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
        dane.JednostkiPodzialuDlaCelowEGiB.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienPozostawicPolaOpcjonalneJakoNone_GdyBrakWartosci()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.OdbiorOsobisty
        ];

        wniosek.WniosekP.EmailDoWysylki = null;
        wniosek.WniosekP.WysylkaNaAdresInny = null;
        wniosek.WniosekP.OznaczenieKancelaryjne = null;
        wniosek.WniosekP.NosnikWnioskodawcyOdbiorOsobisty = null;
        wniosek.WniosekP.NosnikWnioskodawcyWskazanyAdres = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.OznaczenieKancelaryjne.Validation.IsNone().Should().BeTrue();
        p.EmailDoWysylki.Validation.IsNone().Should().BeTrue();
        p.WysylkaNaAdresInny.Validation.IsNone().Should().BeTrue();
        p.NosnikWnioskodawcyOdbiorOsobisty.Validation.IsNone().Should().BeTrue();
        p.NosnikWnioskodawcyWskazanyAdres.Validation.IsNone().Should().BeTrue();
    }


    [Test]
    public async Task PowinienMapowacaIValidate_EmailDoWysylki_GdyWysylkaEmailWybrany()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = "jan.kowalski@test.pl";

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.EmailDoWysylki.Value.Should().Be("jan.kowalski@test.pl");
        p.EmailDoWysylki.Validation.IsPass().Should().BeTrue();
        p.EmailDoWysylki.Validation.ModelPath.Should().Be("WniosekP.EmailDoWysylki");
        p.EmailDoWysylki.Validation.GmlAttribute.Should().Be("emailDoWysylki");

        p.SposobyUdostepnienia.Validation.IsPass().Should().BeTrue();
        p.SposobyUdostepnienia.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailDoWysylkiNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.Code.Should().Be(CodeValidation.MissingData);
        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWysylkaEmailWybranyIEmailDoWysylkiJestNiepoprawny()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaEmail
        ];

        wniosek.WniosekP.EmailDoWysylki = "bledny-email";

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.EmailDoWysylki.Validation.IsFail().Should().BeTrue();
        p.EmailDoWysylki.Validation.Code.Should().Be(CodeValidation.InvalidData);
        p.SposobyUdostepnienia.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienMapowaca_NosnikWnioskodawcyPola()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.NosnikWnioskodawcyOdbiorOsobisty = true;
        wniosek.WniosekP.NosnikWnioskodawcyWskazanyAdres = false;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.NosnikWnioskodawcyOdbiorOsobisty.Value.Should().BeTrue();
        p.NosnikWnioskodawcyOdbiorOsobisty.Validation.ModelPath
            .Should().Be("WniosekP.NosnikWnioskodawcyOdbiorOsobisty");
        p.NosnikWnioskodawcyOdbiorOsobisty.Validation.GmlAttribute
            .Should().Be("nosnikWnioskodawcyOdbiorOsobisty");

        p.NosnikWnioskodawcyWskazanyAdres.Value.Should().BeFalse();
        p.NosnikWnioskodawcyWskazanyAdres.Validation.ModelPath
            .Should().Be("WniosekP.NosnikWnioskodawcyWskazanyAdres");
        p.NosnikWnioskodawcyWskazanyAdres.Validation.GmlAttribute
            .Should().Be("nosnikWnioskodawcyWskazanyAdres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWysylkaNaAdresInnyWybranyIAdresIstnieje()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.WysylkaNaAdresInny
        ];

        wniosek.WniosekP.WysylkaNaAdresInny = TestWniosekFactory.CreateAdres(
            "Warszawa",
            "00-950",
            "Inna",
            "99",
            "12");

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.WysylkaNaAdresInny.Validation.IsPass().Should().BeTrue();
        p.SposobyUdostepnienia.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdyP1DrukowanaMapaMaBezFormat()
    {

        var valid = await ValidateP1(new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
            PostacMapy = WniosekP1PostacMapy.Drukowana,
            SkalaMapy = WniosekP1SkalaMapy.S1000,
            FormatWydrukuMapy = null,
            KolorystykaWydrukuMapy = WniosekP1KolorystykaWydrukuMapy.CzarnoBiala,
            LiczbaEgzemplarzyMapyDrukowanej = 1
        });

        valid.FormatWydrukuMapy.Validation.IsFail().Should().BeTrue();
        valid.FormatWydrukuMapy.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyP1DrukowanaMapaMaBezColor()
    {

        var valid = await ValidateP1(new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
            PostacMapy = WniosekP1PostacMapy.Drukowana,
            SkalaMapy = WniosekP1SkalaMapy.S1000,
            FormatWydrukuMapy = WniosekP1FormatWydrukuMapy.A4,
            KolorystykaWydrukuMapy = null,
            LiczbaEgzemplarzyMapyDrukowanej = 1
        });

        valid.KolorystykaWydrukuMapy.Validation.IsFail().Should().BeTrue();
        valid.KolorystykaWydrukuMapy.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienOdrzucic_GdyP1DrukowanaMapaMaBezEgzemplarzeLiczba()
    {

        var valid = await ValidateP1(new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
            PostacMapy = WniosekP1PostacMapy.Drukowana,
            SkalaMapy = WniosekP1SkalaMapy.S1000,
            FormatWydrukuMapy = WniosekP1FormatWydrukuMapy.A4,
            KolorystykaWydrukuMapy = WniosekP1KolorystykaWydrukuMapy.CzarnoBiala,
            LiczbaEgzemplarzyMapyDrukowanej = null
        });

        valid.LiczbaEgzemplarzyMapyDrukowanej.Validation.IsFail().Should().BeTrue();
        valid.LiczbaEgzemplarzyMapyDrukowanej.Validation.Code.Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyP1DrukowanaMapaMaWszystkieDrukuParameters()
    {

        var valid = await ValidateP1(new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
            PostacMapy = WniosekP1PostacMapy.Drukowana,
            SkalaMapy = WniosekP1SkalaMapy.S1000,
            FormatWydrukuMapy = WniosekP1FormatWydrukuMapy.A4,
            KolorystykaWydrukuMapy = WniosekP1KolorystykaWydrukuMapy.CzarnoBiala,
            LiczbaEgzemplarzyMapyDrukowanej = 2
        });

        valid.FormatWydrukuMapy.Validation.IsPass().Should().BeTrue();
        valid.KolorystykaWydrukuMapy.Validation.IsPass().Should().BeTrue();
        valid.LiczbaEgzemplarzyMapyDrukowanej.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public async Task PowinienWalidowacP1ElementyWewnatrzPelnyWniosekP()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.OkreslenieMaterialow =
        [
            WniosekPOkreslenieMaterialow.MapaZasadniczaLubEwidencjiGruntowIBudynkow
        ];

        wniosek.WniosekP.WnioskiP1 =
        [
            new WniosekP1
            {
                RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
                PostacMapy = WniosekP1PostacMapy.Drukowana,
                SkalaMapy = WniosekP1SkalaMapy.S1000,
                FormatWydrukuMapy = null,
                KolorystykaWydrukuMapy = WniosekP1KolorystykaWydrukuMapy.CzarnoBiala,
                LiczbaEgzemplarzyMapyDrukowanej = 1
            }
        ];

        var valid = await Validate(wniosek);
        var p1 = valid.WniosekP.Value!.WnioskiP1.Value[0].Value!;

        p1.FormatWydrukuMapy.Validation.IsFail().Should().BeTrue();
        p1.FormatWydrukuMapy.Validation.Code.Should().Be(CodeValidation.MissingData);
        valid.WniosekP.Value!.WnioskiP1.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task NiePowinienSprawdzacNiepoprawnejWartosciEnum_GdyModelNieMozeJejReprezentowac()
    {

        var invalidScale = (WniosekP1SkalaMapy)250;

        var valid = await ValidateP1(new WniosekP1
        {
            RodzajMapy = WniosekP1RodzajMapy.Zasadnicza,
            PostacMapy = WniosekP1PostacMapy.Wektorowa,
            SkalaMapy = invalidScale
        });

        valid.SkalaMapy.Value.Should().Be(invalidScale);
    }


    [Test]
    public async Task PowinienPrzejsc_GdyInnySposobOdbioruWybranyIOpisIstnieje()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.InnySposobOdbioru
        ];

        wniosek.WniosekP.InnySposobOdbioru = "Odbiór przez upoważnionego pracownika";

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.SposobyUdostepnienia.Validation.IsPass().Should().BeTrue();

        p.SposobyUdostepnienia.Value
            .Should().ContainSingle();

        p.SposobyUdostepnienia.Value[0]
            .Validation.IsPass().Should().BeTrue();

        p.InnySposobOdbioru.Value
            .Should().Be("Odbiór przez upoważnionego pracownika");

        p.InnySposobOdbioru.Validation.IsPass()
            .Should().BeTrue();

        p.InnySposobOdbioru.Validation.ModelPath
            .Should().Be("WniosekP.InnySposobOdbioru");

        p.InnySposobOdbioru.Validation.GmlAttribute
            .Should().Be("innySposobOdbioru");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyInnySposobOdbioruWybranyIOpisNiePodano()
    {

        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.InnySposobOdbioru
        ];

        wniosek.WniosekP.InnySposobOdbioru = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();
        valid.WniosekP.Validation.IsFail().Should().BeTrue();

        p.InnySposobOdbioru.Validation.IsFail()
            .Should().BeTrue();

        p.InnySposobOdbioru.Validation.Code
            .Should().Be(CodeValidation.MissingData);

        p.SposobyUdostepnienia.Value[0]
            .Validation.IsFail().Should().BeTrue();
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("   ")]
    public async Task PowinienOdrzucic_GdyInnySposobOdbioruWybranyIOpisJestPusty(
    string value)
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.InnySposobOdbioru
        ];

        wniosek.WniosekP.InnySposobOdbioru = value;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.InnySposobOdbioru.Validation.IsFail()
            .Should().BeTrue();

        p.SposobyUdostepnienia.Value[0]
            .Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public async Task PowinienPozostawicInnySposobOdbioruJakoNone_GdyNieWybrano()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.OdbiorOsobisty
        ];

        wniosek.WniosekP.InnySposobOdbioru = null;

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        p.SposobyUdostepnienia.Validation.IsPass()
            .Should().BeTrue();

        p.SposobyUdostepnienia.Value[0]
            .Validation.IsPass().Should().BeTrue();

        p.InnySposobOdbioru.Validation.IsNone()
            .Should().BeTrue();
    }

    [Test]
    public async Task PowinienOdrzucic_GdySposobyUdostepnieniaJestPusty()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia = [];

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsFail().Should().BeTrue();

        p.SposobyUdostepnienia.Validation.IsFail()
            .Should().BeTrue();

        p.SposobyUdostepnienia.Validation.Code
            .Should().Be(CodeValidation.MissingData);
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWieleSposobyUdostepnieniaSaWybrany()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekP();

        wniosek.WniosekP!.SposobyUdostepnienia =
        [
            WniosekPSposobUdostepnienia.OdbiorOsobisty,
        WniosekPSposobUdostepnienia.WysylkaEmail,
        WniosekPSposobUdostepnienia.InnySposobOdbioru
        ];

        wniosek.WniosekP.EmailDoWysylki = "jan.kowalski@test.pl";
        wniosek.WniosekP.InnySposobOdbioru = "Odbiór przez pełnomocnika";

        var valid = await Validate(wniosek);
        var p = valid.WniosekP.Value!;

        valid.Validation.IsPass().Should().BeTrue();

        p.SposobyUdostepnienia.Validation.IsPass()
            .Should().BeTrue();

        p.SposobyUdostepnienia.Value
            .Should().HaveCount(3);

        p.SposobyUdostepnienia.Value
            .Should().OnlyContain(x => x.Validation.IsPass());

        p.EmailDoWysylki.Validation.IsPass()
            .Should().BeTrue();

        p.InnySposobOdbioru.Validation.IsPass()
            .Should().BeTrue();
    }
}

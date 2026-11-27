using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscWypisZRejestruGruntowBezDanychOsobowychTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [Test]
    public async Task PowinienPrzejsc_GdyKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowa_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + JR");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialek_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryDzialek_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + JR + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + JR + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryDzialekIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + JR + Dzialki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + Dzialki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIAdres_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + Adres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIAdresIJednostkaRejestrowa_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Obreb + Adres + JR");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryDzialek_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaINumeryDzialek_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + JR + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + JR + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryDzialekIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + Dzialki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaINumeryDzialekIKW_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruGruntowBezDanychOsobowych - Adres + JR + Dzialki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdentyfikatorDzialkiBezObrebu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny identyfikator działki bez obrębu");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdentyfikatorDzialkiZgodnyZObrebem_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny ID działki ze zgodnym obrębem");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWielePelnychIdentyfikatorowDzialekBezObrebu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100", "141201_1.0002.101"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Dwa pełne ID działek bez obrębów");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWieleNumerowDzialekIJedenObreb_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100", "101"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Wiele zwykłych numerów działek w jednym obrębie");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyBrakujeDanychIdentyfikujacych_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Brak jakichkolwiek danych identyfikujących");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyBrakujePowiatu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = null,
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Powiat jest obowiązkowy");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyBrakujeGminy_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = null,
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Gmina jest obowiązkowa");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyObrebJestNiepoprawny_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0000",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Niepoprawny identyfikator obrębu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyObrebNalezyDoInnegoPowiatu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "241005_4.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Obręb z innego powiatu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerDzialkiBezObrebuIAdresu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Zwykły numer działki wymaga obrębu albo adresu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleNumerowDzialekBezObrebu_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = ["100", "101"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Wiele zwykłych numerów działek wymaga obrębu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleNumerowDzialekIWieleObrebow_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001, 141201_1.0002",
            NumeryDzialekEwidencyjnych = ["100", "101"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Wiele zwykłych numerów działek nie może wskazywać dwóch obrębów");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdentyfikatorDzialkiNiezgodnyZObrebem_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0002",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID działki z niezgodnym obrębem");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdentyfikatorDzialkiNiezgodnyZGmina_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141202_2",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID działki z niezgodną gminą");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelneIdentyfikatoryDzialekINiekompletneObreby_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["141201_1.0001.100", "141201_1.0002.101"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Niekompletny zestaw obrębów");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWymieszanoNumerDzialkiIPelnyIdentyfikator_DlaWRG_BDO()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntowBezDanychOsobowych];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100", "141201_1.0001.100"],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Mieszanie numeru i pełnego ID działki");
    }
}

using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscWypisZRejestruBudynkowTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [Test]
    public async Task PowinienPrzejsc_GdyKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialek_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekINumeryBudynkow_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + Dzialki + Budynki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowa_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + JR");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaIKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + JR + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdres_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Adres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Adres + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowa_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Adres + JR");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaIKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Adres + JR + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekIKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + Dzialki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekINumeryBudynkowIKW_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZRejestruBudynkow - Obreb + Dzialki + Budynki + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdBudynkuBezDzialkiObrebuIAdresu_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny ID budynku samodzielnie");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdBudynkuZeZgodnymObrebem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny ID budynku i zgodny obręb");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDwaPelneIdBudynkowBezObrebu_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD", "141201_1.0002.124_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Dwa pełne ID budynków bez obrębu");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDwaPelneIdBudynkowZObrebami_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001, 141201_1.0002",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD", "141201_1.0002.124_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Dwa pełne ID budynków z kompletnymi obrębami");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumerBudynkuZAdresem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Zwykły numer budynku i adres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWieleNumerowBudynkowZAdresem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1", "2", "3"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Wiele zwykłych numerów budynków i adres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumerBudynkuZDzialkaIObrebem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Zwykły numer budynku z działką i obrębem");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyBrakujeDanychIdentyfikujacych_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
    public async Task PowinienOdrzucic_GdyBrakujePowiatu_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
    public async Task PowinienOdrzucic_GdyBrakujeGminy_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
    public async Task PowinienOdrzucic_GdyObrebJestNiepoprawny_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
    public async Task PowinienOdrzucic_GdyObrebNalezyDoInnegoPowiatu_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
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
    public async Task PowinienOdrzucic_GdyNumerBudynkuBezAdresuIDzialki_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Numer budynku bez działki i adresu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleBudynkowBezAdresuIDzialki_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1", "2"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Kilka zwykłych numerów budynków bez adresu i działki");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdBudynkuZNiezgodnymObrebem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0002",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID budynku i niezgodny obręb");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdBudynkuZNiezgodnaGmina_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141202_2",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID budynku i niezgodna gmina");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDwaPelneIdBudynkowZJednymObrebem_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD", "141201_1.0002.124_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Brak jednego obrębu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerBudynkuIPelnyIdBudynku_DlaWRB()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruBudynkow];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1", "141201_1.0001.123_BUD"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Mieszanie numeru i ID budynku");
    }
}

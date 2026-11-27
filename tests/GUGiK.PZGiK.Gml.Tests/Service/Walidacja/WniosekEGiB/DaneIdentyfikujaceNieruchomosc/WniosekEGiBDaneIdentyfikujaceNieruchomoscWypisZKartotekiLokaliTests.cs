using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscWypisZKartotekiLokaliTests : WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    [Test]
    public async Task PowinienPrzejsc_GdyKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyJednostkaRejestrowaINumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - JR + Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdres_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaINumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + JR + Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresIJednostkaRejestrowaINumeryDzialekINumeryBudynkowINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + JR + Dzialki + Budynki + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryDzialekINumeryBudynkowINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Dzialki + Budynki + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryBudynkowINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Budynki + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyAdresINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Adres + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryDzialekINumeryBudynkowINumeryLokaliIKW_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = ["KR1P/00012345/6"],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + JR + Dzialki + Budynki + Lokale + KW");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowa_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + JR");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialek_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryDzialek_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + JR + Dzialki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryBudynkow_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "B1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = [],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + JR + Budynki");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebIJednostkaRejestrowaINumeryDzialekINumeryBudynkowINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NrJednostkiRejestrowej = "G1",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + JR + Dzialki + Budynki + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyObrebINumeryDzialekINumeryBudynkowINumeryLokali_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Poprawne dane dla zamawianego materiału: WypisZKartotekiLokali - Obreb + Dzialki + Budynki + Lokale");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdLokaluBezObrebuAdresuIDzialki_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny ID lokalu samodzielnie");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyPelnyIdLokaluZeZgodnymObrebem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Pełny ID lokalu i zgodny obręb (8539)");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDwaPelneIdLokaliBezObrebu_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12", "141201_1.0002.124_BUD.1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Dwa pełne ID lokali bez obrębów");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyDwaPelneIdLokaliZKompletemObrebow_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001, 141201_1.0002",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12", "141201_1.0002.124_BUD.1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Dwa pełne ID lokali z kompletem obrębów");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumerLokaluZAdresem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Zwykły numer lokalu z adresem");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyWieleNumerowLokaliZAdresem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Adres = CreateValidAdres(),
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1", "2", "3"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Wiele zwykłych numerów lokali z adresem");
    }

    [Test]
    public async Task PowinienPrzejsc_GdyNumerLokaluZDzialkaBudynkiemObrebem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsPass().Should().BeTrue("Numer lokalu z działką, budynkiem i obrębem");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyBrakujeDanychIdentyfikujacych_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
    public async Task PowinienOdrzucic_GdyBrakujePowiatu_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
    public async Task PowinienOdrzucic_GdyBrakujeGminy_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
    public async Task PowinienOdrzucic_GdyObrebJestNiepoprawny_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
    public async Task PowinienOdrzucic_GdyObrebNalezyDoInnegoPowiatu_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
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
    public async Task PowinienOdrzucic_GdyNumerLokaluBezAdresuIDzialkiIBudynku_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Numer lokalu bez adresu i powiązania z działką i budynkiem");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerLokaluZDzialkaBezBudynku_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Numer lokalu bez budynku");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerLokaluZBudynkiemBezDzialki_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["1"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Numer lokalu z budynkiem, ale bez działki");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyWieleLokaliBezAdresuIPowiazania_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1", "2"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Kilka zwykłych numerów lokali bez adresu i powiązania");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdLokaluZNiezgodnymObrebem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0002",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID lokalu i niezgodny obręb");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdLokaluZNiezgodnaGmina_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141202_2",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Pełny ID lokalu i niezgodna gmina");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyDwaPelneIdLokaliZJednymObrebem_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12", "141201_1.0002.124_BUD.1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Dwa pełne ID lokali, brak jednego obrębu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyNumerLokaluIPelnyIdLokalu_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = [],
            NumeryLokali = ["1", "141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Mieszanie numeru i ID lokalu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdBudynkuIZwyklyNumerLokalu_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = [],
            NumeryBudynkow = ["141201_1.0001.123_BUD"],
            NumeryLokali = ["1"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Mieszanie pełnego ID budynku ze zwykłym numerem lokalu");
    }

    [Test]
    public async Task PowinienOdrzucic_GdyPelnyIdLokaluIZwyklyNumerDzialki_DlaWKL()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        wniosek.WniosekEGiB!.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZKartotekiLokali];
        wniosek.WniosekEGiB.DaneIdentyfikujaceNieruchomosc = new WniosekEGiBDaneIdentyfikujaceNieruchomosc
        {
            Powiat = "1412",
            Gmina = "141201_1",
            Obreb = "141201_1.0001",
            NumeryDzialekEwidencyjnych = ["100"],
            NumeryBudynkow = [],
            NumeryLokali = ["141201_1.0001.123_BUD.12"],
            NumeryKw = [],
        };

        var wynik = await Validate(wniosek);
        var walidacja = wynik.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
        walidacja.Validation.IsFail().Should().BeTrue("Mieszanie pełnego ID lokalu i zwykłego numeru działki");
    }
}

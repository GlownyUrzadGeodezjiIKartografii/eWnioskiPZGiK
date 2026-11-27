using FluentAssertions;
using GUGiK.PZGiK.Gml.Tests.Service.Validator.Factory;

namespace GUGiK.PZGiK.Gml.Tests;

public abstract class WniosekEGiBDaneIdentyfikujaceNieruchomoscTestBase
{
    protected const string A = "241005_4.0001";
    protected const string B = "241005_5.0002";
    protected const string C = "241005_4.0003";
    protected const string DzialkaA = "241005_4.0001.1670/23";
    protected const string DzialkaB = "241005_5.0002.591/65";
    protected const string DzialkaC = "241005_4.0003.101";

    protected static Wniosek Create(string gmina, string? obreb, params string[] dzialki)
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        var egib = wniosek.WniosekEGiB!;
        egib.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow];
        var dane = egib.DaneIdentyfikujaceNieruchomosc!;
        dane.Powiat = "2410";
        dane.Gmina = gmina;
        dane.Obreb = obreb;
        dane.Adres = null;
        dane.NrJednostkiRejestrowej = null;
        dane.NumeryDzialekEwidencyjnych = [.. dzialki];
        dane.NumeryBudynkow = [];
        dane.NumeryLokali = [];
        dane.NumeryKw = [];
        return wniosek;
    }

    protected static async Task<WniosekEGiBDaneIdentyfikujaceNieruchomoscValid> Validate(
        string gmina, string? obreb, params string[] dzialki)
    {
        var wniosek = Create(gmina, obreb, dzialki);
        var result = await new WniosekValidator().ValidateAsync(wniosek).ConfigureAwait(false);
        return result.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
    }

    protected static Adres CreateValidAdres()
    {
        return new Adres
        {
            Miejscowosc = "Warszawa",
            Ulica = "Testowa",
            NumerBudynku = "1",
            KodPocztowy = "00-001"
        };
    }

    protected static async Task<WniosekValid> Validate(Wniosek wniosek)
    {
        var validator = new WniosekValidator();
        return await validator.ValidateAsync(wniosek).ConfigureAwait(false);
    }

    protected const string ObrebA = "141201_1.0001";
    protected const string ObrebB = "141201_1.0002";
    protected const string IdDzialkiA = "141201_1.0001.100";
    protected const string IdDzialkiB = "141201_1.0002.101";

    protected static Wniosek Create()
    {
        var wniosek = TestWniosekFactory.CreateValidWniosekEGiB();
        var egib = wniosek.WniosekEGiB!;
        egib.PrzedmiotyWniosku = [WniosekEGiBPrzedmiotWniosku.WypisZRejestruGruntow];
        var dane = egib.DaneIdentyfikujaceNieruchomosc!;
        dane.Powiat = "1412";
        dane.Gmina = "141201_1";
        dane.Obreb = null;
        dane.Adres = null;
        dane.NrJednostkiRejestrowej = null;
        dane.NumeryDzialekEwidencyjnych = [];
        dane.NumeryBudynkow = [];
        dane.NumeryLokali = [];
        dane.NumeryKw = [];
        return wniosek;
    }

    protected static async Task<WniosekEGiBDaneIdentyfikujaceNieruchomoscValid> ValidateDane(Wniosek wniosek)
    {
        var result = await new WniosekValidator().ValidateAsync(wniosek).ConfigureAwait(false);
        return result.WniosekEGiB.Value!.DaneIdentyfikujaceNieruchomosc.Value!;
    }
}

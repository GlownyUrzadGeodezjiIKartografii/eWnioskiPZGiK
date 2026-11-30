using FluentAssertions;
using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekPDaneIdentyfikujaceObszarRegulyTests
{
    [Test]
    public void PowinienOdrzucic_GdyP1DaneSaNull()
    {
        var fv = new PropertyValid<WniosekP1DaneIdentyfikujaceObszarValid>();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457DaneSaNull()
    {
        var fv = new PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid>();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5DaneSaNull()
    {
        var fv = new PropertyValid<WniosekP5DaneIdentyfikujaceObszarValid>();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1RodzajNiePodanoIBezObszarIdentyfikatorIstnieje()
    {
        var fv = CreateP1();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        var v = fv.Value!;

        fv.Validation.IsFail().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUkl2000.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUklInnym.Validation.IsFail().Should().BeTrue();
        v.ObszarOkreslonyWektorowoWUkl2000.Validation.IsFail().Should().BeTrue();
        v.ObszarOkreslonyWektorowoWUklInnym.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457RodzajNiePodanoIBezObszarIdentyfikatorIstnieje()
    {
        var fv = CreateP23457();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        var v = fv.Value!;

        fv.Validation.IsFail().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUkl2000.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUklInnym.Validation.IsFail().Should().BeTrue();
        v.ObszarOkreslonyWektorowoWUkl2000.Validation.IsFail().Should().BeTrue();
        v.ObszarOkreslonyWektorowoWUklInnym.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5RodzajNiePodanoIBezObszarIdentyfikatorIstnieje()
    {
        var fv = CreateP5();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        var v = fv.Value!;

        fv.Validation.IsFail().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
    }

    [TestCase("1234")]
    [TestCase("1234561")]
    public void PowinienPrzejsc_GdyP1JpkJestPoprawny(string value)
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [TestCase("12")]
    public void PowinienPrzejsc_GdyP1JpkJestNiePoprawny(string value)
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1JpkNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1JpkMaNiepoprawnyFormat()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP1JpEGiBJestPoprawny()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123456_1.0001" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1JpEGiBNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1JpEGiBMaNiepoprawnyFormat()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP1GodloIstnieje()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.GodloArkuszaMapy;
        v.GodloArkuszaMapy.Value = "M-34-1-A-a-1";

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.GodloArkuszaMapy.Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP1GodloNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.GodloArkuszaMapy;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.GodloArkuszaMapy.Validation.IsFail().Should().BeTrue();
    }

    [TestCase(P1GeometryCase.Wspolrzedne2000)]
    [TestCase(P1GeometryCase.WspolrzedneInnym)]
    [TestCase(P1GeometryCase.Obszar2000)]
    [TestCase(P1GeometryCase.ObszarInnym)]
    public void PowinienOdrzucic_GdyP1GeometriaNiePodanoDlaWybranyRodzaj(P1GeometryCase testCase)
    {
        var fv = CreateP1();
        var v = fv.Value!;
        SetP1GeometryRodzaj(v, testCase);

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        GetP1GeometryValidation(v, testCase).IsFail().Should().BeTrue();
    }

    [TestCase(P1GeometryCase.Wspolrzedne2000)]
    [TestCase(P1GeometryCase.WspolrzedneInnym)]
    [TestCase(P1GeometryCase.Obszar2000)]
    [TestCase(P1GeometryCase.ObszarInnym)]
    public void PowinienOdrzucic_GdyP1GeometriaJestNiepoprawnyDlaWybranyRodzaj(P1GeometryCase testCase)
    {
        var fv = CreateP1();
        var v = fv.Value!;
        SetP1GeometryRodzaj(v, testCase);
        SetP1Geometry(v, testCase, CreateInvalidPolygon());

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        GetP1GeometryValidation(v, testCase).IsFail().Should().BeTrue();
    }

    [TestCase(P1GeometryCase.Wspolrzedne2000)]
    [TestCase(P1GeometryCase.WspolrzedneInnym)]
    [TestCase(P1GeometryCase.Obszar2000)]
    [TestCase(P1GeometryCase.ObszarInnym)]
    public void PowinienPrzejsc_GdyP1GeometriaJestPoprawnyDlaWybranyRodzaj(P1GeometryCase testCase)
    {
        var fv = CreateP1();
        var v = fv.Value!;
        SetP1GeometryRodzaj(v, testCase);
        SetP1Geometry(v, testCase, CreateValidPolygon());

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        GetP1GeometryValidation(v, testCase).IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP1RodzajJestObszarOkreslonyWZalacznikuGraficznym()
    {
        var fv = CreateP1();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuGraficznym;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsPass().Should().BeTrue();
    }

    [TestCase("1234")]
    [TestCase("1234567")]
    public void PowinienPrzejsc_GdyP23457JpkJestPoprawny(string value)
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [TestCase("12")]
    public void PowinienPrzejsc_GdyP23457JpkJestNiePoprawny(string value)
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457JpkNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457JpkMaNiepoprawnyFormat()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP23457JpEGiBJestPoprawny()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123456_1.0001" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457JpEGiBNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP23457JpEGiBMaNiepoprawnyFormat()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [TestCase(P23457GeometryCase.Wspolrzedne2000)]
    [TestCase(P23457GeometryCase.WspolrzedneInnym)]
    [TestCase(P23457GeometryCase.Obszar2000)]
    [TestCase(P23457GeometryCase.ObszarInnym)]
    public void PowinienOdrzucic_GdyP23457GeometriaNiePodanoDlaWybranyRodzaj(P23457GeometryCase testCase)
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        SetP23457GeometryRodzaj(v, testCase);

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        GetP23457GeometryValidation(v, testCase).IsFail().Should().BeTrue();
    }

    [TestCase(P23457GeometryCase.Wspolrzedne2000)]
    [TestCase(P23457GeometryCase.WspolrzedneInnym)]
    [TestCase(P23457GeometryCase.Obszar2000)]
    [TestCase(P23457GeometryCase.ObszarInnym)]
    public void PowinienOdrzucic_GdyP23457GeometriaJestNiepoprawnyDlaWybranyRodzaj(P23457GeometryCase testCase)
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        SetP23457GeometryRodzaj(v, testCase);
        SetP23457Geometry(v, testCase, CreateInvalidPolygon());

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        GetP23457GeometryValidation(v, testCase).IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienRaportTopologyError_GdyP23457MultiPolygonPartsShareEdge()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value =
            WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000;
        v.WspolrzedneWielokataWUkl2000.Value = CreateAdjacentMultiPolygon();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        v.WspolrzedneWielokataWUkl2000.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUkl2000.Validation.Message.Should()
            .Be("Pole WspolrzedneWielokataWUkl2000 zawiera geometrię niepoprawną topologicznie.");
    }

    [Test]
    public void PowinienRaportObszarError_GdyP23457GeometriaMaBezDodatniaObszar()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value =
            WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000;
        v.WspolrzedneWielokataWUkl2000.Value = CreateInvalidPolygon();

        DaneIdentyfikujaceObszarRules.Apply(fv);

        v.WspolrzedneWielokataWUkl2000.Validation.IsFail().Should().BeTrue();
        v.WspolrzedneWielokataWUkl2000.Validation.Message.Should()
            .Be("Pole WspolrzedneWielokataWUkl2000 zawiera geometrię bez dodatniej powierzchni. Powierzchnia musi być większa od 0.");
    }

    [TestCase(P23457GeometryCase.Wspolrzedne2000)]
    [TestCase(P23457GeometryCase.WspolrzedneInnym)]
    [TestCase(P23457GeometryCase.Obszar2000)]
    [TestCase(P23457GeometryCase.ObszarInnym)]
    public void PowinienPrzejsc_GdyP23457GeometriaJestPoprawnyDlaWybranyRodzaj(P23457GeometryCase testCase)
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        SetP23457GeometryRodzaj(v, testCase);
        SetP23457Geometry(v, testCase, CreateValidPolygon());

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        GetP23457GeometryValidation(v, testCase).IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP23457RodzajJestObszarOkreslonyWZalacznikuGraficznym()
    {
        var fv = CreateP23457();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuGraficznym;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.RodzajDanychIdentyfikujacychObszar.Validation.IsPass().Should().BeTrue();
    }

    [TestCase("1234")]
    [TestCase("1234567")]
    public void PowinienPrzejsc_GdyP5JpkJestPoprawny(string value)
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [TestCase("12")]
    public void PowinienPrzejsc_GdyP5JpkJestNiePoprawny(string value)
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = value });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5JpkNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5JpkMaNiepoprawnyFormat()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuTerytKraju.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP5JpEGiBJestPoprawny()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123456_1.0001" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsPass().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsPass().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP5JpEGiBJestNiePoprawny()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123456_1.0001.125/1" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5JpEGiBNiePodanoDlaWybranyRodzaj()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienOdrzucic_GdyP5JpEGiBMaNiepoprawnyFormat()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuDlaCelowEGiB;
        v.JednostkiPodzialuDlaCelowEGiB.Value.Add(new PropertyValid<string> { Value = "123" });

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsFail().Should().BeTrue();
        v.JednostkiPodzialuDlaCelowEGiB.Value[0].Validation.IsFail().Should().BeTrue();
    }

    [Test]
    public void PowinienPrzejsc_GdyP5DodatkoweWyjasnieniaMaWartosc()
    {
        var fv = CreateP5();
        var v = fv.Value!;
        v.RodzajDanychIdentyfikujacychObszar.Value = WniosekP5RodzajDanychIdentyfikujacychObszar.JednostkiPodzialuTerytorialnegoKraju;
        v.JednostkiPodzialuTerytKraju.Value.Add(new PropertyValid<string> { Value = "1201" });
        v.DodatkoweWyjasnienia.Value = "opis";

        DaneIdentyfikujaceObszarRules.Apply(fv);

        fv.Validation.IsPass().Should().BeTrue();
        v.DodatkoweWyjasnienia.Validation.IsPass().Should().BeTrue();
    }

    [TestCase("brak", 1, "Opis", true)]
    [TestCase("brak", 0, "Opis", false)]
    [TestCase("brak", null, "Opis", false)]
    [TestCase("brak", 1, "  ", false)]
    [TestCase("poprawna", 0, null, true)]
    [TestCase("poprawna", -1, "Opis", false)]
    [TestCase("pusta", 1, "Opis", false)]
    [TestCase("niepoprawna", 1, "Opis", false)]
    public void WalidujeZalacznikiDlaObuRodzajowDanychWInnymUkladzie(
        string geometryKind, int? count, string? description, bool expectedPass)
    {
        foreach (var isVector in new[] { false, true })
        {
            var p1 = CreateP1();
            var p2346 = CreateP23457();

            SetP1GeometryRodzaj(p1.Value!, isVector ? P1GeometryCase.ObszarInnym : P1GeometryCase.WspolrzedneInnym);
            SetP23457GeometryRodzaj(p2346.Value!, isVector ? P23457GeometryCase.ObszarInnym : P23457GeometryCase.WspolrzedneInnym);

            foreach (var area in new DaneIdentyfikujaceObszarValid[] { p1.Value!, p2346.Value! })
            {
                var (geometry, attachments, text) = isVector
                    ? (area.ObszarOkreslonyWektorowoWUklInnym, area.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow, area.ObszarOkreslonyWektorowoWUklInnymOpis)
                    : (area.WspolrzedneWielokataWUklInnym, area.WspolrzedneWielokataWUklInnymLiczbaZalacznikow, area.WspolrzedneWielokataWUklInnymOpis);

                geometry.Value = geometryKind switch
                {
                    "poprawna" => CreateValidPolygon(),
                    "pusta" => new GeometryFactory().CreateMultiPolygon(),
                    "niepoprawna" => CreateInvalidPolygon(),
                    _ => null
                };
                attachments.Value = count;
                text.Value = description;
            }

            DaneIdentyfikujaceObszarRules.Apply(p1);
            DaneIdentyfikujaceObszarRules.Apply(p2346);

            p1.Validation.IsPass().Should().Be(expectedPass);
            p2346.Validation.IsPass().Should().Be(expectedPass);
            p1.Validation.IsFail().Should().Be(!expectedPass);
            p2346.Validation.IsFail().Should().Be(!expectedPass);
        }
    }

    private static PropertyValid<WniosekP1DaneIdentyfikujaceObszarValid> CreateP1()
    {
        return new PropertyValid<WniosekP1DaneIdentyfikujaceObszarValid>
        {
            Value = new WniosekP1DaneIdentyfikujaceObszarValid()
        };
    }

    private static PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid> CreateP23457()
    {
        return new PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid>
        {
            Value = new WniosekP2346DaneIdentyfikujaceObszarValid()
        };
    }

    private static PropertyValid<WniosekP5DaneIdentyfikujaceObszarValid> CreateP5()
    {
        return new PropertyValid<WniosekP5DaneIdentyfikujaceObszarValid>
        {
            Value = new WniosekP5DaneIdentyfikujaceObszarValid()
        };
    }

    private static MultiPolygon CreateValidPolygon()
    {
        var geometryFactory = new GeometryFactory(new PrecisionModel(), 2180);
        var coordinates = new[]
        {
            new Coordinate(0, 0),
            new Coordinate(10, 0),
            new Coordinate(10, 10),
            new Coordinate(0, 10),
            new Coordinate(0, 0)
        };

        return geometryFactory.CreateMultiPolygon([
            geometryFactory.CreatePolygon(coordinates)
        ]);
    }

    private static MultiPolygon CreateInvalidPolygon()
    {
        var geometryFactory = new GeometryFactory(new PrecisionModel(), 2180);
        var coordinates = new[]
        {
            new Coordinate(0, 0),
            new Coordinate(0, 0),
            new Coordinate(0, 0),
            new Coordinate(0, 0)
        };

        return geometryFactory.CreateMultiPolygon([
            geometryFactory.CreatePolygon(coordinates)
        ]);
    }

    private static MultiPolygon CreateAdjacentMultiPolygon()
    {
        var geometryFactory = new GeometryFactory(new PrecisionModel(), 2180);

        return geometryFactory.CreateMultiPolygon([
            geometryFactory.CreatePolygon([
                new Coordinate(0, 0),
                new Coordinate(10, 0),
                new Coordinate(10, 10),
                new Coordinate(0, 10),
                new Coordinate(0, 0)
            ]),
            geometryFactory.CreatePolygon([
                new Coordinate(10, 0),
                new Coordinate(20, 0),
                new Coordinate(20, 10),
                new Coordinate(10, 10),
                new Coordinate(10, 0)
            ])
        ]);
    }

    private static void SetP1GeometryRodzaj(WniosekP1DaneIdentyfikujaceObszarValid v, P1GeometryCase testCase)
    {
        v.RodzajDanychIdentyfikujacychObszar.Value = testCase switch
        {
            P1GeometryCase.Wspolrzedne2000 => WniosekP1RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
            P1GeometryCase.WspolrzedneInnym => WniosekP1RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUklInnym,
            P1GeometryCase.Obszar2000 => WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUkl2000,
            P1GeometryCase.ObszarInnym => WniosekP1RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
            _ => throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null)
        };
    }

    private static void SetP1Geometry(WniosekP1DaneIdentyfikujaceObszarValid v, P1GeometryCase testCase, MultiPolygon geometry)
    {
        switch (testCase)
        {
            case P1GeometryCase.Wspolrzedne2000:
                v.WspolrzedneWielokataWUkl2000.Value = geometry;
                break;
            case P1GeometryCase.WspolrzedneInnym:
                v.WspolrzedneWielokataWUklInnym.Value = geometry;
                break;
            case P1GeometryCase.Obszar2000:
                v.ObszarOkreslonyWektorowoWUkl2000.Value = geometry;
                break;
            case P1GeometryCase.ObszarInnym:
                v.ObszarOkreslonyWektorowoWUklInnym.Value = geometry;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null);
        }
    }

    private static StatusValidation GetP1GeometryValidation(WniosekP1DaneIdentyfikujaceObszarValid v, P1GeometryCase testCase)
    {
        return testCase switch
        {
            P1GeometryCase.Wspolrzedne2000 => v.WspolrzedneWielokataWUkl2000.Validation,
            P1GeometryCase.WspolrzedneInnym => v.WspolrzedneWielokataWUklInnym.Validation,
            P1GeometryCase.Obszar2000 => v.ObszarOkreslonyWektorowoWUkl2000.Validation,
            P1GeometryCase.ObszarInnym => v.ObszarOkreslonyWektorowoWUklInnym.Validation,
            _ => throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null)
        };
    }

    private static void SetP23457GeometryRodzaj(WniosekP2346DaneIdentyfikujaceObszarValid v, P23457GeometryCase testCase)
    {
        v.RodzajDanychIdentyfikujacychObszar.Value = testCase switch
        {
            P23457GeometryCase.Wspolrzedne2000 => WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUkl2000,
            P23457GeometryCase.WspolrzedneInnym => WniosekP2346RodzajDanychIdentyfikujacychObszar.WspolrzedneWielokataWUklInnym,
            P23457GeometryCase.Obszar2000 => WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUkl2000,
            P23457GeometryCase.ObszarInnym => WniosekP2346RodzajDanychIdentyfikujacychObszar.ObszarOkreslonyWZalacznikuWektorowymWUklInnym,
            _ => throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null)
        };
    }

    private static void SetP23457Geometry(WniosekP2346DaneIdentyfikujaceObszarValid v, P23457GeometryCase testCase, MultiPolygon geometry)
    {
        switch (testCase)
        {
            case P23457GeometryCase.Wspolrzedne2000:
                v.WspolrzedneWielokataWUkl2000.Value = geometry;
                break;
            case P23457GeometryCase.WspolrzedneInnym:
                v.WspolrzedneWielokataWUklInnym.Value = geometry;
                break;
            case P23457GeometryCase.Obszar2000:
                v.ObszarOkreslonyWektorowoWUkl2000.Value = geometry;
                break;
            case P23457GeometryCase.ObszarInnym:
                v.ObszarOkreslonyWektorowoWUklInnym.Value = geometry;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null);
        }
    }

    private static StatusValidation GetP23457GeometryValidation(WniosekP2346DaneIdentyfikujaceObszarValid v, P23457GeometryCase testCase)
    {
        return testCase switch
        {
            P23457GeometryCase.Wspolrzedne2000 => v.WspolrzedneWielokataWUkl2000.Validation,
            P23457GeometryCase.WspolrzedneInnym => v.WspolrzedneWielokataWUklInnym.Validation,
            P23457GeometryCase.Obszar2000 => v.ObszarOkreslonyWektorowoWUkl2000.Validation,
            P23457GeometryCase.ObszarInnym => v.ObszarOkreslonyWektorowoWUklInnym.Validation,
            _ => throw new ArgumentOutOfRangeException(nameof(testCase), testCase, null)
        };
    }

    public enum P1GeometryCase
    {
        Wspolrzedne2000,
        WspolrzedneInnym,
        Obszar2000,
        ObszarInnym
    }

    public enum P23457GeometryCase
    {
        Wspolrzedne2000,
        WspolrzedneInnym,
        Obszar2000,
        ObszarInnym
    }
}

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class GmlOtherCoordinateSystemValidationTests
{
    private const string ValidPolygon = """
        <gml:Polygon><gml:exterior><gml:LinearRing>
          <gml:posList>0 0 10 0 10 10 0 10 0 0</gml:posList>
        </gml:LinearRing></gml:exterior></gml:Polygon>
        """;

    [Test]
    public async Task WalidujeGeometrieLubZalacznikiPoOdczycieGml(
        [Values("P1", "P2", "P3", "P4", "P6")] string wniosek,
        [Values(false, true)] bool wektorowo,
        [Values("brak", "pustyElement", "pustaGeometria", "niepoprawnaTopologia",
            "bledneWspolrzedne", "uszkodzonyPoligonObokPoprawnego", "poprawna")] string wariant)
    {
        var pole = wektorowo ? "obszarOkreslonyWektorowoWUklInnym" : "wspolrzedneWielokataWUklInnym";
        var model = new WniosekDeserializer().DeserializeFromString(CreateXml(wniosek, pole, wektorowo, wariant)).WniosekP!;
        var validator = new WniosekValidator();

        DaneIdentyfikujaceObszar obszar;
        StatusValidation status;
        switch (wniosek)
        {
            case "P1":
                var p1 = model.WnioskiP1.Single();
                obszar = p1.DaneIdentyfikujaceObszar!;
                status = (await validator.ValidateAsync(p1)).DaneIdentyfikujaceObszar.Validation;
                break;
            case "P2":
                var p2 = model.WnioskiP2.Single();
                obszar = p2.DaneIdentyfikujaceObszar!;
                status = (await validator.ValidateAsync(p2)).DaneIdentyfikujaceObszar.Validation;
                break;
            case "P3":
                var p3 = model.WnioskiP3.Single();
                obszar = p3.DaneIdentyfikujaceObszar!;
                status = (await validator.ValidateAsync(p3)).DaneIdentyfikujaceObszar.Validation;
                break;
            case "P4":
                var p4 = model.WnioskiP4.Single();
                obszar = p4.DaneIdentyfikujaceObszar!;
                status = (await validator.ValidateAsync(p4)).DaneIdentyfikujaceObszar.Validation;
                break;
            case "P6":
                var p6 = model.WnioskiP6.Single();
                obszar = p6.DaneIdentyfikujaceObszar!;
                status = (await validator.ValidateAsync(p6)).DaneIdentyfikujaceObszar.Validation;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(wniosek));
        }

        var geometria = wektorowo ? obszar.ObszarOkreslonyWektorowoWUklInnym : obszar.WspolrzedneWielokataWUklInnym;
        var expectedPass = wariant is "brak" or "poprawna";
        Assert.Multiple(() =>
        {
            Assert.That(geometria is null, Is.EqualTo(wariant == "brak"));
            Assert.That(status.IsPass(), Is.EqualTo(expectedPass));
            Assert.That(status.IsFail(), Is.EqualTo(!expectedPass));
        });
    }

    private static string CreateXml(string wniosek, string pole, bool wektorowo, string wariant)
    {
        var polygon = wariant switch
        {
            "pustaGeometria" => "",
            "niepoprawnaTopologia" => ValidPolygon.Replace("0 0 10 0 10 10 0 10 0 0", "0 0 10 10 0 10 10 0 0 0"),
            "bledneWspolrzedne" => ValidPolygon.Replace("0 10 0 0</", "0 10 0 0 x</"),
            _ => ValidPolygon
        };
        var members = polygon.Length == 0 ? "" : $"<gml:surfaceMember>{polygon}</gml:surfaceMember>";
        if (wariant == "uszkodzonyPoligonObokPoprawnego")
        {
            members += "<gml:surfaceMember><gml:Polygon/></gml:surfaceMember>";
        }

        var geometry = wariant switch
        {
            "brak" => "",
            "pustyElement" => $"<wnp:{pole}/>",
            _ => $"""<wnp:{pole}><gml:MultiSurface srsName="EPSG:2180">{members}</gml:MultiSurface></wnp:{pole}>"""
        };
        var typObszaru = wniosek == "P1" ? "WniosekP1DaneIdentyfikujaceObszar" : "WniosekP2346DaneIdentyfikujaceObszar";
        var rodzaj = wektorowo ? "obszarOkreslonyWZalacznikuWektorowymWUklInnym" : pole;

        return $$"""
            <wnp:Wniosek xmlns:wnp="https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0"
                         xmlns:gml="http://www.opengis.net/gml/3.2">
              <wnp:wniosekP><wnp:WniosekP><wnp:wniosek{{wniosek}}><wnp:Wniosek{{wniosek}}>
                <wnp:daneIdentyfikujaceObszar><wnp:{{typObszaru}}>
                  {{geometry}}
                  <wnp:{{pole}}LiczbaZalacznikow>1</wnp:{{pole}}LiczbaZalacznikow>
                  <wnp:{{pole}}Opis>Opis załącznika</wnp:{{pole}}Opis>
                  <wnp:rodzajDanychIdentyfikujacychObszar>{{rodzaj}}</wnp:rodzajDanychIdentyfikujacychObszar>
                </wnp:{{typObszaru}}></wnp:daneIdentyfikujaceObszar>
              </wnp:Wniosek{{wniosek}}></wnp:wniosek{{wniosek}}></wnp:WniosekP></wnp:wniosekP>
            </wnp:Wniosek>
            """;
    }
}

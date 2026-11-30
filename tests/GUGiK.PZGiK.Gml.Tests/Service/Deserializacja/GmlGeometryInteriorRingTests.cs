using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class GmlGeometryInteriorRingTests
{
    [Test]
    public void SerializacjaIDeserializacja_ZachowujeOtworyIOsobnePoligony()
    {
        var factory = new GeometryFactory(new PrecisionModel(), 2180);
        var first = factory.CreatePolygon(
            Ring(factory, (0, 0), (10, 0), (10, 10), (0, 10), (0, 0)),
            [
                Ring(factory, (1, 1), (1, 3), (3, 3), (3, 1), (1, 1)),
                Ring(factory, (6, 6), (6, 8), (8, 8), (8, 6), (6, 6))
            ]);
        var second = factory.CreatePolygon(
            Ring(factory, (20, 0), (25, 0), (25, 5), (20, 5), (20, 0)));
        var geometry = factory.CreateMultiPolygon([first, second]);
        var original = new Wniosek
        {
            WniosekP = new WniosekP
            {
                WnioskiP1 =
                [
                    new WniosekP1
                    {
                        DaneIdentyfikujaceObszar = new WniosekP1DaneIdentyfikujaceObszar
                        {
                            WspolrzedneWielokataWUklInnym = geometry
                        }
                    }
                ]
            }
        };

        var xml = new WniosekSerializer().SerializeToString(original);
        var result = new WniosekDeserializer().DeserializeFromString(xml);
        var actual = result.WniosekP!.WnioskiP1.Single()
            .DaneIdentyfikujaceObszar!.WspolrzedneWielokataWUklInnym!;

        Assert.Multiple(() =>
        {
            Assert.That(actual.SRID, Is.EqualTo(2180));
            Assert.That(actual.NumGeometries, Is.EqualTo(2));
            Assert.That(((Polygon)actual.GetGeometryN(0)).NumInteriorRings, Is.EqualTo(2));
            Assert.That(actual.Area, Is.EqualTo(117));
            Assert.That(actual.EqualsExact(geometry), Is.True);
        });
    }

    [Test]
    public void Deserializacja_OdczytujeOtworZOsobnychElementowPos()
    {
        const string interior = """
            <gml:interior><gml:LinearRing>
              <gml:pos>1 1</gml:pos><gml:pos>1 3</gml:pos>
              <gml:pos>3 3</gml:pos><gml:pos>3 1</gml:pos><gml:pos>1 1</gml:pos>
            </gml:LinearRing></gml:interior>
            """;

        var result = new WniosekDeserializer().DeserializeFromString(CreateXml(interior));
        var geometry = result.WniosekP!.WnioskiP1.Single()
            .DaneIdentyfikujaceObszar!.WspolrzedneWielokataWUklInnym!;

        Assert.Multiple(() =>
        {
            Assert.That(((Polygon)geometry.GetGeometryN(0)).NumInteriorRings, Is.EqualTo(1));
            Assert.That(geometry.Area, Is.EqualTo(96));
        });
    }

    [Test]
    public void Deserializacja_NiePomijaNieprawidlowegoOtworu()
    {
        const string interior = """
            <gml:interior><gml:LinearRing><gml:posList>1 1 2 2</gml:posList></gml:LinearRing></gml:interior>
            """;

        var result = new WniosekDeserializer().DeserializeFromString(CreateXml(interior));
        var geometry = result.WniosekP!.WnioskiP1.Single()
            .DaneIdentyfikujaceObszar!.WspolrzedneWielokataWUklInnym;

        Assert.That(geometry, Is.Not.Null);
        Assert.That(geometry!.IsEmpty, Is.True);
    }

    private static LinearRing Ring(GeometryFactory factory, params (double X, double Y)[] points) =>
        factory.CreateLinearRing(points.Select(p => new Coordinate(p.X, p.Y)).ToArray());

    private static string CreateXml(string interior) => $$"""
        <wnp:Wniosek xmlns:wnp="https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0"
                     xmlns:gml="http://www.opengis.net/gml/3.2">
          <wnp:wniosekP><wnp:WniosekP><wnp:wniosekP1><wnp:WniosekP1>
            <wnp:daneIdentyfikujaceObszar><wnp:WniosekP1DaneIdentyfikujaceObszar>
              <wnp:wspolrzedneWielokataWUklInnym><gml:MultiSurface srsName="EPSG:2180">
                <gml:surfaceMember><gml:Polygon>
                  <gml:exterior><gml:LinearRing><gml:posList>0 0 10 0 10 10 0 10 0 0</gml:posList></gml:LinearRing></gml:exterior>
                  {{interior}}
                </gml:Polygon></gml:surfaceMember>
              </gml:MultiSurface></wnp:wspolrzedneWielokataWUklInnym>
            </wnp:WniosekP1DaneIdentyfikujaceObszar></wnp:daneIdentyfikujaceObszar>
          </wnp:WniosekP1></wnp:wniosekP1></wnp:WniosekP></wnp:wniosekP>
        </wnp:Wniosek>
        """;
}

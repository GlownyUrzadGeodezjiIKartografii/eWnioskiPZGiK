namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class GmlBoolDeserializacjaTests
{
    [TestCase("1", "0", true, false)]
    [TestCase("0", "1", false, true)]
    [TestCase("true", "false", true, false)]
    [TestCase(" FALSE ", " TRUE ", false, true)]
    public void DeserializacjaIZapis_ZachowujaWartosciLogiczne(
        string odbiorOsobisty, string wskazanyAdres, bool oczekiwanyOdbior, bool oczekiwanyAdres)
    {
        var xml = $$"""
            <wnp:Wniosek xmlns:wnp="https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0">
              <wnp:wniosekP><wnp:WniosekP>
                <wnp:nosnikWnioskodawcyOdbiorOsobisty>{{odbiorOsobisty}}</wnp:nosnikWnioskodawcyOdbiorOsobisty>
                <wnp:nosnikWnioskodawcyWskazanyAdres>{{wskazanyAdres}}</wnp:nosnikWnioskodawcyWskazanyAdres>
              </wnp:WniosekP></wnp:wniosekP>
            </wnp:Wniosek>
            """;
        var deserializer = new WniosekDeserializer();

        var result = deserializer.DeserializeFromString(xml);
        var roundTrip = deserializer.DeserializeFromString(new WniosekSerializer().SerializeToString(result));

        Assert.Multiple(() =>
        {
            Assert.That(result.WniosekP!.NosnikWnioskodawcyOdbiorOsobisty, Is.EqualTo(oczekiwanyOdbior));
            Assert.That(result.WniosekP!.NosnikWnioskodawcyWskazanyAdres, Is.EqualTo(oczekiwanyAdres));
            Assert.That(roundTrip.WniosekP!.NosnikWnioskodawcyOdbiorOsobisty, Is.EqualTo(oczekiwanyOdbior));
            Assert.That(roundTrip.WniosekP!.NosnikWnioskodawcyWskazanyAdres, Is.EqualTo(oczekiwanyAdres));
        });
    }

    [Test]
    public void Deserializacja_NiePrzypisujeNieprawidlowejWartosciLogicznej()
    {
        const string xml = """
            <Wniosek><wniosekP><WniosekP>
              <nosnikWnioskodawcyOdbiorOsobisty>2</nosnikWnioskodawcyOdbiorOsobisty>
            </WniosekP></wniosekP></Wniosek>
            """;

        var result = new WniosekDeserializer().DeserializeFromString(xml);

        Assert.That(result.WniosekP!.NosnikWnioskodawcyOdbiorOsobisty, Is.Null);
    }
}

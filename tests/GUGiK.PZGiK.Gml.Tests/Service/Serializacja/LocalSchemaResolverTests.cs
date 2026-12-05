using System.Xml;
using NUnit.Framework;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class LocalSchemaResolverTests
{
    private const string Prefix = "Schemas.External/";

    [Test]
    public void WszystkieSchematySaOsadzoneIDostepne()
    {
        var resolver = new LocalSchemaResolver();

        var resources = typeof(LocalSchemaResolver).Assembly
            .GetManifestResourceNames()
            .Select(name => name.Replace('\\', '/'))
            .Where(name => name.StartsWith(
                Prefix, StringComparison.Ordinal))
            .ToArray();

        Assert.That(resources, Has.Length.EqualTo(56));

        foreach (var resource in resources)
        {
            var uri = new Uri(
                "https://" + resource[Prefix.Length..]);

            using var stream = (Stream)resolver.GetEntity(
                uri, null, typeof(Stream));

            Assert.That(stream.Length, Is.GreaterThan(0),
                resource);
        }
    }

    [TestCase("http")]
    [TestCase("https")]
    public void ObslugujeSchematGml(string scheme)
    {
        var resolver = new LocalSchemaResolver();

        var uri = new Uri(
            $"{scheme}://schemas.opengis.net/gml/3.2.1/gml.xsd");

        using var stream = (Stream)resolver.GetEntity(
            uri, null, typeof(Stream));

        Assert.That(stream.Length, Is.GreaterThan(0));
    }

    [Test]
    public void RozwiazujeWzglednyAdresSchematu()
    {
        var resolver = new LocalSchemaResolver();

        var baseUri = new Uri(
            "http://schemas.opengis.net/gml/3.2.1/gml.xsd");

        var uri = resolver.ResolveUri(
            baseUri, "dynamicFeature.xsd");

        Assert.That(uri.AbsoluteUri, Is.EqualTo(
            "http://schemas.opengis.net/gml/3.2.1/dynamicFeature.xsd"));

        using var stream = (Stream)resolver.GetEntity(
            uri, null, typeof(Stream));

        Assert.That(stream.Length, Is.GreaterThan(0));
    }

    [TestCase("https://example.com/schema.xsd")]
    [TestCase("https://schemas.opengis.net/missing.xsd")]
    [TestCase("file:///C:/schema.xsd")]
    [TestCase("ftp://schemas.opengis.net/gml.xsd")]
    [TestCase("relative.xsd")]
    [TestCase("https://schemas.opengis.net:444/gml/3.2.1/gml.xsd")]
    [TestCase("https://user@schemas.opengis.net/gml/3.2.1/gml.xsd")]
    [TestCase("https://schemas.opengis.net/gml/3.2.1/gml.xsd?query")]
    [TestCase("https://schemas.opengis.net/gml/3.2.1/gml.xsd#fragment")]
    public void OdrzucaNiedostepneLubNiedozwoloneAdresy(
        string address)
    {
        var resolver = new LocalSchemaResolver();

        Assert.Throws<XmlException>(() =>
            resolver.GetEntity(
                new Uri(address, UriKind.RelativeOrAbsolute), null, typeof(Stream)));
    }

    [Test]
    public void OdrzucaNieobslugiwanyTypZasobu()
    {
        var resolver = new LocalSchemaResolver();

        Assert.Throws<XmlException>(() =>
            resolver.GetEntity(
                new Uri("https://schemas.opengis.net/gml/3.2.1/gml.xsd"),
                null,
                typeof(string)));
    }
}

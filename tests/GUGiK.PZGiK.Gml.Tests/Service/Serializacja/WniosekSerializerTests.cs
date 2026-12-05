using System.Text;
using System.Xml;
using System.Xml.Schema;
using FluentAssertions;
using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekSerializacjaTests
{
    private string _dataDir = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "Files");
    }

    private string PathOf(string fileName)
    {
        var path = Path.Combine(_dataDir, fileName);

        if (!File.Exists(path))
        {
            Assert.Fail($"Brak pliku testowego: {path}.");
        }

        return path;
    }

    private static Wniosek LoadFromFile(string path)
    {
        var deserializer = new WniosekDeserializer();
        var result = deserializer.DeserializeFromFile(path);

        result.Should().NotBeNull();

        return result;
    }

    [Test]
    public void PowinienZachowacDaneWnioskuP123456IEGiB_GdySerializujeDoTekstu()
    {
        var original = LoadFromFile(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var sut = new WniosekSerializer();
        var xml = sut.SerializeToString(original);

        xml.Should().NotBeNullOrWhiteSpace();

        var roundTrip = new WniosekDeserializer()
            .DeserializeFromString(xml);

        roundTrip.Should().NotBeNull();
        roundTrip.WniosekP.Should().NotBeNull();
        roundTrip.WniosekEGiB.Should().NotBeNull();

        WniosekComparerAndAssertions.AssertExampleP123456(roundTrip);
    }

    [Test]
    public void PowinienPominacUidWnioskuPIEGiB_GdySerializujeDoTekstu()
    {
        const long wniosekPUid = 4_294_967_297L;
        const long wniosekEGiBUid = 4_294_967_298L;

        var original = new Wniosek
        {
            WniosekP = new WniosekP
            {
                Uid = wniosekPUid
            },
            WniosekEGiB = new WniosekEGiB
            {
                Uid = wniosekEGiBUid
            }
        };

        var xml = new WniosekSerializer().SerializeToString(original);

        var document = new XmlDocument();
        document.LoadXml(xml);

        var uidNodes = document.SelectNodes(
            "//*[translate(local-name(), 'UID', 'uid') = 'uid']" +
            " | //@*[translate(local-name(), 'UID', 'uid') = 'uid']");

        uidNodes.Should().NotBeNull();
        uidNodes!.Count.Should().Be(
            0,
            "Uid jest polem technicznym i nie należy do schematu GML");

        xml.Should().NotContain(wniosekPUid.ToString());
        xml.Should().NotContain(wniosekEGiBUid.ToString());
    }

    [Test]
    public async Task PowinienZapisacPlikIZachowacDane_GdySerializujeAsynchronicznie()
    {
        var original = LoadFromFile(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var sut = new WniosekSerializer();

        var outPath = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            $"wniosek_out_{Guid.NewGuid():N}.gml");

        try
        {
            await sut.SerializeToFileAsync(outPath, original);

            File.Exists(outPath).Should().BeTrue();

            var roundTrip = new WniosekDeserializer()
                .DeserializeFromFile(outPath);

            WniosekComparerAndAssertions.AssertExampleP123456(roundTrip);
        }
        finally
        {
            if (File.Exists(outPath))
            {
                File.Delete(outPath);
            }
        }
    }

    [Test]
    public void PowinienZglosicBlad_GdySerializujePustyWniosekDoTekstu()
    {
        var sut = new WniosekSerializer();

        Action act = () => sut.SerializeToString(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienZglosicBlad_GdySerializujePustyWniosekDoPliku()
    {
        var sut = new WniosekSerializer();

        Action act = () => sut.SerializeToFile("x.gml", null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienZglosicBlad_GdySerializujePustyWniosekDoStrumienia()
    {
        var sut = new WniosekSerializer();

        using var ms = new MemoryStream();

        Action act = () => sut.SerializeToStream(ms, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienUtworzycGmlZgodnyZXsd_GdySerializujeWniosekP123456IEGiB()
    {
        var obj = new WniosekDeserializer().DeserializeFromFile(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var xml = new WniosekSerializer().SerializeToString(obj);

        AssertGmlZgodnyZXsd(xml);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void PowinienZachowacZalacznikiIOpisyInnegoUkladuWP1IP2346(bool zGeometria)
    {
        var original = LoadFromFile(PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));
        var p1 = original.WniosekP!.WnioskiP1[0].DaneIdentyfikujaceObszar!;
        var p2346 = original.WniosekP.WnioskiP6[0].DaneIdentyfikujaceObszar!;

        var factory = new GeometryFactory(new PrecisionModel(), 2180);
        var geometry = zGeometria
            ? factory.CreateMultiPolygon([factory.CreatePolygon(
                [new Coordinate(0, 0), new Coordinate(10, 0), new Coordinate(0, 10), new Coordinate(0, 0)])])
            : null;

        p1.WspolrzedneWielokataWUklInnym = geometry;
        p1.WspolrzedneWielokataWUklInnymLiczbaZalacznikow = 1;
        p1.WspolrzedneWielokataWUklInnymOpis = " Współrzędne P1 & załącznik ";
        p1.ObszarOkreslonyWektorowoWUklInnym = geometry;
        p1.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow = 2;
        p1.ObszarOkreslonyWektorowoWUklInnymOpis = "Obszar P1";

        p2346.WspolrzedneWielokataWUklInnym = geometry;
        p2346.WspolrzedneWielokataWUklInnymLiczbaZalacznikow = 3;
        p2346.WspolrzedneWielokataWUklInnymOpis = "Współrzędne P6";
        p2346.ObszarOkreslonyWektorowoWUklInnym = geometry;
        p2346.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow = 4;
        p2346.ObszarOkreslonyWektorowoWUklInnymOpis = "Obszar P6 <opis>";

        var xml = new WniosekSerializer().SerializeToString(original);
        var roundTrip = new WniosekDeserializer().DeserializeFromString(xml);

        AssertGmlZgodnyZXsd(xml);
        WniosekGmlAssertions.AssertSerializedObjectRoundTripsEveryProperty(original, roundTrip);
    }

    [Test]
    public void PowinienOdrzucicNiekompletnyAdresPodczasWalidacjiXsd()
    {
        var errors = WalidujGmlZXsd($"<Adres xmlns=\"{WnpNamespace.Wnp}\" />");

        Assert.That(errors, Is.Not.Empty);
    }

    [Test]
    public void PowinienOdrzucicDtdPodczasWalidacjiXsd()
    {
        var xml = $"<!DOCTYPE Adres><Adres xmlns=\"{WnpNamespace.Wnp}\" />";

        Assert.Throws<XmlException>(() => WalidujGmlZXsd(xml));
    }

    private static void AssertGmlZgodnyZXsd(string xml)
    {
        var errors = WalidujGmlZXsd(xml);
        errors.Should().BeEmpty(string.Join(Environment.NewLine, errors));
    }

    private static List<string> WalidujGmlZXsd(string xml)
    {
        using var schemaStream = typeof(WniosekSerializacjaTests).Assembly
            .GetManifestResourceStream("wniosek_epzgik_powiatowy_1.0.xsd")
            ?? throw new InvalidOperationException("Brak schematu wniosek_epzgik_powiatowy_1.0.xsd w zasobach testów.");
        using var schemaReader = XmlReader.Create(schemaStream, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });
        var resolver = new LocalSchemaResolver();

        var schemas = new XmlSchemaSet
        {
            XmlResolver = resolver
        };

        schemas.ValidationEventHandler += (_, e) =>
        {
            throw new XmlSchemaException(
                $"XSD {e.Severity}: {e.Message}",
                e.Exception);
        };

        schemas.Add(
            WnpNamespace.Wnp,
            schemaReader);

        schemas.Compile();

        var errors = new List<string>();

        var settings = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            Schemas = schemas,
            XmlResolver = null,
            DtdProcessing = DtdProcessing.Prohibit
        };

        settings.ValidationFlags |=
            XmlSchemaValidationFlags.ReportValidationWarnings;

        settings.ValidationEventHandler += (_, e) =>
            errors.Add(e.Message);

        using var sr = new StringReader(xml);
        using var xr = XmlReader.Create(sr, settings);

        while (xr.Read())
        {
        }

        return errors;
    }

    private static readonly string[] FullCoverageGmlFiles =
    {
        "wniosek-EGiB-interes-1.gml",
        "wniosek-EGiB-interes-2.gml",
        "wniosek-EGiB-interes-3.gml",
        "wniosek-EGiB-interes-4.gml",
        "wniosek-EGiB-interes-5.gml",
        "wniosek-EGiB-interes-6.gml",
        "wniosek-EGiB-wszystkie-pola.gml",
        "wniosek-P-wspolne-wszystkie-pola.gml",
        "wniosek-P1-wszystkie-pola-i-obszary.gml",
        "wniosek-P2-wszystkie-pola-interesy-obiekty.gml",
        "wniosek-P3-wszystkie-pola-klasy.gml",
        "wniosek-P4-wszystkie-pola-zbiory.gml",
        "wniosek-P5-wszystkie-pola-interesy.gml",
        "wniosek-P6-wszystkie-pola.gml"
    };

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public void PowinienZachowacWszystkieWlasciwosciIWartosciGml_GdySerializujeDoTekstu(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = File.ReadAllText(path, Encoding.UTF8);

        var original = LoadFromFile(path);

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            original);

        var sut = new WniosekSerializer();
        var serializedGml = sut.SerializeToString(original);

        serializedGml.Should().NotBeNullOrWhiteSpace();

        var roundTrip = new WniosekDeserializer()
            .DeserializeFromString(serializedGml);

        roundTrip.Should().NotBeNull();

        WniosekGmlAssertions.AssertSerializedObjectRoundTripsEveryProperty(
            original,
            roundTrip);

        WniosekGmlAssertions.AssertSerializedGmlContainsExactlyTheSameData(
            sourceGml,
            serializedGml);

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            serializedGml,
            roundTrip);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public void PowinienZachowacWszystkieWlasciwosci_GdySerializujeDoStrumienia(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = File.ReadAllText(path, Encoding.UTF8);

        var original = LoadFromFile(path);

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            original);

        var sut = new WniosekSerializer();

        using var stream = new MemoryStream();
        sut.SerializeToStream(stream, original);

        stream.Position = 0;

        var roundTrip = new WniosekDeserializer()
            .DeserializeFromStream(stream);

        roundTrip.Should().NotBeNull();

        WniosekGmlAssertions.AssertSerializedObjectRoundTripsEveryProperty(
            original,
            roundTrip);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public async Task PowinienZachowacWszystkieWlasciwosciIWartosciGml_GdySerializujeAsynchronicznieDoPliku(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = File.ReadAllText(path, Encoding.UTF8);

        var original = LoadFromFile(path);

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            original);

        var sut = new WniosekSerializer();

        var outPath = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid():N}.gml");

        try
        {
            await sut.SerializeToFileAsync(outPath, original);

            File.Exists(outPath).Should().BeTrue();

            var roundTrip = new WniosekDeserializer()
                .DeserializeFromFile(outPath);

            roundTrip.Should().NotBeNull();

            WniosekGmlAssertions.AssertSerializedObjectRoundTripsEveryProperty(
                original,
                roundTrip);

            var serializedGml = File.ReadAllText(
                outPath,
                Encoding.UTF8);

            WniosekGmlAssertions.AssertSerializedGmlContainsExactlyTheSameData(
                sourceGml,
                serializedGml);
        }
        finally
        {
            if (File.Exists(outPath))
            {
                File.Delete(outPath);
            }
        }
    }

    private static readonly string[] EGiBSposobyOdbioruSerializationFiles =
    {
        "wniosek-EGiB-sposobyOdbioru-pass-1-odbiorOsobisty.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-2-wysylkaNaAdresWnioskodawcy.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-3-wysylkaNaAdresInny.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-4-innySposobOdbioru.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-5-eDoreczenie.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml"
    };

    [TestCaseSource(nameof(EGiBSposobyOdbioruSerializationFiles))]
    public void PowinienZachowacSposobyOdbioruEGiB_GdySerializujeDoTekstu(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = File.ReadAllText(path, Encoding.UTF8);

        var original = LoadFromFile(path);

        original.WniosekEGiB.Should().NotBeNull();
        original.WniosekEGiB!.SposobyOdbioru.Should().NotBeEmpty();

        var sut = new WniosekSerializer();

        var serializedGml = sut.SerializeToString(original);

        serializedGml.Should().NotBeNullOrWhiteSpace();

        var roundTrip = new WniosekDeserializer()
            .DeserializeFromString(serializedGml);

        roundTrip.Should().NotBeNull();
        roundTrip.WniosekEGiB.Should().NotBeNull();

        roundTrip.WniosekEGiB!.SposobyOdbioru
            .Should()
            .Equal(original.WniosekEGiB.SposobyOdbioru);

        WniosekGmlAssertions.AssertSerializedObjectRoundTripsEveryProperty(
            original,
            roundTrip);

        WniosekGmlAssertions.AssertSerializedGmlContainsExactlyTheSameData(
            sourceGml,
            serializedGml);
    }

    [Test]
    public void PowinienZachowacWszystkieSposobyOdbioruEGiB_GdySerializujeWniosekZWielomaSposobamiOdbioru()
    {
        var original = LoadFromFile(
            PathOf("wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml"));

        var xml = new WniosekSerializer()
            .SerializeToString(original);

        var roundTrip = new WniosekDeserializer()
            .DeserializeFromString(xml);

        roundTrip.WniosekEGiB.Should().NotBeNull();

        roundTrip.WniosekEGiB!.SposobyOdbioru
            .Should()
            .Equal(original.WniosekEGiB!.SposobyOdbioru);

        roundTrip.WniosekEGiB.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.OdbiorOsobisty);

        roundTrip.WniosekEGiB.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.WysylkaNaAdresWnioskodawcy);

        roundTrip.WniosekEGiB.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.WysylkaNaAdresInny);

        roundTrip.WniosekEGiB.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.InnySposobOdbioru);

        roundTrip.WniosekEGiB.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.EDoreczenie);
    }
}

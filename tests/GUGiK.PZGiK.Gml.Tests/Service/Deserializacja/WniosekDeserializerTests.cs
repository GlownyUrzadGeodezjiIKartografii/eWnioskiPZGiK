using System.Text;
using FluentAssertions;

namespace GUGiK.PZGiK.Gml.Tests;

[TestFixture]
public sealed class WniosekDeserializacjaTests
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
            Assert.Fail($"Brak pliku testowego: {path}.");

        return path;
    }

    private static string ReadAllTextUtf8(string path) => File.ReadAllText(path, Encoding.UTF8);

    [Test]
    public void PowinienOdczytacWniosekP123456IEGiB_GdyZrodlemJestPlik()
    {
        var sut = new WniosekDeserializer();

        var result = sut.DeserializeFromFile(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        result.Should().NotBeNull();
        result.WniosekP.Should().NotBeNull();
        result.WniosekEGiB.Should().NotBeNull();

        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public void PowinienOdczytacWniosekP123456IEGiB_GdyZrodlemJestStrumien()
    {
        var sut = new WniosekDeserializer();

        using var fs = File.OpenRead(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var result = sut.DeserializeFromStream(fs);

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public void PowinienOdczytacWniosekP123456IEGiB_GdyZrodlemJestTekst()
    {
        var sut = new WniosekDeserializer();

        var xml = ReadAllTextUtf8(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var result = sut.DeserializeFromString(xml);

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public async Task PowinienOdczytacWniosekP123456IEGiB_GdyPlikJestOdczytywanyAsynchronicznie()
    {
        var sut = new WniosekDeserializer();

        var result = await sut.DeserializeFromFileAsync(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public async Task PowinienOdczytacWniosekP123456IEGiB_GdyStrumienJestOdczytywanyAsynchronicznie()
    {
        var sut = new WniosekDeserializer();

        await using var fs = File.OpenRead(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var result = await sut.DeserializeFromStreamAsync(fs);

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public void PowinienZglosicBlad_GdyTekstJestNull()
    {
        var sut = new WniosekDeserializer();

        Action act = () => sut.DeserializeFromString(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienZglosicBlad_GdySciezkaPlikuJestPusta()
    {
        var sut = new WniosekDeserializer();

        Action act = () => sut.DeserializeFromFile("");

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienZglosicBlad_GdyStrumienJestNull()
    {
        var sut = new WniosekDeserializer();

        Action act = () => sut.DeserializeFromStream(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void PowinienZglosicBlad_GdyElementGlownyNieJestWnioskiem()
    {
        var sut = new WniosekDeserializer();

        const string xml = "<root><x>1</x></root>";

        Action act = () => sut.DeserializeFromString(xml);

        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*Brak elementu root: Wniosek*");
    }

    [Test]
    public void PowinienOdczytacWniosek_GdyZmienionoPrefiksPrzestrzeniNazw()
    {
        var sut = new WniosekDeserializer();

        var original = ReadAllTextUtf8(
            PathOf("przykladowy-wniosek-P-P123456-EGiB.gml"));

        var modified = original
            .Replace("xmlns:wnp=", "xmlns:abc=", StringComparison.Ordinal)
            .Replace("wnp:", "abc:", StringComparison.Ordinal);

        var result = sut.DeserializeFromString(modified);

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP123456(result);
    }

    [Test]
    public async Task PowinienOdczytacWniosekP1_GdyPlikJestOdczytywanyAsynchronicznie()
    {
        var sut = new WniosekDeserializer();

        var result = await sut.DeserializeFromFileAsync(
            PathOf("przykladowy-wniosek-P1.gml"));

        result.Should().NotBeNull();
        WniosekComparerAndAssertions.AssertExampleP1(result);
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
    public void PowinienZachowacWszystkieWartosciGml_GdyZrodlemJestPlik(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = ReadAllTextUtf8(path);

        var sut = new WniosekDeserializer();
        var result = sut.DeserializeFromFile(path);

        result.Should().NotBeNull();
        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public void PowinienZachowacWszystkieWartosciGml_GdyZrodlemJestTekst(string fileName)
    {
        var sourceGml = ReadAllTextUtf8(PathOf(fileName));

        var sut = new WniosekDeserializer();
        var result = sut.DeserializeFromString(sourceGml);

        result.Should().NotBeNull();

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public void PowinienZachowacWszystkieWartosciGml_GdyZrodlemJestStrumien(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = ReadAllTextUtf8(path);

        var sut = new WniosekDeserializer();

        using var stream = File.OpenRead(path);
        var result = sut.DeserializeFromStream(stream);

        result.Should().NotBeNull();

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public async Task PowinienZachowacWszystkieWartosciGml_GdyPlikJestOdczytywanyAsynchronicznie(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = ReadAllTextUtf8(path);

        var sut = new WniosekDeserializer();
        var result = await sut.DeserializeFromFileAsync(path);

        result.Should().NotBeNull();

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    [TestCaseSource(nameof(FullCoverageGmlFiles))]
    public async Task PowinienZachowacWszystkieWartosciGml_GdyStrumienJestOdczytywanyAsynchronicznie(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = ReadAllTextUtf8(path);

        var sut = new WniosekDeserializer();

        await using var stream = File.OpenRead(path);
        var result = await sut.DeserializeFromStreamAsync(stream);

        result.Should().NotBeNull();

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    private static readonly string[] EGiBSposobyOdbioruPassGmlFiles =
    {
        "wniosek-EGiB-sposobyOdbioru-pass-1-odbiorOsobisty.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-2-wysylkaNaAdresWnioskodawcy.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-3-wysylkaNaAdresInny.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-4-innySposobOdbioru.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-5-eDoreczenie.gml",
        "wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml"
    };

    [TestCaseSource(nameof(EGiBSposobyOdbioruPassGmlFiles))]
    public void PowinienOdczytacSposobyOdbioruEGiB_GdyZrodlemJestPlik(string fileName)
    {
        var path = PathOf(fileName);
        var sourceGml = ReadAllTextUtf8(path);

        var sut = new WniosekDeserializer();

        var result = sut.DeserializeFromFile(path);

        result.Should().NotBeNull();
        result.WniosekEGiB.Should().NotBeNull();
        result.WniosekEGiB!.SposobyOdbioru.Should().NotBeEmpty();

        WniosekGmlAssertions.AssertDeserializedObjectContainsEveryValueFromGml(
            sourceGml,
            result);
    }

    [Test]
    public void PowinienOdczytacWszystkieSposobyOdbioruEGiB_GdyGmlZawieraRozneSposoby()
    {
        var sut = new WniosekDeserializer();

        var result = sut.DeserializeFromFile(
            PathOf("wniosek-EGiB-sposobyOdbioru-pass-6-miks.gml"));

        var egib = result.WniosekEGiB;

        egib.Should().NotBeNull();

        egib!.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.OdbiorOsobisty);

        egib.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.WysylkaNaAdresWnioskodawcy);

        egib.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.WysylkaNaAdresInny);

        egib.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.InnySposobOdbioru);

        egib.SposobyOdbioru.Should().Contain(
            WniosekEGiBSposobOdbioru.EDoreczenie);
    }

}

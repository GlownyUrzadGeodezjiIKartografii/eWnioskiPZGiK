using System.Xml.Linq;
using FluentAssertions;

namespace GUGiK.PZGiK.Gml.Tests;

/// <summary>
/// Asercje pełnego pokrycia danych:
///
/// DESERIALIZACJA:
/// GML -> C# -> ponowna serializacja -> porównanie całego drzewa XML.
/// Jeżeli deserializer zgubi lub zmieni pole, serializer nie odtworzy
/// identycznego GML i test wskaże ścieżkę błędnego elementu.
///
/// SERIALIZACJA:
/// C# -> GML -> C# -> BeEquivalentTo całego grafu obiektu.
/// Sprawdzana jest każda publiczna właściwość oraz każdy element kolekcji.
///
/// Dodatkowo porównywany jest cały GML przed i po serializacji.
/// </summary>
internal static class WniosekGmlAssertions
{
    private static readonly XNamespace Xsi =
        "http://www.w3.org/2001/XMLSchema-instance";

    public static void AssertDeserializedObjectContainsEveryValueFromGml(
        string sourceGml,
        Wniosek actual)
    {
        actual.Should().NotBeNull();

        var serializedFromActual =
            new WniosekSerializer().SerializeToString(actual);

        serializedFromActual.Should().NotBeNullOrWhiteSpace();

        AssertXmlEquivalent(
            expectedXml: sourceGml,
            actualXml: serializedFromActual,
            because:
                "każde pole z wejściowego GML powinno mieć identyczną wartość " +
                "w obiekcie C# po deserializacji");
    }

    public static void AssertSerializedObjectRoundTripsEveryProperty(
        Wniosek beforeSerialization,
        Wniosek afterDeserialization)
    {
        beforeSerialization.Should().NotBeNull();
        afterDeserialization.Should().NotBeNull();

        // FluentAssertions schodzi rekurencyjnie po całym grafie obiektu.
        // WithStrictOrdering wymusza również identyczną kolejność kolekcji.
        //
        // Nie używamy RespectingRuntimeTypes(), ponieważ nie jest dostępne
        // w używanej wersji FluentAssertions i nie jest tu potrzebne.
        afterDeserialization.Should().BeEquivalentTo(
            beforeSerialization,
            options => options
                .WithStrictOrdering(),
            "serializacja i ponowna deserializacja nie mogą zmienić " +
            "żadnej publicznej właściwości C# ani kolejności kolekcji");
    }

    public static void AssertSerializedGmlContainsExactlyTheSameData(
        string sourceGml,
        string serializedGml)
    {
        AssertXmlEquivalent(
            expectedXml: sourceGml,
            actualXml: serializedGml,
            because:
                "serializator powinien zapisać wszystkie elementy i wartości " +
                "pochodzące z wejściowego GML");
    }

    private static void AssertXmlEquivalent(
        string expectedXml,
        string actualXml,
        string because)
    {
        var expected = XDocument.Parse(
            expectedXml,
            LoadOptions.PreserveWhitespace);

        var actual = XDocument.Parse(
            actualXml,
            LoadOptions.PreserveWhitespace);

        expected.Root.Should().NotBeNull();
        actual.Root.Should().NotBeNull();

        AssertElement(
            expected.Root!,
            actual.Root!,
            "/",
            because);
    }

    private static void AssertElement(
        XElement expected,
        XElement actual,
        string path,
        string because)
    {
        var currentPath = path + expected.Name.LocalName;

        actual.Name.Should().Be(
            expected.Name,
            $"{because}; niezgodna nazwa elementu pod {currentPath}");

        var expectedAttributes = GetComparableAttributes(expected);
        var actualAttributes = GetComparableAttributes(actual);

        actualAttributes.Should().BeEquivalentTo(
            expectedAttributes,
            options => options.WithStrictOrdering(),
            $"{because}; niezgodne atrybuty pod {currentPath}");

        var expectedChildren = expected.Elements().ToList();
        var actualChildren = actual.Elements().ToList();

        // Diagnostyka różnic w liczbie elementów.
        var expectedNames = expectedChildren
            .Select(x => x.Name.LocalName)
            .ToList();

        var actualNames = actualChildren
            .Select(x => x.Name.LocalName)
            .ToList();

        var missing = expectedNames
            .GroupBy(x => x)
            .SelectMany(group =>
            {
                var actualCount = actualNames.Count(x => x == group.Key);
                return group.Skip(actualCount);
            })
            .ToList();

        var extra = actualNames
            .GroupBy(x => x)
            .SelectMany(group =>
            {
                var expectedCount = expectedNames.Count(x => x == group.Key);
                return group.Skip(expectedCount);
            })
            .ToList();

        actualChildren.Count.Should().Be(
            expectedChildren.Count,
            $"{because}; inna liczba pól/elementów pod {currentPath}. " +
            $"Brakujące: [{string.Join(", ", missing)}]. " +
            $"Nadmiarowe: [{string.Join(", ", extra)}].");

        if (expectedChildren.Count == 0)
        {
            AssertLeafValue(
                expected,
                actual,
                currentPath,
                because);

            return;
        }

        for (var i = 0; i < expectedChildren.Count; i++)
        {
            AssertElement(
                expectedChildren[i],
                actualChildren[i],
                currentPath + $"[{i}]/",
                because);
        }
    }

    private static List<string> GetComparableAttributes(
        XElement element)
    {
        return element
            .Attributes()
            .Where(a => !a.IsNamespaceDeclaration)
            // schemaLocation jest metadanym dokumentu, a nie polem modelu.
            .Where(a => a.Name != Xsi + "schemaLocation")
            .Select(
                a =>
                    $"{{{a.Name.NamespaceName}}}" +
                    $"{a.Name.LocalName}=" +
                    $"{NormalizeLeafValue(a.Value)}")
            .OrderBy(
                x => x,
                StringComparer.Ordinal)
            .ToList();
    }

    private static string NormalizeLeafValue(
        string value)
    {
        return value
            .Replace(
                "\r\n",
                "\n",
                StringComparison.Ordinal)
            .Trim();
    }

    private static void AssertLeafValue(
        XElement expected,
        XElement actual,
        string currentPath,
        string because)
    {
        var expectedValue = NormalizeLeafValue(expected.Value);
        var actualValue = NormalizeLeafValue(actual.Value);

        // Elementy GML zawierające współrzędne.
        // Format tekstowy liczb może się zmienić podczas round-trip,
        // np. 5522372.90 -> 5522372.9, ale wartość jest identyczna.
        if (IsCoordinateElement(expected))
        {
            AssertCoordinateValues(
                expectedValue,
                actualValue,
                currentPath,
                because);

            return;
        }

        actualValue.Should().Be(
            expectedValue,
            $"{because}; błędna wartość pola {currentPath}");
    }

    private static bool IsCoordinateElement(XElement element)
    {
        return element.Name.LocalName is
            "posList" or
            "pos" or
            "coordinates";
    }

    private static void AssertCoordinateValues(
        string expected,
        string actual,
        string currentPath,
        string because)
    {
        var expectedNumbers = ParseNumbers(expected);
        var actualNumbers = ParseNumbers(actual);

        actualNumbers.Count.Should().Be(
            expectedNumbers.Count,
            $"{because}; inna liczba współrzędnych w {currentPath}");

        for (var i = 0; i < expectedNumbers.Count; i++)
        {
            actualNumbers[i].Should().BeApproximately(
                expectedNumbers[i],
                0.0000001,
                $"{because}; błędna współrzędna nr {i} w {currentPath}");
        }
    }

    private static List<double> ParseNumbers(string value)
    {
        return value
            .Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries)
            .Select(x => double.Parse(
                x,
                System.Globalization.CultureInfo.InvariantCulture))
            .ToList();
    }
}

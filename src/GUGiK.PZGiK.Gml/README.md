# Biblioteka GUGiK.PZGiK.Gml – BETA

Projekt C# (`net9.0`), zależności: Autofac 9.0.0 i NetTopologySuite 2.6.0. [Dokumentacja główna](../../README.md).

## API

| Klasa | Przeznaczenie |
|---|---|
| `WniosekDeserializer` | Odczyt z pliku, strumienia lub tekstu XML |
| `WniosekSerializer` | Zapis do pliku, strumienia lub tekstu XML |
| `WniosekSerializerSettings` | Kodowanie, prefiksy, deklaracja XML, schemaLocation i formatowanie |
| `WniosekValidator` | Walidacja modelu głównego oraz modeli EGiB, P i P1–P6 |
| `WniosekValid`, `PropertyValid<T>` | Wyniki walidacji modelu i poszczególnych pól |

## Przykład odczytu, walidacji i zapisu

```csharp
using GUGiK.PZGiK.Gml;

var reader = new WniosekDeserializer();
var model = reader.DeserializeFromFile("wniosek.gml");
var result = await new WniosekValidator().ValidateAsync(model);

Console.WriteLine(result.Validation.Status);
Console.WriteLine(result.WniosekP.Validation.Status);
Console.WriteLine(result.WniosekEGiB.Validation.Status);

if (result.Validation.IsPass())
{
    var writer = new WniosekSerializer();
    await writer.SerializeToFileAsync("wniosek-kopia.gml", model);
}
```

Przykład demonstruje API, a nie pełną procedurę akceptacji wniosku. Statusy obejmują `None`, `Pass`, `Fail` i `Warning`. Należy analizować również wyniki pól zagnieżdżonych; status zbiorczy nie gwarantuje braku ostrzeżeń ani pełnego pokrycia reguł.

## Strumienie i tekst

```csharp
using GUGiK.PZGiK.Gml;

using var input = File.OpenRead("wniosek.gml");
var model = new WniosekDeserializer().DeserializeFromStream(input);
var xml = new WniosekSerializer().SerializeToString(model);
```

Dostępne są także metody `DeserializeFromString`, `DeserializeFromFileAsync`, `DeserializeFromStreamAsync`, `DeserializeFromStringAsync`, `SerializeToStream` oraz odpowiedniki asynchroniczne serializacji. Metody asynchroniczne deserializatora opakowują obecnie operacje synchroniczne w `Task.FromResult`.

## Konfiguracja zapisu

```csharp
using System.Text;
using GUGiK.PZGiK.Gml;

var settings = new WniosekSerializerSettings
{
    Encoding = new UTF8Encoding(false),
    Indent = true,
    OmitXmlDeclaration = false
};
var serializer = new WniosekSerializer(settings);
```

Domyślne `SchemaLocation` wskazuje przestrzeń aplikacyjną 1.0 i plik `wniosek_epzgik_powiatowy_1.0.xsd`. Wskazanie to nie uruchamia walidacji XSD.

## Organizacja kodu

| Katalog | Zawartość |
|---|---|
| `Model`, `Enum` | Modele danych i wartości słownikowe |
| `ModelValid` | Modele i statusy walidacji |
| `Service/Deserializer`, `Service/Query` | Odczyt i mapowanie XML |
| `Service/Serializer`, `Service/Command` | Zapis XML/GML |
| `Service/Validator` | Reguły walidacji |
| `Core` | Mechanizmy obsługi komunikatów i zależności |
| `Attribute`, `Namespace`, `Extension`, `Sample` | Metadane GML, przestrzenie nazw, rozszerzenia i pomocnicze przykłady geometrii |

API i implementacja mogą ulec zmianie przed wydaniem stabilnym.

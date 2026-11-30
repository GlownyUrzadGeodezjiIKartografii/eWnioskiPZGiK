# Instrukcja integracji systemów powiatowych – BETA

## Zalecany przebieg

1. Odebrać dokument GML i zachować jego oryginalną postać wraz z metadanymi przesyłki.
2. Sprawdzić rozmiar pliku, poprawność XML, element główny `Wniosek` i przestrzeń nazw aplikacyjną.
3. Zweryfikować dokument względem właściwego wydania XSD, korzystając z zaufanych lokalnych schematów i ich zależności. Nie pobierać automatycznie dowolnych adresów wskazanych przez dokument wejściowy.
4. Zdeserializować GML do modelu `Wniosek` lub odpowiednika w technologii systemu odbiorcy.
5. Wykonać walidację modelu i reguły lokalne, w tym właściwość adresata oraz możliwość powiązania wskazanych obiektów z danymi powiatu.
6. Zmapować dane wnioskodawcy, adresata, przedmiot i zakres wniosku, obszar oraz sposób udostępnienia na model systemu powiatowego.
7. Zapisać sprawę w sposób transakcyjny, zabezpieczyć przed ponownym importem tej samej przesyłki i zachować wynik kontroli. Przypadki niejednoznaczne skierować do obsługi ręcznej.

## Format

Element główny: `Wniosek`. Przestrzeń aplikacyjna: `https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0`. GML: `http://www.opengis.net/gml/3.2`. Domyślne prefiksy to `wnp` i `gml`; przy własnym parserze należy identyfikować elementy po URI przestrzeni nazw i nazwie lokalnej, nie po samym prefiksie.

Model `Wniosek` udostępnia `WewnetrznyId`, `WniosekP` i `WniosekEGiB`. Model P zawiera kolekcje `WnioskiP1`–`WnioskiP6`. Nie należy zakładać, że każda kolekcja zawiera dokładnie jeden element. Krotności i wymagania należy sprawdzać w XSD i regułach właściwych dla wydania.

## Identyfikacja obszaru

W P1, P2, P3, P4 i P6 geometria obszaru jest reprezentowana przez `MultiPolygon` z NetTopologySuite i zapisywana jako `gml:MultiSurface`. Przed importem sprawdź układ odniesienia, kolejność osi i właściwość organu. Biblioteka nie transformuje współrzędnych automatycznie.

| Właściwość C# | Element XML | Typ C# | Typ XSD | Krotność |
|---|---|---|---|---|
| `WspolrzedneWielokataWUklInnymLiczbaZalacznikow` | `wnp:wspolrzedneWielokataWUklInnymLiczbaZalacznikow` | `int?` | `xs:nonNegativeInteger` | `0..1` |
| `WspolrzedneWielokataWUklInnymOpis` | `wnp:wspolrzedneWielokataWUklInnymOpis` | `string?` | `xs:string` | `0..1` |
| `ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow` | `wnp:obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow` | `int?` | `xs:nonNegativeInteger` | `0..1` |
| `ObszarOkreslonyWektorowoWUklInnymOpis` | `wnp:obszarOkreslonyWektorowoWUklInnymOpis` | `string?` | `xs:string` | `0..1` |

Walidator modelu stosuje parę pól odpowiadającą wybranemu `rodzajDanychIdentyfikujacychObszar`. Dla `wspolrzedneWielokataWUklInnym` jest to para dotycząca współrzędnych wielokąta, a dla `obszarOkreslonyWZalacznikuWektorowymWUklInnym` para dotycząca obszaru wektorowego.

- Jeśli odpowiadający element geometrii pominięto, liczba załączników musi być większa od zera, a opis musi zawierać co najmniej jeden znak inny niż biały. Biblioteka nie sprawdza faktycznej obecności ani zawartości plików załączników.
- Jeśli element geometrii przekazano, geometria musi być niepusta, poprawna topologicznie i mieć dodatnią powierzchnię. Błędna geometria powoduje błąd również przy poprawnych metadanych załączników. Przy poprawnej geometrii metadane są opcjonalne, a podana liczba musi być nieujemna.
- Wybrane warianty geometryczne w układzie 2000 wymagają poprawnej geometrii. P5 identyfikuje obszar przez jednostki podziału terytorialnego kraju lub jednostki podziału do celów EGiB, zależnie od wybranego rodzaju.

### Przykłady integracyjne

Poniższe fragmenty umieść wewnątrz typu danych obszaru właściwego dla wniosku. Zakładają zadeklarowane prefiksy `wnp` i `gml`. Wyniki dotyczą walidacji danych obszaru.

**Poprawna geometria w innym układzie.** Walidacja przechodzi bez metadanych załączników.

```xml
<wnp:wspolrzedneWielokataWUklInnym>
  <gml:MultiSurface gml:id="obszar-1" srsName="urn:ogc:def:crs:EPSG::2180">
    <gml:surfaceMember>
      <gml:Polygon gml:id="wielokat-1">
        <gml:exterior>
          <gml:LinearRing>
            <gml:posList>500000 500000 500010 500000 500010 500010 500000 500010 500000 500000</gml:posList>
          </gml:LinearRing>
        </gml:exterior>
      </gml:Polygon>
    </gml:surfaceMember>
  </gml:MultiSurface>
</wnp:wspolrzedneWielokataWUklInnym>
<wnp:rodzajDanychIdentyfikujacychObszar>wspolrzedneWielokataWUklInnym</wnp:rodzajDanychIdentyfikujacychObszar>
```

**Pominięta geometria i opisany załącznik.** Walidacja przechodzi dla wariantu obszaru wektorowego w innym układzie.

```xml
<wnp:obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow>1</wnp:obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow>
<wnp:obszarOkreslonyWektorowoWUklInnymOpis>Granica obszaru w układzie PL-1992</wnp:obszarOkreslonyWektorowoWUklInnymOpis>
<wnp:rodzajDanychIdentyfikujacychObszar>obszarOkreslonyWZalacznikuWektorowymWUklInnym</wnp:rodzajDanychIdentyfikujacychObszar>
```

**Pusta geometria mimo opisania załącznika.** Dodanie poniższego elementu przed liczbą załączników w drugim przykładzie powoduje błąd walidacji modelu. Błąd wystąpi także przy wielokącie samoprzecinającym się.

```xml
<wnp:obszarOkreslonyWektorowoWUklInnym>
  <gml:MultiSurface gml:id="pusty-obszar" srsName="urn:ogc:def:crs:EPSG::2180" />
</wnp:obszarOkreslonyWektorowoWUklInnym>
```

## Identyfikatory

Identyfikatory działek, budynków, lokali i jednostek podziału należy traktować jako tekst. Zachować ich oryginalną postać, w tym zera wiodące i oznaczenia historyczne. Reguły identyfikatorów mogą ewoluować w wersjach BETA; poprawność składni nie dowodzi istnienia obiektu w EGiB.

## Obsługa błędów i bezpieczeństwo

Odróżniać błędy XML, niezgodność XSD, błędy deserializacji, wyniki walidacji modelu oraz błędy lokalnych reguł biznesowych. Nie uznawać samego sukcesu deserializacji za podstawę automatycznego przyjęcia wniosku. Zachować dokument źródłowy; ponowna serializacja nie musi odtwarzać go bajt w bajt. Nie zastępować nią podpisanego dokumentu.

Stosować limity rozmiaru i zasobów, ograniczać dostęp do danych osobowych oraz nie publikować rzeczywistych wniosków w zgłoszeniach GitHub. Deserializer zabrania DTD, ale korzysta z `XmlDocument` i dla przewijalnych strumieni może buforować dane; limity wejścia powinien zapewnić również system odbiorcy.

## Minimalny zakres testów integracyjnych

- Wniosek EGiB, P oraz każdy wariant P1–P6; wiele pozycji jednego rodzaju.
- Pola opcjonalne, brak wymaganych danych, niepoprawne wartości słownikowe i identyfikatory.
- Polskie znaki, kodowanie XML, różne prefiksy przestrzeni nazw, uszkodzony XML i nieobsługiwana wersja schematu.
- Geometrie wieloczęściowe, układy odniesienia, niepoprawne geometrie.
- Powtórny odbiór przesyłki, nieudany zapis, kontrola kompletności mapowania i ręczna obsługa wyjątków.

Wersja BETA służy przygotowaniu i testowaniu integracji. Decyzję o uruchomieniu produkcyjnym należy poprzedzić weryfikacją konkretnego wydania i testami systemu odbiorcy.

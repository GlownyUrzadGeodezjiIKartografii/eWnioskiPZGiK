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

## Geometria i identyfikatory

Modele obszaru wykorzystują `MultiPolygon` z NetTopologySuite, w tym pola dotyczące układu 2000 oraz innych układów. Przed importem należy zweryfikować układ odniesienia, kolejność osi, poprawność geometrii i zgodność z obszarem właściwości organu. Nie zakładać automatycznej transformacji współrzędnych.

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

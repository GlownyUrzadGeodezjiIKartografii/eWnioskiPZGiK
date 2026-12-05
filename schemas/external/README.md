# Zewnętrzne schematy XML (XSD)

Katalog zawiera lokalne kopie schematów zewnętrznych
wykorzystywanych podczas walidacji schematu aplikacyjnego
elektronicznych wniosków PZGiK dla poziomu powiatowego.

## Pochodzenie schematów

| Schemat | Źródło | Liczba plików |
| --- | --- | ---: |
| GML | https://schemas.opengis.net/gml/3.2.1/ | 28 |
| ISO/TS 19139 | https://schemas.opengis.net/iso/19139/20070417/ | 26 |
| XLink | https://www.w3.org/1999/xlink.xsd | 1 |
| XML | https://www.w3.org/2001/xml.xsd | 1 |
| Razem | | 56 |

Schematy pobrano 4 grudnia 2026 r.

Główny schemat GML dostępny w katalogu 3.2.1
deklaruje wersję 3.2.2.

## Przygotowanie lokalnych kopii

Z katalogu głównego repozytorium uruchom:

```bash
pwsh -NoProfile -File ./schemas/external/Download-Schemas.ps1
pwsh -NoProfile -File ./schemas/external/Download-Schemas.ps1 -VerifyOnly
```

Na Windows można użyć `powershell.exe`. Pierwsze polecenie pobiera brakujące lub uszkodzone pliki przez HTTPS z hostów wskazanych w manifeście. Skrypt odrzuca przekierowania i porównuje SHA-256 przed umieszczeniem nowej kopii pod docelową nazwą. Drugie polecenie sprawdza lokalne pliki bez dostępu do sieci i zgłasza błąd, gdy kopia jest niedostępna lub jej suma się różni.

Kompilacja projektu testowego weryfikuje liczbę plików XSD i uruchamia skrypt z `-VerifyOnly`. Katalogi hostów z pobranymi plikami są ignorowane przez Git. Biblioteka i jej pakiet NuGet nie wymagają tych kopii.

## Integralność

Pliki XSD zachowano w postaci pobranej ze źródeł,
bez modyfikowania ich zawartości.

Plik SHA256SUMS.txt zawiera sumy kontrolne SHA-256
wszystkich 56 schematów.

Konfiguracja .gitattributes zabezpiecza pliki XSD
przed automatyczną konwersją zakończeń linii przez Git.

## Walidacja lokalna

Schematy są osadzane jako zasoby projektu testowego
GUGiK.PZGiK.Gml.Tests.

LocalSchemaResolver umożliwia rozwiązywanie odwołań
do schematów bez nawiązywania połączeń internetowych.

Brak wymaganego schematu powoduje zgłoszenie błędu.
Ostrzeżenia i błędy kompilacji XSD powodują
niepowodzenie testu.

Plik catalog.xml zawiera mapowania przeznaczone
dla narzędzi obsługujących standard OASIS XML Catalog.

Oryginalne przestrzenie nazw oraz adresy schemaLocation
pozostają bez zmian.

## Licencje

Schematy zewnętrzne nie są objęte licencjami MIT
ani CC BY 4.0 nadawanymi przez GUGiK.

Zachowują oryginalne prawa autorskie oraz właściwe
dla nich warunki licencyjne.

- OGC: https://www.ogc.org/about/policies/
- ISO: https://schemas.isotc211.org/
- W3C: https://www.w3.org/copyright/

Zakres licencji materiałów opracowanych przez GUGiK
określa główny plik LICENSE repozytorium.

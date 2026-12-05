# eWnioski PZGiK – GUGiK.PZGiK.Gml

**Biblioteka referencyjna do generowania, odczytu i walidacji elektronicznych wniosków o udostępnienie materiałów państwowego zasobu geodezyjnego i kartograficznego w formacie GML.**

![Version](https://img.shields.io/badge/version-1.0.0--beta.1-orange)
![Status](https://img.shields.io/badge/status-BETA-orange)
![Licencja kodu i testów](https://img.shields.io/badge/kod%20i%20testy-MIT-green)
![.NET](https://img.shields.io/badge/.NET-11.0-512BD4)
![Language](https://img.shields.io/badge/language-C%23-blue)

## Informacje o projekcie

| Parametr | Informacja |
|---|---|
| Projekt | eWnioski PZGiK |
| Biblioteka | GUGiK.PZGiK.Gml |
| Techniczna wersja biblioteki (`AssemblyVersion` i `FileVersion`) | 1.0.0.0 |
| Oznaczenie wydania BETA | 1.0.0-beta.1 |
| Status | BETA – wersja rozwojowa |
| Wersja schematu aplikacyjnego XSD | 1.0 |
| Wersja modelu UML | 1.0 |
| Wydawca | Główny Urząd Geodezji i Kartografii |
| Autor biblioteki | Szymon Szczerba |
| Język programowania | C# |
| Platforma | .NET 11.0 |
| Format wymiany danych | GML |
| Licencje | MIT (kod i testy), CC BY 4.0 (własny XSD, UML i dokumentacja) |
| Rok publikacji | 2026 |

> **UWAGA – WERSJA BETA**
>
> Projekt znajduje się w fazie rozwoju. Biblioteka, schemat aplikacyjny XSD, model UML oraz reguły walidacji mogą podlegać zmianom.
>
> Celem wcześniejszego udostępnienia projektu jest umożliwienie producentom oprogramowania oraz organom prowadzącym państwowy zasób geodezyjny i kartograficzny rozpoczęcia prac integracyjnych przed udostępnieniem docelowej wersji aplikacji eWnioski PZGiK.
>
> Na etapie BETA nie gwarantuje się pełnej kompatybilności pomiędzy kolejnymi wydaniami.

## 1. Cel projektu

Główny Urząd Geodezji i Kartografii udostępnia bibliotekę `GUGiK.PZGiK.Gml` wraz ze schematem aplikacyjnym XSD, modelem UML, kodem źródłowym oraz testami jednostkowymi w celu umożliwienia współpracy z aplikacją **eWnioski PZGiK**, służącą do elektronicznego składania wniosków o udostępnienie materiałów państwowego zasobu geodezyjnego i kartograficznego.

Celem projektu jest zapewnienie jednolitego sposobu wymiany danych pomiędzy aplikacją eWnioski PZGiK a systemami informatycznymi wykorzystywanymi przez wnioskodawców oraz organy prowadzące państwowy zasób geodezyjny i kartograficzny.

Udostępnienie projektu ma wspierać:

- standaryzację elektronicznej wymiany danych;
- interoperacyjność systemów informatycznych;
- automatyzację przygotowywania i obsługi wniosków;
- ograniczenie konieczności ręcznego wprowadzania danych;
- zapewnienie spójności mechanizmów walidacji;
- rozwój niezależnych rozwiązań informatycznych, w tym oprogramowania komercyjnego.

## 2. Odbiorcy projektu

### 2.1. Producenci oprogramowania komercyjnego

Udostępnione materiały umożliwiają producentom oprogramowania geodezyjnego oraz innych systemów informatycznych przygotowanie własnych rozwiązań pozwalających na:

- przygotowywanie danych wniosków bezpośrednio w oprogramowaniu zewnętrznym;
- generowanie plików GML zgodnych z udostępnionym schematem aplikacyjnym;
- walidację danych przed złożeniem wniosku;
- przygotowanie plików GML, które następnie będą mogły zostać zaimportowane do aplikacji eWnioski PZGiK;
- usprawnienie procesu przygotowywania i składania wniosków przez użytkowników oprogramowania.

Wnioski przygotowane w systemach komercyjnych będą mogły zostać podpisane i złożone elektronicznie za pośrednictwem aplikacji eWnioski PZGiK.

### 2.2. Starostwa powiatowe i miasta na prawach powiatu

Udostępnione materiały umożliwiają przygotowanie systemów informatycznych wykorzystywanych przez organy prowadzące powiatowy zasób geodezyjny i kartograficzny do:

- odbioru wniosków zawierających dane w formacie GML;
- odczytu i walidacji danych zawartych we wnioskach;
- importowania danych do systemów dziedzinowych;
- automatycznego przetwarzania danych;
- usprawnienia procesu obsługi wniosków.

### 2.3. Programiści i integratorzy systemów informatycznych

Kod źródłowy biblioteki, schemat aplikacyjny XSD, model UML oraz testy jednostkowe mogą stanowić podstawę do opracowania własnych mechanizmów generowania, odczytu, walidacji i przetwarzania wniosków w formacie GML.

## 3. Implementacja referencyjna i niezależność technologiczna

Biblioteka `GUGiK.PZGiK.Gml` została opracowana w języku C# na platformie .NET i stanowi implementację referencyjną mechanizmów serializacji, deserializacji oraz walidacji danych wniosków w formacie GML.

**Korzystanie z udostępnionej biblioteki .NET nie jest wymagane do zapewnienia współpracy z aplikacją eWnioski PZGiK.**

Udostępniony kod źródłowy może być wykorzystywany jako podstawa do tworzenia własnych implementacji w dowolnym języku programowania i środowisku technologicznym, w szczególności Java, Python, C++, JavaScript, TypeScript lub PHP.

Dopuszcza się zarówno bezpośrednie wykorzystanie biblioteki, jak i samodzielne opracowanie jej odpowiednika w innej technologii, w tym przeniesienie zaimplementowanych reguł walidacji.

Poszczególne elementy projektu pełnią następujące funkcje:

| Element | Przeznaczenie |
|---|---|
| Schemat aplikacyjny XSD | Definicja struktury i typów danych dokumentów GML |
| Model UML | Opis modelu informacyjnego, klas, atrybutów i relacji |
| Biblioteka .NET | Implementacja referencyjna mechanizmów przetwarzania danych |
| Kod źródłowy | Podstawa do tworzenia własnych implementacji |
| Testy jednostkowe | Przypadki testowe wspierające weryfikację poprawności implementacji |
| Dokumentacja | Informacje wspierające proces integracji |

Celem udostępnienia projektu jest zapewnienie interoperacyjności systemów informatycznych niezależnie od zastosowanych technologii, języków programowania oraz producentów oprogramowania.

## 4. Proces składania i obsługi wniosków

Docelowy proces wymiany danych przedstawiono na poniższym diagramie.

```mermaid
flowchart TD
    A[Oprogramowanie zewnętrzne lub komercyjne]
    B[Przygotowanie danych wniosku]
    C[Generowanie i walidacja pliku GML]
    D[Aplikacja eWnioski PZGiK]
    E[Import i weryfikacja danych wniosku]
    F[Podpisanie i złożenie wniosku]
    G[e-Doręczenia]
    H[Właściwy organ]
    I[System informatyczny organu]
    J[Odczyt, walidacja i przetwarzanie danych]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
    G --> H
    H --> I
    I --> J
```

Biblioteka referencyjna może być wykorzystywana zarówno na etapie przygotowywania wniosków przez oprogramowanie zewnętrzne, jak i na etapie ich odbioru oraz przetwarzania przez systemy informatyczne właściwych organów.

## 5. Zakres funkcjonalny biblioteki

Biblioteka obejmuje w szczególności:

- reprezentację modelu danych wniosków;
- serializację danych do formatu GML;
- deserializację dokumentów GML;
- walidację danych zawartych we wnioskach;
- weryfikację reguł biznesowych;
- walidację identyfikatorów;
- obsługę danych przestrzennych;
- mechanizmy wspierające weryfikację poprawności danych.

Biblioteka obsługuje wnioski EGiB i P oraz warianty P1–P6. Dla P1, P2, P3, P4 i P6 w wybranych wariantach innego układu współrzędnych geometrię można pominąć po podaniu liczby i opisu załączników. P5 ma odrębne zasady identyfikacji obszaru. Szczegóły i przykłady zawiera [instrukcja integracji](docs/INTEGRACJA.md#identyfikacja-obszaru).

## 6. Zawartość repozytorium

| Katalog lub plik | Opis |
|---|---|
| [src/](src/) | Kod źródłowy biblioteki |
| [tests/](tests/) | Testy jednostkowe |
| [schemas/](schemas/) | Schematy aplikacyjne XSD |
| [docs/](docs/) | Dokumentacja projektu i model UML |
| [README.md](README.md) | Informacje ogólne o projekcie |
| [CHANGELOG.md](CHANGELOG.md) | Historia zmian |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Zasady zgłaszania uwag i propozycji zmian |
| [SECURITY.md](SECURITY.md) | Zasady zgłaszania podatności |
| [LICENSE](LICENSE) | Zakres MIT, CC BY 4.0 i licencji materiałów zewnętrznych |

## 7. Schemat aplikacyjny XSD

Aktualna wersja schematu aplikacyjnego: **1.0**.

[**Pobierz schemat aplikacyjny XSD**](schemas/wniosek_epzgik_powiatowy_1.0.xsd)

Schemat aplikacyjny określa strukturę dokumentów GML, typy danych, elementy obowiązkowe i opcjonalne oraz zależności pomiędzy elementami dokumentu.

Schemat może być wykorzystywany niezależnie od biblioteki .NET, w szczególności do generowania klas modelu danych oraz walidacji strukturalnej dokumentów GML w innych środowiskach programistycznych.

Zgodność dokumentu GML ze schematem XSD nie oznacza automatycznie spełnienia wszystkich reguł biznesowych i walidacyjnych zaimplementowanych w bibliotece.

## 8. Model UML

Aktualna wersja modelu UML: **1.0**.

[**Pobierz model UML w pełnej rozdzielczości**](docs/wniosek_epzgik_powiatowy_1.0_UML.png)

Model UML przedstawia strukturę informacyjną wniosków, klasy, atrybuty, typy danych oraz relacje pomiędzy elementami modelu.

Stanowi materiał wspierający zrozumienie struktury danych oraz opracowywanie własnych implementacji.

## 9. Wymagania techniczne

Do kompilacji biblioteki referencyjnej oraz uruchomienia testów wymagane są:

- .NET SDK 11.0;
- Git;
- PowerShell (Windows PowerShell 5.1 lub PowerShell 7 na Windows, PowerShell 7 na Linux i macOS);
- dostęp do pakietów NuGet wymaganych przez projekt.

Biblioteka wykorzystuje następujące podstawowe zależności:

| Pakiet | Wersja |
|---|---|
| Autofac | 9.0.0 |
| NetTopologySuite | 2.6.0 |

Wymagania te dotyczą wyłącznie udostępnionej implementacji referencyjnej. Własne implementacje mogą być tworzone w dowolnym środowisku technologicznym.

## 10. Pobranie i kompilacja

### Pobranie repozytorium

```bash
git clone https://github.com/GlownyUrzadGeodezjiIKartografii/eWnioskiPZGiK.git
cd eWnioskiPZGiK
```

### Przywrócenie zależności

```bash
dotnet restore
```

### Przygotowanie schematów zewnętrznych

Przed kompilacją rozwiązania lub uruchomieniem testów pobierz 56 schematów XSD z katalogu głównego repozytorium.

```bash
pwsh -NoProfile -File ./schemas/external/Download-Schemas.ps1
```

Na Windows można użyć `powershell.exe` zamiast `pwsh`. Przełącznik `-VerifyOnly` sprawdza kompletność i integralność lokalnych kopii bez pobierania. Testy walidacji XSD korzystają z lokalnych zasobów osadzonych w zestawie testów. Szczegóły opisano w [instrukcji schematów zewnętrznych](schemas/external/README.md).

### Kompilacja rozwiązania

```bash
dotnet build -c Release
```

Samą bibliotekę można zbudować poleceniem `dotnet build src/GUGiK.PZGiK.Gml/GUGiK.PZGiK.Gml.csproj -c Release`.

### Uruchomienie testów jednostkowych

```bash
dotnet test -c Release
```

### Utworzenie lokalnego pakietu NuGet

```bash
dotnet pack src/GUGiK.PZGiK.Gml/GUGiK.PZGiK.Gml.csproj -c Release
```

## 11. Testy jednostkowe

Repozytorium zawiera zestaw testów jednostkowych wspierających weryfikację poprawności działania biblioteki, w tym zaimplementowanych reguł walidacji danych.

Testy jednostkowe są integralną częścią implementacji referencyjnej i mogą być wykorzystywane jako materiał pomocniczy podczas opracowywania własnych rozwiązań w innych językach programowania.

Udostępnione przypadki testowe umożliwiają zapoznanie się z oczekiwanym zachowaniem mechanizmów walidacyjnych zarówno dla danych poprawnych, jak i niepoprawnych.

Zestaw testów będzie rozwijany wraz z biblioteką. Pozytywny wynik wszystkich testów nie oznacza kompletności wszystkich docelowych reguł walidacyjnych.

## 12. Wersjonowanie

Oznaczenia wydań stosują wersjonowanie semantyczne (Semantic Versioning). Wersja wydania i pakietu NuGet (`Version`) to `1.0.0-beta.1`. Techniczna wersja biblioteki (`AssemblyVersion` i `FileVersion`) to `1.0.0.0`.

| Przykładowa wersja | Znaczenie |
|---|---|
| 1.0.0-beta.1 | Pierwsza wersja BETA |
| 1.0.0-beta.2 | Kolejna wersja BETA |
| 1.0.0-rc.1 | Wersja kandydująca do wydania stabilnego |
| 1.0.0 | Pierwsza wersja stabilna |

Wersjonowanie biblioteki jest niezależne od wersjonowania schematu aplikacyjnego XSD oraz modelu UML.

Informacje o zmianach wprowadzanych w kolejnych wydaniach zamieszczane są w pliku [CHANGELOG.md](CHANGELOG.md).

Wydania są udostępniane w sekcji [Releases](https://github.com/GlownyUrzadGeodezjiIKartografii/eWnioskiPZGiK/releases).

## 13. Zgłaszanie błędów i propozycji zmian

Zachęcamy producentów oprogramowania, przedstawicieli organów prowadzących państwowy zasób geodezyjny i kartograficzny, programistów oraz integratorów systemów informatycznych do zgłaszania uwag dotyczących udostępnionych materiałów.

Zgłoszenia mogą dotyczyć w szczególności:

- schematu aplikacyjnego XSD;
- modelu UML;
- reguł walidacji;
- działania biblioteki;
- przypadków testowych;
- dokumentacji;
- interoperacyjności systemów;
- propozycji rozszerzenia funkcjonalności.

Błędy, uwagi i propozycje zmian można zgłaszać w zakładce [Issues](https://github.com/GlownyUrzadGeodezjiIKartografii/eWnioskiPZGiK/issues), jeśli jest dostępna.

W zgłoszeniach nie należy zamieszczać danych osobowych, rzeczywistych wniosków zawierających informacje podlegające ochronie ani innych danych, których publiczne udostępnienie jest niedopuszczalne.

Szczegółowe informacje dotyczące zgłaszania uwag znajdują się w pliku [CONTRIBUTING.md](CONTRIBUTING.md). Podatności należy zgłaszać zgodnie z [SECURITY.md](SECURITY.md).

## 14. Licencja

Materiały udostępniane przez Główny Urząd Geodezji i Kartografii w ramach projektu eWnioski PZGiK podlegają następującym warunkom licencyjnym.

### 14.1. Kod źródłowy – MIT

Biblioteka `GUGiK.PZGiK.Gml`, jej kod źródłowy oraz testy jednostkowe są udostępniane na licencji **MIT**.

Dopuszcza się w szczególności:

- nieodpłatne korzystanie z biblioteki;
- wykorzystywanie biblioteki w oprogramowaniu komercyjnym i niekomercyjnym;
- integrację z dowolnymi systemami informatycznymi;
- kopiowanie i modyfikowanie kodu źródłowego;
- tworzenie własnych implementacji w dowolnych językach programowania;
- rozpowszechnianie oryginalnych oraz zmodyfikowanych wersji biblioteki;
- wykorzystywanie biblioteki w oprogramowaniu o otwartym lub zamkniętym kodzie źródłowym.

Nie wprowadza się ograniczeń dotyczących liczby użytkowników, stanowisk, instalacji, systemów informatycznych ani liczby przetwarzanych wniosków.

Korzystanie z biblioteki nie wymaga rejestracji, uzyskania indywidualnej zgody ani ponoszenia opłat licencyjnych na rzecz Głównego Urzędu Geodezji i Kartografii.

Warunkiem rozpowszechniania kopii oprogramowania lub jego istotnych fragmentów jest zachowanie informacji o prawach autorskich oraz treści licencji MIT.

Zaleca się również wskazanie Głównego Urzędu Geodezji i Kartografii jako autora biblioteki oraz podanie adresu oficjalnego repozytorium projektu.

Oprogramowanie jest udostępniane w stanie, w jakim się znajduje, bez gwarancji jego działania, kompletności lub przydatności do określonego celu.

### 14.2. Schematy XSD, model UML i dokumentacja – CC BY 4.0

Schematy XSD, model UML oraz dokumentacja opracowane przez Główny Urząd Geodezji i Kartografii są udostępniane na licencji **Creative Commons Uznanie autorstwa 4.0 Międzynarodowe (CC BY 4.0)**.

Licencja umożliwia kopiowanie, rozpowszechnianie, modyfikowanie i wykorzystywanie materiałów zarówno do celów komercyjnych, jak i niekomercyjnych.

Przy rozpowszechnianiu oryginalnych lub zmodyfikowanych materiałów należy:

- wskazać Główny Urząd Geodezji i Kartografii jako autora materiałów;
- wskazać źródło materiałów poprzez odwołanie do oficjalnego repozytorium projektu;
- wskazać obowiązującą licencję CC BY 4.0;
- zamieścić informację o dokonanych modyfikacjach, jeżeli zostały wprowadzone.

Zalecany sposób wskazania źródła:

> Główny Urząd Geodezji i Kartografii – eWnioski PZGiK.
>
> Źródło: eWnioski PZGiK, z odnośnikiem do wykorzystanego pliku lub wydania.
>
> Licencja: CC BY 4.0 – https://creativecommons.org/licenses/by/4.0/

Pełna treść licencji dostępna jest pod adresem:

https://creativecommons.org/licenses/by/4.0/legalcode

### 14.3. Komponenty zewnętrzne

Zewnętrzne schematy XSD, biblioteki oraz inne komponenty wykorzystywane przez projekt podlegają warunkom właściwych dla nich licencji.

Udostępnienie tych komponentów w ramach projektu eWnioski PZGiK nie zmienia ich oryginalnych warunków licencyjnych ani informacji o prawach autorskich.

### 14.4. Szczegółowe warunki licencyjne

Szczegółowe warunki licencyjne określa plik [LICENSE](LICENSE).

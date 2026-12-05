# Historia zmian

## 1.0.0-beta.1 – pierwsze wydanie BETA

- Udostępnienie kodu biblioteki C# do odczytu, zapisu i walidacji wniosków GML.
- Modele wniosku EGiB, P oraz P1–P6.
- Obsługa geometrii obszarów z wykorzystaniem NetTopologySuite.
- Cztery nowe pola liczby i opisu załączników dla współrzędnych wielokąta i obszaru wektorowego w innym układzie w P1, P2, P3, P4 i P6. Przy braku geometrii wymagane są dodatnia liczba i niepusty opis. Przekazana geometria musi być niepusta, poprawna topologicznie i mieć dodatnią powierzchnię. Szczegóły zawiera [instrukcja integracji](docs/INTEGRACJA.md#identyfikacja-obszaru).
- Przygotowanie dokumentacji integracyjnej, schematu XSD i diagramu UML (PNG).
- Walidacja XSD w testach z lokalnymi kopiami 56 schematów zewnętrznych. Kompilacja projektu testowego sprawdza ich SHA-256.

Oznaczenie wydania BETA to `1.0.0-beta.1`. Wersja pakietu NuGet to `1.0.0-beta.1`. Techniczna wersja biblioteki to `1.0.0.0`, a wersja schematu XSD to `1.0`. URI przestrzeni aplikacyjnej podano w [opisie schematu](schemas/README.md). Zmiany niezgodne wstecznie są możliwe.

W kolejnych wpisach należy wskazywać datę, tag, zmiany API, XSD, UML i reguł walidacji oraz ewentualne wymagania migracyjne.

# Testy – BETA

Katalog przeznaczony na projekty testowe biblioteki. Uruchomienie z katalogu głównego:

```sh
dotnet test GUGiK.PZGiK.Gml.sln -c Release
```

Przy zmianach modelu, XSD lub walidacji należy aktualizować testy regresyjne. Zalecany zakres obejmuje odczyt, zapis, walidację, geometrię, identyfikatory, kodowanie i przypadki niepoprawnych dokumentów. Szczegółowe scenariusze integracyjne opisano w [instrukcji](../docs/INTEGRACJA.md).

Dane testowe powinny być syntetyczne lub skutecznie zanonimizowane. Wyniki testów należy odnosić do konkretnego commita i wersji schematu.

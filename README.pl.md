# HEXMOD A2L Compare

[English](README.md) · [Wydania Windows](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases) · [Współpraca](CONTRIBUTING.md)

Program porównuje definicje map według nazwy modułu i charakterystyki. Działa lokalnie. Nie wymaga pliku BIN.

**[Pobierz wersję beta dla Windows](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases/download/v1.0.0-beta.2/HexmodA2lCompare.exe)** · [Zobacz wszystkie 8 różnic](example.csv) · [Zgłoś problem](https://github.com/hexmodkg-lang/hexmod-a2l-compare/issues/new?template=report.yml)

Plik bez podpisu cyfrowego · [Suma SHA-256](https://github.com/hexmodkg-lang/hexmod-a2l-compare/releases/download/v1.0.0-beta.2/SHA256SUMS.txt)  
Zgłoszenia są publiczne. Używaj tylko fikcyjnych danych.

![Widok przykładowego porównania](preview.png)

## Pierwsze porównanie

1. Uruchom HexmodA2lCompare.exe z wydań lub zbuduj go poleceniem ./build.ps1 w PowerShellu w folderze projektu. Potrzebujesz Windows i .NET Framework 4.5 lub nowszego. Wersja testowa nie ma podpisu cyfrowego.
2. Kliknij **Plik bazowy** i wybierz demo-v1.a2l. Zobaczysz sześć pozycji.
3. Kliknij **Porównaj z** i wybierz demo-v2.a2l. Wynik obejmuje dwie dodane mapy, dwie usunięte i cztery zmienione.
4. Kliknij **Zapisz raport**. Wybierz HTML do przeglądarki, CSV lub TSV do arkusza albo JSON do dalszego przetwarzania. Podaj nową nazwę pliku.

W przykładzie adres BoostTarget przesunął się z 0x1400 na 0x1500. VehicleSpeed zmienił typ z VALUE na MAP przy tym samym adresie. Wszystkie dane są fikcyjne.

## Jak odnaleźć jedną zmianę

Po porównaniu przykładów wybierz **Zmiana** i wpisz **vehicle** w polu **Moduł lub mapa**. Z ośmiu wierszy pozostanie jeden. VehicleSpeed zmienił typ z VALUE na MAP. Adres 0x2C00 pozostał ten sam.

Raport zawiera tylko wiersze widoczne po filtrowaniu. Aby zapisać całość, usuń tekst z pola wyszukiwania i wybierz **Wszystkie**. Przycisk **Wyczyść** usuwa z okna także wybrane pliki.

## Terminal

Zainstaluj SDK .NET 9 i uruchom w katalogu źródeł

    dotnet build -c Release
    dotnet bin/Release/net9.0/A2lCompare.dll --format json demo-v1.a2l demo-v2.a2l

## Ograniczenia

Obsługiwany jest podzbiór samodzielnych definicji A2L w UTF-8 do 64 MiB. Wielkość liter ma znaczenie. Zmiana nazwy daje usunięcie i dodanie. Program odrzuca m.in. zewnętrzne /include, powtórzone klucze i niezerowe rozszerzenia adresów. Adres ECU może różnić się od pozycji w pliku BIN. Wynik nie potwierdza zmiany kalibracji ani zgodności oprogramowania.

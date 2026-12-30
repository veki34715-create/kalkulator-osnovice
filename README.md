# Osnovica

Mali Windows kalkulator koji iz ukupnog iznosa u eurima izdvaja osnovicu bez PDV-a. Radi izvan mreže, bez telemetrije i spremanja iznosa.

[Preuzmi instalacijski program](https://github.com/veki34715-create/kalkulator-osnovice/releases/latest/download/Osnovica-Setup-win-x64.exe) · [Preuzmi prijenosnu aplikaciju](https://github.com/veki34715-create/kalkulator-osnovice/releases/latest/download/Osnovica-win-x64.exe)

![Osnovica prikazuje 1.000,00 € za 1.130,00 € uz 13 % PDV-a](docs/osnovica.png)

## Pokretanje

U [izdanjima](https://github.com/veki34715-create/kalkulator-osnovice/releases) odaberite jednu datoteku za Windows x64. Obje sadrže .NET 10 i nisu digitalno potpisane. Windows može prikazati upozorenje o nepoznatom izdavaču.

- **Osnovica-Setup-win-x64.exe** instalira aplikaciju za trenutačnog korisnika i dodaje je u izbornik Start. Uklanja se u postavkama sustava Windows među instaliranim aplikacijama.
- **Osnovica-win-x64.exe** pokreće se izravno, bez instalacije.

## Upotreba

Upišite iznos s PDV-om i odaberite 5 % ili 13 %. Tipkom Tab prelazite s iznosa na stopu i kopiranje. Strelicama mijenjate stopu, a razmaknicom potvrđujete odabir ili kopirate rezultat.

Prihvaćaju se oblici poput `113,50`, `113.50` i `1.130,00 €`. Uz točke za tisućice navedite i decimale kako bi iznos bio jednoznačan. Raspon je od 0 do 999.999.999.999,99 €. Crtica označava da nedostaje valjan iznos ili stopa.

Aplikacija dijeli uneseni iznos s 1,05 ili 1,13. Koristi `decimal` i samo konačnu osnovicu zaokružuje na dvije decimale uz `MidpointRounding.AwayFromZero`.

## Lokalna izgradnja

Na sustavu Windows x64 instalirajte .NET 10 SDK. Za instalacijski program potreban je i NSIS 3 s naredbom `makensis.exe` u varijabli PATH. U PowerShellu iz korijena repozitorija pokrenite

```powershell
./build.ps1 -Installer
```

Skripta prvo pokreće testove, zatim izrađuje obje datoteke u mapi `artifacts`. Za samo prijenosnu verziju pokrenite `./build.ps1`. Samostalno pokretanje testova moguće je naredbom `dotnet run --project tests -c Release`. GitHub Actions na Windowsu sprema obje datoteke kao artefakt izgradnje.

[Licenca MIT](LICENSE) · [Bilješke za v1.0.0](docs/v1.0.0.md)

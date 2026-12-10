Denne test udnytter allerede URL direkte til vores frontend som ligger online, så der behøves ikke at ændre URL.

Hvis man gerne ville teste med sin egen url, så kan du:
1. Åben siden lokalt
2. Kopier URL til den første side, og erstat URL i linje 11 med dit eget (Altså fra søge feltet)
3. Også husk at erstat det URL til statistik siden i linje 49 og 71

HUSK! Det kan være nødvendigt at ændre tallet i linje 72, hvis statistik siden indeholder mere/mindre en 7 biler..

-------- LIDT EKSTRA ------
# ZpotOn – UI-tests (Selenium)

Dette repo indeholder automatiske UI-tests af ZpotOn-hjemmesiden, skrevet i C# med Selenium WebDriver og xUnit.
Testene åbner hjemmesiden i Chrome og tjekker, at den viser de rigtige data, og at navigationen virker.

**Hjemmesiden der testes:** https://zpoton.danieldn.dk/
**Frontend-kode:** https://github.com/ddnoergaard/sem3_frontend
**Backend:** https://github.com/ddnoergaard/sem3_exam_backend

## Testene

Alle tests ligger i `ZPotOnUITest.cs` og følger Arrange–Act–Assert:

| Test | Hvad den tjekker |
|---|---|
| `CheckParkingSpotMockDataTest` | Tabellen med parkeringszoner på forsiden viser 3 rækker |
| `ClickStatistikSideTest` | Klik på "Statistik" i menuen åbner `stats.html` |
| `CheckCarMockDataTest` | Statistiksiden viser tabellen med biler (7 rækker) |

## Kør testene

**Krav:** Visual Studio 2022 (eller nyere) med .NET 10 SDK og Google Chrome.
ChromeDriver hentes automatisk via NuGet-pakken `Selenium.WebDriver.ChromeDriver`.

1. Klon repoet:
   ```
   git clone https://github.com/ddnoergaard/sem3_exam_uiTest.git
   ```
2. Åbn `selenium.slnx` i Visual Studio.
3. Åbn **Test → Test Explorer** og klik **Run All Tests**.
   Chrome åbner automatisk under testene og lukker igen bagefter.

## Test mod din egen version af siden

Testene bruger allerede URL'en til vores frontend, som ligger online, så der behøves ikke at ændre noget.

Hvis man gerne vil teste med sin egen URL, kan man:

1. Åbne siden lokalt.
2. Kopiere URL'en til forsiden og erstatte URL'en i linje 11 med sin egen (fra adresselinjen).
3. Erstatte URL'en til statistiksiden i linje 49 og 71.

**HUSK!** Det kan være nødvendigt at ændre tallet i linje 72, hvis statistiksiden indeholder mere eller mindre end 7 biler.

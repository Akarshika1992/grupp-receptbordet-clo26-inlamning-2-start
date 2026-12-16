# Codereview-logg

> Granskaren skriver in vad hen hittar. Gruppen skriver in hur varje sak lösts och vem som kontrollerade det.
> Ingen fix är klar förrän den står här.

## Granskningar

| Datum | Granskare | Granskad grupp | Beslut | Godkänd av gruppen (datum) |
|-------|-----------|----------------|--------|----------------------------|
| 2026-12-08 | MM | Receptbordet | Ändring begärd: R1–R6 | |

## Ärenden

Ett ärende per fynd: `R1`, `R2`, och så vidare. Fortsätt numreringen vid nästa granskning.

| ID | Datum | Typ | Hittad av | Steg för att återskapa | Förväntat | Faktiskt | Status | Hur löstes det | Verifierad av |
|----|-------|-----|-----------|------------------------|-----------|----------|--------|----------------|---------------|
| R1 | 2026-12-08 | bugg | MM | 1. Planera ett recept den 2028-01-04 (menyval 10 → 1). 2. Menyval 10 → 2, år `2027`, vecka `53`. | Vecka 53 år 2027 avvisas, eller rubrik och innehåll stämmer med varandra. | Rubriken "Vecka 53, 2027" visade måltiden från 2028-01-04, samma som "Vecka 1, 2028". | löst | Uppdaterade `WeekHelper.GetMonday()` så att programmet kontrollerar antalet ISO-veckor för året innan måndagen beräknas. Ogiltiga veckor avvisas med ett svenskt felmeddelande. |Akarshika (testade), Aysha (hjälpte till med åtgärden)|
| R2 | 2026-12-08 | bugg | MM | Menyval 10 → 1, välj ett recept, datum `9999-12-31`. Kontrollera sedan databasen (`PlannedMeals`). Samma sak med `0001-01-01`. | Ett svenskt felmeddelande, och ingenting sparas. | "Value to add was out of range. (Parameter 'value')" visades, men måltiden kunde sparas i databasen. `0001-01-01` sparades som `-infinity` utan fel. | löst | Uppdaterade `MealPlanService.PlanMeal()` så att datumet och veckoberäkningen valideras innan måltiden sparas. Datum utanför tillåtet intervall avvisas med ett svenskt felmeddelande. |Akarshika (testade), Aysha (hjälpte till med åtgärden)|
| R3 | 2026-12-08 | bugg | MM | Kör `dotnet run` med indata som tar slut mitt i en fråga, till exempel `printf '2\nTest\n' \| dotnet run --project Recept-Konsol`. (Ctrl+D i terminalen ger samma sak.) | Programmet avslutas eller ger upp. | Samma "Skriv ett tal…"-rad skrevs om och om igen. Programmet slutade aldrig. | löst | Uppdaterade `ConsoleInput.ReadText()` så att `null` från `Console.ReadLine()` hanteras med `EndOfStreamException`. Lade till hantering i `Program.cs` så att programmet avslutas med ett svenskt meddelande. |Akarshika (testade), Aysha (hjälpte till med åtgärden)|
| R4 | 2026-12-08 | quirk | MM | Sätt `DB_CONNECTION` till (a) `abc`, (b) en port där ingen server lyssnar, (c) fel lösenord. Stoppa också databasen medan programmet körs och välj menyval 1. | Svenskt meddelande om vad som hänt och vad man kan kontrollera. | Meddelandena är på engelska och tekniska: "Format of the initialization string does not conform to specification starting at index 0.", "An exception has been raised that is likely due to a transient failure." Programmet kraschar inte. | öppen | | |
| R5 | 2026-12-08 | dokument | MM | Läs `README.md` ("Manuell testning", "AI-deklaration"), `GRUPP.md` (kanban, inbjudan) och `peer_review_log.md` (granskningsrutan). | Inga platshållare, tabeller som visas som tabeller. | "TESTA OCH FYLL I" på sex rader. Tomma rader i AI-tabellen. Inbjudan till `marcusjobb` inte ikryssad. Granskningsrutan i `peer_review_log.md` säger "Ej genomförd". | löst | Uppdaterade `README.md` genom att ersätta platshållarna i tabellen för manuell testning med testresultat, rättade AI-deklarationens tabell och lade till länkar till `codereview.md` och `codereview-log.md`. Uppdaterade även `peer_review_log.md` så att Marcus genomförda kodgranskning och dess formella status framgår. |Aysha|
| R6 | 2026-12-08 | dokument | MM | `git ls-files` och läs README-filerna i `Recept-Konsol/` och dess undermappar. | Bara gruppens eget projekt i repot, och README-filer som beskriver er kod. | `exempel_*.md` (4 filer), mall-README i `Data/`, `Models/`, `Services/`, `UI/` och `Recept-Konsol/` (listar `HairColor` och `Religion`), kommentarer till gruppen (`Program.cs:34`, `CategoryMenu.cs:32`, `RecipeMenu.cs:141`), `.idea/` (5 filer), `bestallningar/` med tre andra projekts beställningar. | öppen | | |
| R7 | 2026-12-08 | quirk | MM | Menyval 6 (Lägg till kock) tretton gånger, därefter menyval 7. | Högst fem kockar, enligt beställningen ("1–5 kockar"). | Alla tretton sparas. Gruppen har skrivit det som känd begränsning i README. | öppen | | |
| R8 | 2026-12-08 | quirk | MM | Menyval 2: lägg till ett recept utan ingredienser. Lägg till en ingrediens med mängd `0`. | Beslut i README om det är tillåtet. | Båda sparas. Visas som "0 dl vatten". | öppen | | |
| R9 | 2026-12-08 | kodkvalitet | MM | Läs `UI/MealPlanMenu.cs` rad 15, 33, 58 och `Services/IRecipeRepository.cs`. | Menyn pratar med en tjänst. Måltidens recept hämtas en gång. Ett interface per ansvar. | Menyn har `IRecipeRepository` direkt och hämtar receptet per måltid (rad 58). Interfacet har 17 metoder för fem ansvar. | öppen | | |
| R10 | 2026-12-08 | kodkvalitet | MM | Läs de filer och rader som listas under R10 i `codereview.md`. | Konstanter i stället för upprepade siffror, jämn formatering. | Siffran 80/100 som text i `MealPlanService.cs:65,70`, magiskt tal 21 i `CategoryMenu.cs:65`, fråga före kontroll i `CategoryMenu.cs:46-58`, `1. Kim ` mot `1.Kim` i `RecipeMenu.cs:135,216`, BOM i två filer. | öppen | | |
| R11 | 2026-12-08 | quirk | MM | (Från koden, ej kört.) Läs `Models/IssuedWarning.cs` och `Services/CategoryService.cs` rad 36–51. | Beslut om vad som händer med sparade varningar när kategorin tas bort. | `IssuedWarning.CategoryId` saknar koppling till `Category`, så varningarna ligger kvar. | öppen | | |

**Typer:** bugg (fel enligt kraven), quirk (fungerar men oväntat), krångel (verktyg, miljö, databas), dokument (README, UML, logg), kodkvalitet (SRP, DRY, namn, kommentarer).
**Status:** öppen, löst, accepterat (skriv varför).

## Tester

Miljö: Linux, .NET 10 SDK, PostgreSQL 16 i Docker (tom databas, egen container på en ovanlig port). Connectionstring i user-secrets, borttagen efter testet.

| ID | Datum | Vem | Vad testades | Förväntat | Resultat |
|----|-------|-----|--------------|-----------|----------|
| T1 | 2026-12-08 | MM | Första start mot tom databas | Tabeller skapas, seed läggs in (6 kategorier, kocken Kim, 2 recept) | OK |
| T2 | 2026-12-08 | MM | Omstart flera gånger | Ingen dubblerad seed, data kvar | OK |
| T3 | 2026-12-08 | MM | Story 1: Pannkakor för 4 och 2 portioner | `2,5 dl` blir `1,25 dl` | OK |
| T4 | 2026-12-08 | MM | Önskemål 1: mängdformat | `6 dl`, `3 st`, `1,5 st`, `0,13 tsk` | OK |
| T5 | 2026-12-08 | MM | Story 2 och önskemål 2: söndag 2026-11-15 och måndag 2026-11-16 | Söndagen i v46, måndagen i v47 | OK |
| T6 | 2026-12-08 | MM | Story 3 och önskemål 4: gräns 5, planera sju måltider i v47, med omstart mitt i | 80 % på fjärde, 100 % på femte, ingen varning på sjätte och sjunde, ingen upprepning efter omstart | OK |
| T7 | 2026-12-08 | MM | Inköpslista med samma recept sex gånger | `15 dl havregryn` (summerad) | OK |
| T8 | 2026-12-08 | MM | Story 4 och önskemål 3: ta bort "Grill" med två recept, "Övrigt", okänt nummer, svara `n` | Recept flyttas till "Övrigt", övriga fall ger meddelande eller avbryter | OK |
| T9 | 2026-12-08 | MM | Story 5 och önskemål 5: `n`, `x`, `J`, `j` | `n` ändrar inget, `x` frågar igen, `J`/`j` tar bort (med ingredienser och måltider) | OK |
| T10 | 2026-12-08 | MM | Story 6: mängd `abc`, `-1`, portioner `0`/`abc`/`-3`, okänd kategori och kock, tomt fält, datum `2026-02-30` och `15/11/2026` | Meddelande, inget sparas, ingen krasch | OK |
| T11 | 2026-12-08 | MM | Kategorier: tomt namn, dubblett med annan stavning, gräns `0` och över 21 | Avvisas med meddelande | OK |
| T12 | 2026-12-08 | MM | Sök på ingrediens (`havre`, `ÄGG`) | Träff oavsett versaler | OK |
| T13 | 2026-12-08 | MM | Saknad `DB_CONNECTION`, och en databas som inte finns | Tydligt meddelande, respektive att programmet skapar och seedar databasen | OK |
| T14 | 2026-12-08 | MM | `dotnet build Projekt.slnx` | 0 fel, 0 varningar | OK |
| T15 | 2026-12-08 | Akarshika (testade), Aysha (hjälpte till) | Vecka 53 år 2027 efter ändringen | Avvisas eller visar rätt vecka | OK – programmet avvisade vecka 53 eftersom 2027 har 52 ISO-veckor. |
| T16 | 2026-12-08 | Akarshika (testade), Aysha (hjälpte till) | Datum `9999-12-31` och `0001-01-01` efter ändringen | Svenskt meddelande, inget sparas vid fel | OK – båda datumen avvisades med svenskt felmeddelande innan måltiden sparades. |
| T17 | 2026-12-08 | Akarshika (testade), Aysha (hjälpte till)| Indata som tar slut mitt i en fråga efter ändringen | Programmet avslutas | OK – programmet visade ett svenskt meddelande och avslutades. |
| T18 | 2026-12-08 | MM | Fel `DB_CONNECTION` (skräp, fel port, fel lösenord) och databasen stoppad under körning | Begripligt svenskt meddelande | Fel, se R4 |
| T19 | 2026-12-08 | MM | Tretton kockar, recept utan ingredienser, mängd `0` | Beslut eller avvisning | Se R7 och R8 |
# Codereview

**Granskad grupp:** Receptbordet
**Vill ha GitHub-issues:** Nej

> Gruppen: ändra till **Ja** om ni vill att granskaren skapar en GitHub-issue per punkt i backloggen.

## Granskning 2026-12-08 (MM)

Så här granskade jag: klonade repot till en ren mapp, läste GATES.md, beställningen, README, GRUPP.md, granskningsnotisen och koden, och byggde med `dotnet build Projekt.slnx` (0 fel, 0 varningar). Sedan körde jag programmet mot en **tom PostgreSQL 16 i Docker** (egen container på en ovanlig port, borttagen efteråt), med connectionstringen i user-secrets. Jag testade alla sex user stories, de fem önskemålen, felinmatning, omstart, elaka men rimliga fall och fel anslutning. Det jag bara har läst mig till är märkt "från koden, ej kört".
Detaljerna står i [codereview-log.md](codereview-log.md).

Först: det här är en stark inlämning. Alla sex stories fungerar när jag kör dem, och databasen skapas och seedas själv. Det mesta i backloggen nedan är kanter som är lätta att missa, inte stora fel.

### Testat och misslyckats

| ID | Vad jag gjorde | Vad hände | Vad jag väntade mig |
|----|----------------|-----------|---------------------|
| R1 | Menyval 10 → 2 (Visa veckoplan), år 2027, vecka 53 (en dag med ett inplanerat recept finns den 4 januari 2028). | Rubriken blev "Vecka 53, 2027" men listan visade måltiden från 4 januari 2028, alltså samma innehåll som vecka 1, 2028. | Att vecka 53 för 2027 avvisas, eller att rubrik och innehåll stämmer med varandra. |
| R2 | Menyval 10 → 1 (Planera en måltid), datum `9999-12-31`. | Felet "Value to add was out of range. (Parameter 'value')" visades. Måltiden fanns ändå kvar i databasen (som datumet `infinity`). Datumet `0001-01-01` gav inget fel men sparades som `-infinity`. | Ett felmeddelande på svenska, och att ingenting sparas när något går fel. |
| R3 | Startade programmet med indata som tog slut mitt i en fråga (samma sak som Ctrl+D i terminalen). | Programmet skrev samma "Skriv ett tal…"-rad om och om igen (5 500 rader på 5 sekunder) och slutade aldrig. | Att programmet avslutas, eller att det inte fastnar i en evig loop. |
| R4 | Startade med fel värden i `DB_CONNECTION`: skräptext, fel port (ingen server) och fel lösenord. Stoppade även databasen medan programmet kördes. | Programmet kraschar inte, men meddelandena är på engelska och säger inte vad användaren ska göra, till exempel "An exception has been raised that is likely due to a transient failure." | Ett svenskt meddelande som säger vad som hänt och vad man kan kontrollera (servern, porten, lösenordet). |
| R5 | Läste README, GRUPP.md och peer_review_log.md mot GATES.md. | Sex rader i testtabellen säger "TESTA OCH FYLL I". AI-tabellen har tomma rader mellan raderna. Raden om inbjudan till `marcusjobb` är inte ikryssad. | Inga platshållare kvar, och tabeller som visas som tabeller. |
| R6 | Letade efter rester från startmallen. | Se backloggen: `exempel_*.md`, fyra README-filer i undermapparna, kommentarer som riktar sig till gruppen, `.idea/` och tre andra projekts beställningar ligger kvar. | Ett repo som bara innehåller gruppens eget projekt. |
| R7 | Lade till 13 kockar. | Alla sparades. | Beställningen säger att programmet ska klara 1–5 kockar. Ni skriver själva att gränsen saknas (README, "Kända begränsningar"). |
| R8 | Lade till ett recept utan ingredienser, och en ingrediens med mängden 0. | Båda sparades ("0 dl vatten"). | Oklart: beställningen säger "ogiltig mängd" men inte om 0 är ogiltigt. Värt att bestämma. |

### Testat och lyckats

| ID | Vad jag testade | Resultat |
|----|-----------------|----------|
| T1 | Tom databas, första start: tabellerna skapas och seed (6 kategorier, kocken Kim, 2 recept) läggs in. | OK |
| T2 | Omstart flera gånger: ingen dubblerad seed, data finns kvar. | OK |
| T3 | Story 1: visa Pannkakor för 4 och 2 portioner. `2,5 dl` blir `1,25 dl`. `0,25 tsk` blir `0,13 tsk` (högst två decimaler). | OK |
| T4 | Önskemål 1: `6 dl`, `3 st`, `1,5 st` utan onödiga nollor. | OK |
| T5 | Story 2 och önskemål 2: söndag 2026-11-15 hamnar i vecka 46 och inte i vecka 47. Måndag 2026-11-16 hamnar i vecka 47. | OK |
| T6 | Story 3 och önskemål 4: gräns 5. Varning vid 80 % på fjärde måltiden, vid 100 % på den femte, ingen varning på den sjätte och sjunde, och ingen upprepad varning efter omstart. Texten är exakt den som beställningen anger. | OK |
| T7 | Inköpslista: samma ingrediens och enhet summeras (6 × 2,5 dl havregryn blir `15 dl`). | OK |
| T8 | Story 4 och önskemål 3: kategorin "Grill" med två recept tas bort, recepten finns kvar i "Övrigt". "Övrigt" och okänt nummer ger ett tydligt meddelande. | OK |
| T9 | Story 5 och önskemål 5: svaret `n` lämnar allt oförändrat, `x` ger en ny fråga, `J` och `j` tar bort. Ingredienser och inplanerade måltider följer med (inga överblivna rader). | OK |
| T10 | Story 6: mängd `abc` och `-1` ger felmeddelande och ingenting sparas. Även portioner `0`, `abc`, `-3`, okänd kategori, okänd kock, tomt namn, `2026-02-30`, `15/11/2026` och tom kategori hanteras med ett meddelande. | OK |
| T11 | Kategorier: tomt namn, dubblett (`lunch` mot `Lunch`) och gräns `0` eller över 21 avvisas. | OK |
| T12 | Sök på ingrediens (`havre`, `ÄGG`) hittar rätt oavsett versaler. | OK |
| T13 | Saknad `DB_CONNECTION` ger ett svenskt, begripligt meddelande. En databas som inte finns skapas och seedas av programmet. | OK |
| T14 | Bygge: 0 fel, 0 varningar. | OK |

### Styrkor

1. `Data/EfRecipeRepository.cs` rad 102–113: att flytta recepten och ta bort kategorin sker i en transaktion, "båda stegen eller inget". Det är precis det önskemål 3 behöver, och det syns att ni tänkt på vad som händer om något går fel mitt i.
2. `Services/MealPlanService.cs` rad 48–86 och `Models/IssuedWarning.cs`: varningarna sparas i databasen i stället för i minnet, så "inte samma varning två gånger" fungerar även efter omstart (jag har kört det). Det unika indexet i `Data/ReceptDbContext.cs` rad 44–47 backar upp regeln.
3. `Data/ReceptDbContext.cs` rad 24–42: ni har valt avsiktligt vad som ska hända vid borttagning (`Restrict` för kategori, `SetNull` för kock) och skrivit varför i kommentarerna.
4. `Data/RepositoryFactory.cs` rad 14–18 och `Program.cs` rad 24–32: en vakt som stannar tidigt med ett tydligt meddelande om hemligheten saknas, och ett `try/catch` runt starten så att programmet inte kraschar.
5. `Services/RecipeCalculator.cs` rad 20–33: nya `Ingredient`-objekt skapas vid omräkning, så receptets egna mängder aldrig ändras. Avrundningen sker först vid visning (rad 37–38), vilket är ett bra val.
6. `README.md`, "Fält och data" och `GRANSKNINGSNOTIS.md`: varje fält har en motivering, onödiga fält är borttagna ur både koden och databasen, och granskningsnotisen är ärlig om vad ni själva ser som svagt och varför ni valde att inte ändra det sent. Det gör det lätt att granska.
7. Historiken (`git log`) är hel, båda har committat kod (`WeekHelper` och `ShoppingListBuilder` kommer från Aysha), och inga hemligheter finns i koden eller historiken.

### Backlog

Viktigast först. Ingen punkt har en färdig lösning, bara vad som är fel och varför det spelar roll.

- [ ] **R3** · `UI/ConsoleInput.cs` rad 13–17 och rad 21–81 · När indata tar slut (Ctrl+D, eller en fil som tar slut) returnerar `ReadText` en tom text varje gång, och varje `while (true)` frågar om igen för alltid. Programmet går på 100 % processor och går bara att stoppa med Ctrl+C. Det spelar roll för alla som kör programmet från en fil eller ett skript, till exempel vid testning.
- [ ] **R2** · `Services/MealPlanService.cs` rad 26–28 och rad 31–35, `UI/ConsoleInput.cs` rad 59–70 · Måltiden sparas (rad 26) innan veckan räknas ut (rad 28). Om något går fel där, till exempel för datumet `9999-12-31`, ser användaren ett felmeddelande men måltiden finns ändå i databasen. Meddelandet är dessutom på engelska. Det spelar roll eftersom det som visas för användaren och det som är sparat inte stämmer överens.
- [ ] **R1** · `Services/WeekHelper.cs` rad 19–23 och `UI/MealPlanMenu.cs` rad 75–80 · Veckonummer upp till 53 godtas för alla år, men många år har bara 52 veckor. Då visas nästa års vecka 1 under rubriken "Vecka 53". Det spelar roll för önskemål 2 ("veckan börjar på måndag"), eftersom användaren ser fel måltider för veckan.
- [ ] **R5** · `README.md` rad 226–233, rad 244–249, `GRUPP.md` rad 34, `peer_review_log.md` rad 14–16 · Platshållaren "TESTA OCH FYLL I" står kvar i sex rader. Jag har kört alla sex scenarierna och de fungerar som ni förväntar er (se T3, T5, T6, T8, T9 och T10), så de kan fyllas i. Tomma rader i AI-tabellen gör att GitHub visar bara första raden som tabell. Det spelar roll eftersom GATES.md kräver att inga platshållare finns kvar, och för att läsaren ska kunna lita på tabellerna.
- [ ] **R6** · Roten och undermapparna · Rester från mallen ligger kvar: `Recept-Konsol/Data/exempel_mongo_context.md`, `Models/exempel_book.md`, `Services/exempel_book_repository.md`, `UI/exempel_konsol_meny.md`, fyra README-filer i `Data/`, `Models/`, `Services/` och `UI/` som beskriver mallen och inte er kod, och `Recept-Konsol/README.md` som fortfarande listar kockfälten `HairColor` och `Religion` som "minimal modell" (er kod har bara `FirstName`). Kommentarer som riktar sig till gruppen: `Program.cs` rad 34, `UI/CategoryMenu.cs` rad 32, `UI/RecipeMenu.cs` rad 141. Mappen `.idea/` (fem filer) ligger i repot, och `bestallningar/` innehåller tre andra projekts beställningar. Det spelar roll eftersom README-filerna säger något annat än koden, och för att GATES.md ber om ett repo utan mallrester.
- [ ] **R4** · `Program.cs` rad 28–31 och `UI/Menu.cs` rad 71–74 · Programmet visar `ex.Message` rakt av. För databasfel blir det engelska texter som "An exception has been raised that is likely due to a transient failure" eller "Format of the initialization string does not conform to specification". Användaren får inget besked om vad som är fel (servern, porten, lösenordet, connectionstringen). Det spelar roll eftersom README lovar "ett tydligt felmeddelande".
- [ ] **R9** · `UI/MealPlanMenu.cs` rad 15, 33 och 58 · Menyn pratar direkt med `IRecipeRepository` och hämtar receptet på nytt för varje måltid i veckoplanen (rad 58), fast `PlannedMeal` redan har ett `Recipe` med sig från `GetPlannedMeals`. Det är en databasfråga per rad. Och `Services/IRecipeRepository.cs` har 17 metoder för fem olika saker (recept, kockar, kategorier, måltider, varningar). Ni beskriver själva i granskningsnotisen att `MealPlanService` gör för mycket. Det spelar roll för SRP och SoC, som menyn enligt era egna kommentarer inte ska bryta mot.
- [ ] **R7** · `UI/RecipeMenu.cs` rad 139–150 · Ingen kontroll av hur många kockar som finns (13 sparades). Beställningen säger "1–5 kockar". Ni har skrivit det som en känd begränsning, så det här är en medveten avvägning. Den bör stå som ett beslut i README om ni behåller det.
- [ ] **R8** · `UI/RecipeMenu.cs` rad 50–65 · Ett recept kan sparas utan en enda ingrediens, och en mängd får vara 0 (`min: 0` på rad 62). Beställningen säger att varje recept har ingredienser och att ogiltig mängd ska hanteras. Det spelar roll för inköpslistan, som får rader som "0 dl vatten".
- [ ] **R11** · `Models/IssuedWarning.cs` rad 6–13 och `Services/CategoryService.cs` rad 36–51 (från koden, ej kört) · `IssuedWarning.CategoryId` har ingen koppling till `Category` i modellen. Tar man bort en kategori ligger dess sparade varningar kvar. Vad ska hända med dem?
- [ ] **R10** · Små saker, en och en eller alla på en gång: `Services/MealPlanService.cs` rad 65 och 70 skriver "100 %" och "80 %" som text trots att det finns konstanter på rad 11–12. `UI/CategoryMenu.cs` rad 65 har siffran 21 utan förklaring. `UI/CategoryMenu.cs` rad 46–58 frågar "Fortsätta?" innan numret kontrollerats (även för "Övrigt" och okända nummer). Visa veckoplan för en vecka utan måltider skriver bara rubriken. `UI/RecipeMenu.cs` rad 135 skriver `1. Kim ` (med blanksteg på slutet) men rad 216 skriver `1.Kim`. Dessutom är indraget fel på rad 165 och det finns efterhängande blanksteg på rad 233–234. `Services/ShoppingListBuilder.cs` och `Services/WeekHelper.cs` börjar med ett osynligt BOM-tecken, och klassen `ReceptDbContext` har ett svenskt namn medan resten av koden är engelsk.

### Förslag som förklarar

**R3:** `Console.ReadLine()` returnerar `null` när det inte finns mer indata. En loop som väntar på ett giltigt svar kan aldrig få något svar då. Fråga er: vilka sätt finns det för en inmatningsfunktion att säga "här kommer inget svar mer"? Tänk på ett kassaprogram i en pizzeria som frågar "Hur många pizzor?" tills det får ett tal: vad ska hända om tangentbordet kopplas ur?

**R2:** Fråga er: i vilken ordning ska "kontrollera", "spara" och "visa meddelande" ske, så att ett fel aldrig lämnar något halvsparat? Tänk på ett bibliotek som först registrerar ett lån och därefter upptäcker att boken är reserverad: vad står i lånelistan då?

**R1:** Fråga er: vilken måndag får ni om ni ber om vecka 53 år 2027, och vilken vecka och vilket år säger `ISOWeek` att den måndagen tillhör? Hur kan en funktion upptäcka att svaret inte blev det som efterfrågades?

**R9:** Se er egen granskningsnotis, där ni redan ringat in problemet. En fråga som kan hjälpa: vem borde veta namnet på ett recept i veckoplanen, menyn eller tjänsten som redan hämtat det?

**R4:** Fråga er: vad behöver en person som inte skrivit koden veta för att kunna rätta ett databasfel? Vilka fel kan ni känna igen (saknad server, fel lösenord, fel databasnamn), och vilket meddelande hjälper i varje fall? Tänk på ett felmeddelande i en bankapp: "Kunde inte nå banken, försök igen om en stund" hjälper mer än en kod.

### Beslut

- [ ] Godkänd
- Ändring begärd: R1, R2, R3 och R5 har åtgärdats enligt codereview-log.md. R4 och R6 behöver fortfarande åtgärdas. R7–R11 kvarstår som noterade förbättringar/ärenden.

**Godkänd av gruppen:** Receptbordet – granskningen genomgången 2026-12-09. R1, R2, R3 och R5 åtgärdade. R4 och R6 återstår.
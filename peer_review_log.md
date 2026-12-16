# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | Receptbordet |
| Granskare (grupp, personer) | Marcus |
| Datum för granskningen | 2026-12-08 |
| Granskaren har bjudits in som medarbetare (ja/nej) | Ja |
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | Kodgranskning genomförd. Formell status som peer review ej bekräftad. |

**Kommentar:** Marcus accepterade inbjudan som medarbetare och genomförde en kodgranskning av projektet den 8 december 2026. Granskningen dokumenteras i [codereview.md](codereview.md) och [codereview-log.md](codereview-log.md). Det är ännu inte bekräftat om denna granskning uppfyller kursens krav på peer review.

**Regel:** En annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.
---

## Ärenden

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------|
| P1 | 2026-12-03 | krångel | Akarshika | dotnet add package Microsoft.EntityFrameworkCore gav felet NU1202: version 11.0.0 passar inte net10.0 | Paketet läggs till | löst | Valde version 10.0.0 med --version |
| P2 | 2026-12-03 | krångel | Akarshika | docker run för PostgreSQL misslyckades: port 5432 användes redan | Containern startar | löst | Körde på port 5433 och satte Port=5433 i user-secrets |
| P3 | 2026-12-04 | krångel | Akarshika | git push gav "Repository not found" efter att repot döpts om | Push fungerar | löst | Rättade remote-adressen med git remote set-url |
| P4 | 2026-12-04 | bugg | Akarshika | Bygget gav CS1061: Recipe saknade Category och Chef eftersom modellfilerna inte var uppdaterade | Bygget går igenom | löst | Ersatte modellfilerna med de utökade versionerna |
| P5 | 2026-12-05 | bugg | Akarshika | Terminalkommandon klistrades in i IRecipeRepository.cs och hjälpmetoder hamnade inuti PrintRecipe, så bygget föll | Bygget går igenom | löst | Ersatte filerna med rena versioner |
| P6 | 2026-12-06 | krångel | Akarshika | Aysha öppnade en pull request mot lärarens repo (marcusjobb:main) i stället för vår fork, med 676 ändrade filer | PR i vår egen fork | löst | En ny PR skapades i vår fork. Aysha stängde PR #6 i lärarens repo |
| P7 | 2026-12-06 | glitch | Akarshika | Varningarna visades inte vid test, eftersom testdatumen skrevs som 2016 i stället för 2026 och hamnade i fel vecka | Varning vid 80 och 100 procent | löst | Rensade testdata och planerade om med 2026-datum, varningarna fungerade |
| P8 | 2026-12-05 | krångel | Akarshika | PostgreSQL-containern var stoppad efter omstart, så programmet kunde inte ansluta | Programmet ansluter | löst | docker start postgres |
| P9 | 2026-12-04 | quirk | Akarshika | Commits finns under två namn, Akarshika och Akarshika1992, på grund av olika git-inställningar | Ett namn | accepterat | Båda namnen står i GRUPP.md. Historiken är inte omskriven |
| P10 | 2026-12-06 | krångel | Aysha | Vid testning av ShoppingListBuilder saknades inställningen `DB_CONNECTION`, vilket gjorde att programmet inte kunde ansluta till databasen. | Programmet ska kunna ansluta till databasen när `DB_CONNECTION` är korrekt konfigurerad. | löst | Konfigurerade databasanslutningen med user-secrets och verifierade att applikationen kunde starta och ansluta till databasen. |
| P11 | 2026-12-06 | krångel | Aysha | Shikas repository visades inte i listan när jag försökte koppla det till GitHub Project. Jag kunde bara se mina egna tre repositories, trots att Shika hade lagt till mig som samarbetspartner. | Shikas repository ska visas så att det kan kopplas till projektbordet. | löst | Kontrollerade behörigheterna och projektinställningarna och kopplade rätt repository. |
| P12 | 2026-12-06 | glitch | Aysha | När man klickade på ett kort i projektbordet öppnades det gamla Skogsäventyret-repositoryt i stället för Receptbordet-repositoryt. | Korten ska vara kopplade till rätt Receptbordet-repository. | löst | Ändrade kopplingen så att projektkorten öppnar rätt repository. |
| P13 | 2026-12-08 | bugg | Akarshika | Manuell test av Story 1: visa Pannkakor för 2 portioner (menyval 8) gav originalmängderna, till exempel 2,50 dl vetemjöl | 1,25 dl vetemjöl för 2 portioner | löst | RecipeCalculator.cs var fortfarande startkodens version. Ersatte den med omräkning och formatering enligt önskemål 1. Verifierat: 2 portioner ger 1,25 dl vetemjöl och 3 dl mjölk. |

**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.

---

## Detaljer per ärende

### P1: Paketversion passar inte .NET 10

- **Typ:** krångel
- **Hittad av:** Akarshika
- **Datum:** 2026-12-03
- **Steg för att återskapa:** Kör `dotnet add Recept-Konsol package Microsoft.EntityFrameworkCore` utan versionsnummer.
- **Förväntat:** Paketet läggs till i projektet.
- **Faktiskt:** Senaste versionen (11.0.0) byggs för net11.0 och passar inte projektet.
- **Fel-meddelande (om något):** NU1202: Package Microsoft.EntityFrameworkCore 11.0.0 is not compatible with net10.0
- **Orsak (om ni vet den):** Utan versionsnummer väljs den senaste stabila versionen, som kräver nyare .NET.
- **Åtgärd:** Körde kommandot med `--version 10.0.0`.
- **Verifierad av:** Akarshika, `dotnet build Projekt.slnx` gav 0 fel.
- **Status:** löst

### P7: Varningarna visades inte vid test

- **Typ:** glitch
- **Hittad av:** Akarshika
- **Datum:** 2026-12-06
- **Steg för att återskapa:** Planera Efterrätt-recept via menyn Veckoplan med datum där året skrivits 2016.
- **Förväntat:** Varning vid 80 och 100 procent av gränsen.
- **Faktiskt:** Ingen varning visades, eftersom måltiderna hamnade i en vecka år 2016.
- **Orsak (om ni vet den):** Felskrivet årtal vid inmatning, inte ett fel i koden.
- **Åtgärd:** Rensade testdata och planerade om med datum i 2026.
- **Verifierad av:** Akarshika. Varningen vid 80 % kom på fjärde måltiden och vid 100 % på femte, och den visades inte igen på den sjätte.
- **Status:** löst

### P10: Saknad inställning för databasanslutning vid testning

- **Typ:** krångel
- **Hittad av:** Aysha
- **Datum:** 2026-12-06
- **Steg för att återskapa:** Starta applikationen utan att konfigurera `DB_CONNECTION` i user-secrets.
- **Förväntat:** Applikationen ansluter till PostgreSQL-databasen och startar normalt.
- **Faktiskt:** Applikationen visar felmeddelandet: `DB_CONNECTION saknas. Se README, avsnittet om user-secrets.`
- **Orsak (om ni vet den):** Inställningen för databasanslutningen saknades i den lokala miljön.
- **Åtgärd:** Konfigurerade databasanslutningen med user-secrets.
- **Verifierad av:** Aysha. Applikationen kunde ansluta till databasen efter konfigurationen.
- **Status:** löst

### P13: Omräkning av portioner fungerade inte

- **Typ:** bugg
- **Hittad av:** Akarshika
- **Datum:** 2026-12-08
- **Steg för att återskapa:** Starta programmet, välj menyval 8, välj Pannkakor och 2 portioner.
- **Förväntat:** 1,25 dl vetemjöl och 3 dl mjölk (Story 1, önskemål 1).
- **Faktiskt:** Originalmängderna visades med två decimaler, till exempel 2,50 dl vetemjöl.
- **Orsak (om ni vet den):** `RecipeCalculator.cs` var fortfarande startkodens version, som returnerar originalmängderna och formaterar med `F2`.
- **Åtgärd:** Ersatte filen med omräkning (mängd gånger önskat antal delat med receptets portioner) och formatering med högst två decimaler utan onödiga nollor.
- **Verifierad av:** Akarshika, menyval 8 med 2 portioner gav 1,25 dl vetemjöl, 3 dl mjölk, 1,5 st ägg och 0,13 tsk salt.
- **Status:** löst

Övriga ärenden finns i tabellen ovan.

---

## Sammanfattning

- Antal ärenden totalt: 13
- Antal lösta: 12
- Antal accepterade (kvar, med motivering): 1 (P9, historiken får inte skrivas om)
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång: Git och SSH, samt att få paketen i rätt version, tog längst tid. Nästa gång kontrollerar vi paketens versioner mot .NET-versionen först, skapar pull requests i den egna forken från början och testar varje story för hand direkt när den är byggd, så att fel som P13 upptäcks tidigare.
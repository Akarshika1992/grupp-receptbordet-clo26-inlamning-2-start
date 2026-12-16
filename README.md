# Receptbordet: receptprogram för S/K Ummis AB

Grupp Receptbordet (Akarshika och Aysha), kursuppgift Inlämning 2. Företaget och beställaren är fiktiva.

## Upplägg

- **Gränssnitt:** konsol
- **Databas:** PostgreSQL 16 (körs i Docker), via EF Core
- **App:** Ett hushåll sparar recept med ingredienser, planerar veckans måltider, får en summerad inköpslista och får varning när en receptkategori används för ofta under en vecka.

## Så kör du projektet

1. Starta en PostgreSQL-databas, till exempel med Docker:
   ```bash
   docker run -d --name postgres -e POSTGRES_PASSWORD=ETT_LÖSENORD -e POSTGRES_DB=recept -p 5433:5432 postgres:16
   ```
2. Spara connectionstringen i user-secrets. Den ligger aldrig i koden eller i repot:
   ```bash
   dotnet user-secrets init --project Recept-Konsol
   dotnet user-secrets set "DB_CONNECTION" "Host=localhost;Port=5433;Database=recept;Username=postgres;Password=ETT_LÖSENORD" --project Recept-Konsol
   ```
3. Kör programmet:
   ```bash
   dotnet run --project Recept-Konsol
   ```

Vid första start skapar programmet tabellerna och lägger in exempeldata (sex kategorier, kocken Kim och två recept) om databasen är tom. Inga manuella steg behövs utöver user-secrets. Saknas `DB_CONNECTION`, eller går databasen inte att nå, visar programmet ett tydligt felmeddelande i stället för att krascha.

## Gränssnitt: menyflöde

```
Recept (huvudmeny)
├── 1 Lista recept          ├── 6 Lägg till kock
├── 2 Lägg till recept      ├── 7 Lista kockar
├── 3 Visa ett recept       ├── 8 Visa recept för annat antal portioner
├── 4 Ta bort recept (j/n)  ├── 9 Kategorier och gränser
├── 5 Sök på ingrediens     └── 10 Veckoplan och inköpslista
```

Menyerna i `UI/` är färdiga från startkoden. Vi har bara lagt till frågor om kategori, kock och anteckning, och visning av veckogränsen.

## UML-klassdiagram

```mermaid
classDiagram
    class Recipe {
        +int Id
        +string Name
        +int Servings
        +string Note
        +int CategoryId
        +int ChefId
    }
    class Ingredient {
        +int Id
        +int RecipeId
        +string Name
        +decimal Amount
        +string Unit
    }
    class Chef {
        +int Id
        +string FirstName
    }
    class Category {
        +int Id
        +string Name
        +int WeeklyLimit
    }
    class PlannedMeal {
        +int Id
        +DateOnly Date
        +int RecipeId
    }
    class IssuedWarning {
        +int Id
        +int CategoryId
        +int WeekYear
        +int WeekNumber
        +int Percent
    }
    class IRecipeRepository {
        <<interface>>
    }
    class EfRecipeRepository
    class ReceptDbContext
    class RepositoryFactory
    class DatabaseInitializer
    class ICategoryService {
        <<interface>>
    }
    class CategoryService
    class IMealPlanService {
        <<interface>>
    }
    class MealPlanService
    class IRecipeCalculator {
        <<interface>>
    }
    class RecipeCalculator
    class WeekHelper
    class ShoppingListBuilder

    Recipe "1" --> "*" Ingredient
    Recipe "*" --> "1" Category
    Recipe "*" --> "0..1" Chef
    PlannedMeal "*" --> "1" Recipe
    IRecipeRepository <|.. EfRecipeRepository
    EfRecipeRepository ..> ReceptDbContext
    RepositoryFactory ..> EfRecipeRepository : skapar
    RepositoryFactory ..> DatabaseInitializer : anropar
    ICategoryService <|.. CategoryService
    IMealPlanService <|.. MealPlanService
    IRecipeCalculator <|.. RecipeCalculator
    CategoryService --> IRecipeRepository
    MealPlanService --> IRecipeRepository
    MealPlanService ..> WeekHelper
    MealPlanService ..> ShoppingListBuilder
```

**Förklaring:** Rutorna är klasser och interface, pilarna är relationer. Modellerna (överst) beskriver datan: ett recept har många ingredienser, en kategori och högst en kock. Menyerna pratar bara med interface (`IRecipeRepository` och tjänsterna), och därför kan databasen bytas utan att menyerna ändras. `EfRecipeRepository` är den enda klassen som pratar med databasen. Reglerna ligger i tjänsterna, så att varje klass har ett tydligt ansvar (SRP). Menyklasserna i `UI/` är utelämnade för att diagrammet ska vara läsbart.

## Refactoring-logg

### 1. Omräkning av portioner

- **Problem:** `ScaleIngredients` returnerade originalmängderna, så 2,5 dl för 4 portioner blev aldrig 1,25 dl för 2.
- **Före:**
  ```csharp
  public List<Ingredient> ScaleIngredients(Recipe recipe, int servings) => recipe.Ingredients;
  ```

- **Efter:**
  ```csharp
  decimal factor = (decimal)servings / recipe.Servings;

  return recipe.Ingredients
      .Select(i => new Ingredient
      {
          Id = i.Id,
          RecipeId = i.RecipeId,
          Name = i.Name,
          Amount = i.Amount * factor,
          Unit = i.Unit
      })
      .ToList();
  ```
- **Varför blev det bättre?** Regeln följer Story 1. Nya objekt skapas, så receptets egna ingredienser ändras aldrig, och vi avrundar inte förrän mängden visas, så avrundningsfel inte byggs på.

### 2. Läsbara mängder

- **Problem:** Mängder visades som `2,50 dl` i stället för `2,5 dl` (önskemål 1).
- **Före:**
  ```csharp
  public string FormatAmount(decimal amount, string unit) => $"{amount:F2} {unit}";
  ```
- **Efter:**
  ```csharp
  decimal rounded = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
  return $"{rounded.ToString("0.##", Swedish)} {unit}".TrimEnd();
  ```
- **Varför blev det bättre?** Högst två decimaler och inga onödiga nollor, med svensk decimalkomma oavsett datorns inställningar.

### 3. Samma regel på ett ställe: reservkategorin

- **Problem:** Regeln "recept utan kategori hamnar i Övrigt" fanns tillfälligt i `AddRecipe` i repositoryt, medan menyn och tjänsten också hanterar kategorier. Regeln låg på två ställen.
- **Före:**
  ```csharp
  if (recipe.CategoryId == 0)
  {
      recipe.CategoryId = db.Categories.Single(c => c.Name == Category.FallbackName).Id;
  }
  db.Recipes.Add(recipe);
  ```
- **Efter:**
  ```csharp
  db.Recipes.Add(recipe);
  ```
- **Varför blev det bättre?** Menyn frågar nu alltid efter kategori, så reservlösningen behövdes inte längre. Namnet "Övrigt" finns på ett enda ställe (`Category.FallbackName`), och repositoryt sparar bara data (SRP).

## Fält och data

| Entitet | Fält | Behålls / tas bort | Motivering |
|---------|------|--------------------|------------|
| Recipe | Id | Behålls | Primärnyckel, behövs för att hitta, visa och ta bort ett recept. |
| Recipe | Name | Behålls | Krav i beställningen. |
| Recipe | Servings | Behålls | Krav, och behövs för att räkna om mängder. |
| Recipe | Note | Behålls | Valfri anteckning enligt beställningen, därför nullbar. |
| Recipe | CategoryId | Behålls | Varje recept har en kategori, och veckogränsen räknar per kategori. |
| Recipe | ChefId | Behålls | Kocken som skapade receptet. Nullbar, så ett recept kan finnas utan kock. |
| Ingredient | Id | Behålls | Primärnyckel i relationsdatabasen. |
| Ingredient | RecipeId | Behålls | Kopplar ingrediensen till sitt recept. |
| Ingredient | Name, Amount, Unit | Behålls | Krav: namn, mängd och enhet. |
| Chef | Id | Behålls | Primärnyckel. |
| Chef | FirstName | Behålls | Beställningen säger att förnamn räcker. |
| Chef | LastName | Tas bort | Behövs inte i någon funktion, och förnamn räcker enligt beställningen. |
| Chef | BirthDate | Tas bort | Ingen funktion använder det. Personuppgift som vi inte behöver. |
| Chef | HairColor | Tas bort | Ingen funktion använder det. |
| Chef | HeightCm | Tas bort | Ingen funktion använder det. |
| Chef | Religion | Tas bort | Känslig personuppgift utan någon funktion. Repot kan vara publikt, så vi samlar inte in den. |
| Category | Id, Name | Behålls | Krav: kategorier, standardlista och egna. Namnet är unikt. |
| Category | WeeklyLimit | Behålls | Högsta antal gånger per vecka (krav 5). Nullbar: ingen gräns är ett giltigt läge. |
| PlannedMeal | Id | Behålls | Primärnyckel. |
| PlannedMeal | Date | Behålls | Dagen då receptet planeras. Veckan räknas ut ur datumet. |
| PlannedMeal | RecipeId | Behålls | Vilket recept som planeras. Receptets namn slås upp via id, så det lagras bara en gång. |
| IssuedWarning | Id | Behålls | Primärnyckel. |
| IssuedWarning | CategoryId, WeekYear, WeekNumber, Percent | Behålls | Minns vilken varning som visats för vilken kategori och vecka, så att samma varning inte visas två gånger (önskemål 4). Kombinationen är unik. |

## Designmönster

| Mönster | Var i koden | Varför |
|---------|-------------|--------|
| Factory | `Data/RepositoryFactory.cs` | Skapar databasinställningarna, initierar och seedar databasen och returnerar ett `IRecipeRepository`. `Program.cs` behöver inte känna till databasklassen. |
| Repository | `Services/IRecipeRepository.cs`, `Data/EfRecipeRepository.cs` | All databasåtkomst ligger på ett ställe. Menyer och tjänster pratar bara med interfacet. |
| Interface | `IRecipeRepository`, `ICategoryService`, `IMealPlanService`, `IRecipeCalculator` | Menyerna är beroende av kontrakt, inte av konkreta klasser. |

**Mönster vi valt bort:** Builder och Observer. Builder behövdes inte, eftersom recept med många ingredienser skapas med en vanlig objektinitierare. Observer hade gjort varningarna friare från `MealPlanService`, men det finns bara en mottagare (menyn), så ett vanligt metodanrop som returnerar varningarna var enklare. Priset är att varningsreglerna ligger i tjänsten.


## Manuell testning

Följande scenarier har testats manuellt mot en tom databas. Databasen skapades och seedades automatiskt vid första start. Testerna har genomförts av gruppen och kompletterats genom Marcus kodgranskning.

| Story | Scenario | Resultat |
|-------|----------|----------|
| 1 Lägga till recept | Visa Pannkakor för 2 portioner (menyval 8) | Godkänt: 2 portioner visades med 1,25 dl vetemjöl och övriga ingredienser proportionellt omräknade. |
| 2 Veckans gränser | Söndag 2026-11-15 planeras, vecka 46 och 47 visas | Godkänt: söndagen tillhör vecka 46 och måndagen 2026-11-16 tillhör vecka 47. |
| 3 Varning vid 80 % | Gräns 5 på Efterrätt, fem måltider i vecka 47 | Godkänt: varning vid 80 % på fjärde måltiden och vid 100 % på den femte. |
| 3 Ingen upprepning | Sjätte måltiden i samma vecka | Godkänt: ingen ny varning visas efter att båda varningsnivåerna har nåtts. |
| 4 Ta bort kategori | Ta bort "Grill" med två recept | Godkänt: recepten flyttas till kategorin "Övrigt". |
| 5 Bekräfta borttagning | Svara "n" på "Är du säker?" | Godkänt: borttagningen avbryts och receptet finns kvar. |
| 6 Felaktig inmatning | Ogiltigt värde på ett heltalsfält (till exempel år "2026/46") | Godkänt: felmeddelande visas och användaren får försöka igen utan att programmet kraschar. |
| 6 Felaktig inmatning | Mängd "abc" när ett recept läggs till | Godkänt: felmeddelande visas och ogiltig mängd accepteras inte. |
| 6 Felaktig inmatning | Ogiltigt antal portioner, datum och kategorival | Godkänt: felaktig inmatning hanteras med felmeddelanden utan programkrasch. |

Kända begränsningar: programmet hindrar inte att fler än fem kockar läggs till, trots att beställningen nämner 1–5 kockar. Detta är en känd begränsning som inte har åtgärdats.


## Granskning

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)
- Test- och problemlogg: [peer_review_log.md](peer_review_log.md)

## AI-deklaration

AI-verktyg har använts som stöd under utvecklingen. Gruppen har granskat förslagen, testat funktionerna och ansvarat för den slutliga koden.

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |
|---------|-----------------------|---------------------|-------------------------------|
| Claude (Anthropic, chatt) | Skrev förslag på det mesta av koden i Models, Data och Services (databas, repository, fabrik, tjänster, kalkylator), menyändringar och utkast till README, GRUPP.md och peer_review_log. Förklarade begrepp steg för steg. | `ReceptDbContext`, `EfRecipeRepository`, `RepositoryFactory`, `DatabaseInitializer`, `CategoryService`, `MealPlanService`, `RecipeCalculator`, `RecipeMenu`, `CategoryMenu`, dokumenten | Vi byggde och testade koden själva, rättade felplacerade metoder och felklistrade kommandon, tog bort onödiga Chef-fält, tog bort en tillfällig reservlösning i `AddRecipe` och ändrade varningstexten så att den matchar Story 3. |
| ChatGPT (OpenAI, chatt) | Användes för att förstå C#, felsöka problem, få förslag på kodändringar och förbättra dokumentationen. Aysha använde också ChatGPT som stöd vid utveckling av veckoplaneringen och inköpslistan. | `ConsoleInput.cs`, `WeekHelper.cs`, `MealPlanService.cs`, `ShoppingListBuilder.cs`, `README.md` och projektdokumentationen. | Gruppen granskade förslagen och testade ändringarna. Bland annat förbättrades hanteringen av avslutad inmatning, ogiltiga datum och veckonummer. Dokumentationen uppdaterades också. |

## Tekniker

- C# / .NET 10
- Microsoft.EntityFrameworkCore 10.0.0
- Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0

- Microsoft.Extensions.Configuration.UserSecrets 11.0.0
- PostgreSQL 16 (Docker)

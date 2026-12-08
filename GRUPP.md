# Gruppen

## Grupp

- **Gruppnamn:** Receptbordet
- **Projekt:** Recept
- **Databas:** PostgreSQL (databasserver, körs i Docker). Vi valde en serverdatabas eftersom
  båda använde SQLite i Inlämning 1 och databastypen måste skilja sig. PostgreSQL passar
  receptdatan, som har tydliga relationer (recept, ingredienser, kategorier, veckoplan),
  och används med EF Core, inte ADO.NET.
- **Databastyp i Inlämning 1 (fil eller server, för varje person):**
  - Akarshika: fildatabas (SQLite)
  - Aysha: fildatabas (SQLite)
- **Gränssnitt:** konsol

## Medlemmar

| Namn | Roll i gruppen | Ansvar i koden (vilka klasser/delar) |
| ---- | -------------- | ------------------------------------ |
| Akarshika | Databas och tjänster | Models, ReceptDbContext, EfRecipeRepository, RepositoryFactory, DatabaseInitializer, CategoryService, MealPlanService, RecipeCalculator, menyändringar |
| Aysha | Hjälpklasser | WeekHelper (veckor som börjar på måndag), ShoppingListBuilder (summerad inköpslista) |

## Vem gjorde vad

| Namn | Git-namn (`user.name`) | Ansvar i koden | Ansvar i dokument (README, GRANSKNINGSNOTIS, log) |
|------|------------------------|----------------|---------------------------------------------------|
| Akarshika | Akarshika, Akarshika1992| Se ovan | README, GRANSKNINGSNOTIS, peer_review_log |
| Aysha | Aysha, Aysha-Nihal| WeekHelper, ShoppingListBuilder | Kanban-tavlan |

## Kanban

- **Verktyg: **GitHub Projects
- **Länk:** https://github.com/users/Akarshika1992/projects/1/views/1
- **Inbjudan till `marcusjobb` bekräftad:** [ ] ja

## Gruppregler

1. Vi synkar när någon har pushat och innan vi börjar på något nytt (`git pull`).
2. Aysha arbetar på en egen branch och går in i `main` via pull request, som ägaren av repot granskar och mergar. Vi skriver inte om historiken.
3. Uppgifterna fördelas på kanban-tavlan, och vi tar en uppgift var i taget.
4. Vid oenighet i kod diskuterar vi och väljer den enklaste lösningen som uppfyller kravet. Om vi inte blir överens avgör den som äger filen.
5. 5. AI (Claude och ChatGPT) används för förklaringar, kodförslag och dokumentationshjälp. Vi läser och testar allt innan det committas, och allt deklareras i README.

## Kanban-status vid inlämning

- Antal kort i Done: <antal>
- Antal kort kvar i Backlog: <antal>

// Startpunkt för Recept (konsol). Här kopplas alla delar ihop, och sedan startar menyn.
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Configuration;
using Recept.Data;
using Recept.Services;
using Recept.UI;

// Svenska tecken och svenskt talformat (2,5 i stället för 2.5).
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sv-SE");

// Connectionstring läses från user-secrets, aldrig från koden.
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string? connectionString = config["DB_CONNECTION"];

// Fabriken skapar databasen, seedar den om den är tom och returnerar rätt repository.
IRecipeRepository repository;
try
{
    repository = RepositoryFactory.Create(connectionString);
}
catch (Exception ex)
{
    Console.WriteLine($"Kunde inte starta databasen: {ex.Message}");
    return;
}

// De här tre ska ni bygga. Tills dess visar menyn "Inte implementerat ännu".
ICategoryService categories = new CategoryService(repository);
IMealPlanService mealPlan = new MealPlanService(repository);
IRecipeCalculator calculator = new RecipeCalculator();


var recipeMenu = new RecipeMenu(repository, calculator);
var categoryMenu = new CategoryMenu(categories);
var mealPlanMenu = new MealPlanMenu(mealPlan, repository, calculator);

Console.WriteLine("Välkommen till Recept!");

try
{
    new Menu("Recept", exitLabel: "Avsluta")
        .Add("1", "Lista recept", recipeMenu.ListRecipes)
        .Add("2", "Lägg till recept", recipeMenu.AddRecipe)
        .Add("3", "Visa ett recept", recipeMenu.ShowRecipe)
        .Add("4", "Ta bort recept", recipeMenu.DeleteRecipe)
        .Add("5", "Sök recept på ingrediens", recipeMenu.SearchByIngredient)
        .Add("6", "Lägg till kock", recipeMenu.AddChef)
        .Add("7", "Lista kockar", recipeMenu.ListChefs)
        .Add("8", "Visa recept för annat antal portioner", recipeMenu.ShowRecipeForServings)
        .Add("9", "Kategorier och gränser", categoryMenu.Run)
        .Add("10", "Veckoplan och inköpslista", mealPlanMenu.Run)
        .Run();
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nInmatningen avslutades. Programmet stängs.");
}

Console.WriteLine("Hej då!");
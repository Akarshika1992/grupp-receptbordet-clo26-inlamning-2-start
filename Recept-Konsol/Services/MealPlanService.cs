using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Regler för veckoplanen: planera måltider, visa veckan, bygga inköpslistan och varna
/// när en kategori närmar sig sin veckogräns.
/// </summary>
public class MealPlanService : IMealPlanService
{
    private const int FirstWarningPercent = 80;
    private const int LimitReachedPercent = 100;

    private readonly IRecipeRepository _repository;

    public MealPlanService(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public List<string> PlanMeal(int recipeId, DateOnly date)
    {
        if (date == DateOnly.MinValue || date == DateOnly.MaxValue)
        {
            throw new ArgumentException(
                "Datumet ligger utanför tillåtet datumintervall. Välj ett annat datum.");
        }

        Recipe recipe = _repository.GetRecipe(recipeId)
                        ?? throw new ArgumentException($"Det finns inget recept med nummer {recipeId}.");

        // Kontrollera att hela veckan kan beräknas innan måltiden sparas.
        int weekYear = WeekHelper.GetWeekYear(date);
        int weekNumber = WeekHelper.GetWeekNumber(date);
        DateOnly monday = WeekHelper.GetMonday(weekYear, weekNumber);

        try
        {
            _ = monday.AddDays(6);
        }
        catch (ArgumentOutOfRangeException)
        {
            throw new ArgumentException(
                "Datumet ligger utanför tillåtet datumintervall. Välj ett annat datum.");
        }

        _repository.AddPlannedMeal(new PlannedMeal { Date = date, RecipeId = recipeId });

        return CheckCategoryLimit(recipe.CategoryId, date);
    }
    

    public List<PlannedMeal> GetWeekPlan(int year, int weekNumber)
    {
        DateOnly monday = WeekHelper.GetMonday(year, weekNumber);
        return _repository.GetPlannedMeals(monday, monday.AddDays(6));
    }

    public List<ShoppingListItem> GetShoppingList(int year, int weekNumber)
    {
        IEnumerable<Ingredient> ingredients = GetWeekPlan(year, weekNumber)
            .Where(m => m.Recipe is not null)
            .SelectMany(m => m.Recipe!.Ingredients);

        return ShoppingListBuilder.Build(ingredients);
    }

    // Räknar kategorins måltider i veckan och returnerar en varning om en nivå nåtts
    // som användaren inte redan har sett (önskemål 4).
    private List<string> CheckCategoryLimit(int categoryId, DateOnly date)
    {
        var warnings = new List<string>();

        Category? category = _repository.GetCategory(categoryId);
        if (category?.WeeklyLimit is not int limit)
        {
            return warnings;
        }

        int weekYear = WeekHelper.GetWeekYear(date);
        int weekNumber = WeekHelper.GetWeekNumber(date);
        int count = GetWeekPlan(weekYear, weekNumber).Count(m => m.Recipe?.CategoryId == categoryId);

        if (count >= limit)
        {
            AddWarningOnce(warnings, category, weekYear, weekNumber, LimitReachedPercent,
                $"{category.Name} har nått 100 % av gränsen ({count} av {limit})");
        }
        else if (count * 100 >= FirstWarningPercent * limit)
        {
            AddWarningOnce(warnings, category, weekYear, weekNumber, FirstWarningPercent,
                $"{category.Name} är på 80 % av gränsen");
        }

        return warnings;
    }

    private void AddWarningOnce(List<string> warnings, Category category, int weekYear,
        int weekNumber, int percent, string message)
    {
        if (_repository.WarningIssued(category.Id, weekYear, weekNumber, percent))
        {
            return;
        }

        _repository.SaveWarning(category.Id, weekYear, weekNumber, percent);
        warnings.Add(message);
    }
}
using System.Globalization;
using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Räknar om mängder till ett annat antal portioner och formaterar dem för visning.
/// </summary>
public class RecipeCalculator : IRecipeCalculator
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    public List<Ingredient> ScaleIngredients(Recipe recipe, int servings)
    {
        if (servings <= 0)
            throw new ArgumentException("Antal portioner måste vara större än noll.");
        if (recipe.Servings <= 0)
            throw new ArgumentException("Receptet saknar giltigt antal portioner.");

        decimal factor = (decimal)servings / recipe.Servings;

        // Nya objekt, så att receptets egna ingredienser inte ändras.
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
    }

    public string FormatAmount(decimal amount, string unit)
    {
        decimal rounded = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        return $"{rounded.ToString("0.##", Swedish)} {unit}".TrimEnd();
    }
}
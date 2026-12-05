
using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Bygger en inköpslista. Samma ingrediens med samma enhet summeras till en rad.
/// </summary>
public static class ShoppingListBuilder
{
    public static List<ShoppingListItem> Build(IEnumerable<Ingredient> ingredients)
    {
        return ingredients
            .GroupBy(ingredient => new
            {
                Name = NormalizeSpaces(ingredient.Name).ToUpperInvariant(),
                // Unit = NormalizeSpaces(ingredient.Unit)
                Unit = NormalizeSpaces(ingredient.Unit).ToUpperInvariant()
            })
            .Select(group => new ShoppingListItem
            {
                Name = NormalizeSpaces(group.First().Name),
                Unit = NormalizeSpaces(group.First().Unit),
                Amount = group.Sum(ingredient => ingredient.Amount)
            })
            .ToList();
    }

    private static string NormalizeSpaces(string value)
    {
        return string.Join(" ",
            value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}

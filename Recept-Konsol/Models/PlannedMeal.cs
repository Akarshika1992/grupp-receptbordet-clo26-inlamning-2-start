namespace Recept.Models;

/// <summary>
/// Ett recept som är inplanerat en viss dag i veckoplanen.
/// </summary>
public class PlannedMeal
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
}
using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Kontraktet mellan gränssnittet och datalagret. Menyn känner bara till det här interfacet,
/// så att databasen kan bytas utan att röra menyn.
/// </summary>
public interface IRecipeRepository
{
    List<Recipe> GetAllRecipes();
    Recipe? GetRecipe(int id);
    void AddRecipe(Recipe recipe);
    void DeleteRecipe(int id);
    List<Recipe> SearchByIngredient(string ingredientName);

    List<Chef> GetAllChefs();
    void AddChef(Chef chef);

    List<Category> GetAllCategories();
    Category? GetCategory(int id);
    Category? GetCategoryByName(string name);
    void AddCategory(Category category);
    void SetCategoryLimit(int categoryId, int maxPerWeek);

    /// <summary>Flyttar recepten till en annan kategori och tar bort kategorin, i ett enda steg.</summary>
    void MoveRecipesAndDeleteCategory(int categoryId, int targetCategoryId);
}
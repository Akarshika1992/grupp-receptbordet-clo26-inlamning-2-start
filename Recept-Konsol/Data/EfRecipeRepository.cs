using Microsoft.EntityFrameworkCore;
using Recept.Models;
using Recept.Services;

namespace Recept.Data;

/// <summary>
/// Sparar och hämtar recept, kockar och kategorier i databasen via EF Core.
/// </summary>
public class EfRecipeRepository : IRecipeRepository
{
    private readonly DbContextOptions<ReceptDbContext> _options;

    public EfRecipeRepository(DbContextOptions<ReceptDbContext> options)
    {
        _options = options;
    }

    public List<Recipe> GetAllRecipes()
    {
        // Ett kort databasbesök per anrop, så att inget gammalt data ligger kvar i minnet.
        using var db = new ReceptDbContext(_options);
        return WithDetails(db).OrderBy(r => r.Id).ToList();
    }

    public Recipe? GetRecipe(int id)
    {
        using var db = new ReceptDbContext(_options);
        return WithDetails(db).FirstOrDefault(r => r.Id == id);
    }

    public void AddRecipe(Recipe recipe)
    {
        using var db = new ReceptDbContext(_options);

        // Tills menyn frågar efter kategori hamnar nya recept i "Övrigt".
        if (recipe.CategoryId == 0)
        {
            recipe.CategoryId = db.Categories.Single(c => c.Name == Category.FallbackName).Id;
        }

        db.Recipes.Add(recipe);
        db.SaveChanges();
    }

    public void DeleteRecipe(int id)
    {
        using var db = new ReceptDbContext(_options);
        // Ingredienserna och inplanerade måltider för receptet tas bort av databasen.
        db.Recipes.Where(r => r.Id == id).ExecuteDelete();
    }

    public List<Recipe> SearchByIngredient(string ingredientName)
    {
        using var db = new ReceptDbContext(_options);
        string term = ingredientName.ToLower();
        return WithDetails(db)
            .Where(r => r.Ingredients.Any(i => i.Name.ToLower().Contains(term)))
            .ToList();
    }

    public List<Chef> GetAllChefs()
    {
        using var db = new ReceptDbContext(_options);
        return db.Chefs.OrderBy(c => c.Id).ToList();
    }

    public void AddChef(Chef chef)
    {
        using var db = new ReceptDbContext(_options);
        db.Chefs.Add(chef);
        db.SaveChanges();
    }

    public List<Category> GetAllCategories()
    {
        using var db = new ReceptDbContext(_options);
        return db.Categories.OrderBy(c => c.Id).ToList();
    }

    public Category? GetCategory(int id)
    {
        using var db = new ReceptDbContext(_options);
        return db.Categories.FirstOrDefault(c => c.Id == id);
    }

    public Category? GetCategoryByName(string name)
    {
        using var db = new ReceptDbContext(_options);
        string lowered = name.ToLower();
        return db.Categories.FirstOrDefault(c => c.Name.ToLower() == lowered);
    }

    public void AddCategory(Category category)
    {
        using var db = new ReceptDbContext(_options);
        db.Categories.Add(category);
        db.SaveChanges();
    }

    public void SetCategoryLimit(int categoryId, int maxPerWeek)
    {
        using var db = new ReceptDbContext(_options);
        db.Categories
            .Where(c => c.Id == categoryId)
            .ExecuteUpdate(s => s.SetProperty(c => c.WeeklyLimit, (int?)maxPerWeek));
    }

    public void MoveRecipesAndDeleteCategory(int categoryId, int targetCategoryId)
    {
        using var db = new ReceptDbContext(_options);

        // Båda stegen eller inget: recept får aldrig försvinna (önskemål 3).
        using var transaction = db.Database.BeginTransaction();
        db.Recipes
            .Where(r => r.CategoryId == categoryId)
            .ExecuteUpdate(s => s.SetProperty(r => r.CategoryId, targetCategoryId));
        db.Categories.Where(c => c.Id == categoryId).ExecuteDelete();
        transaction.Commit();
    }

    // Hämtar receptet tillsammans med ingredienser, kategori och kock.
    private static IQueryable<Recipe> WithDetails(ReceptDbContext db) =>
        db.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Category)
            .Include(r => r.Chef);
}
using Microsoft.EntityFrameworkCore;
using Recept.Models;
using Recept.Services;

namespace Recept.Data;

/// <summary>
/// Sparar och hämtar recept och kockar i databasen via EF Core.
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

    // Hämtar receptet tillsammans med ingredienser, kategori och kock.
    private static IQueryable<Recipe> WithDetails(ReceptDbContext db) =>
        db.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Category)
            .Include(r => r.Chef);
}
using Microsoft.EntityFrameworkCore;
using Recept.Models;

namespace Recept.Data;

/// <summary>
/// Skapar databasens tabeller vid första start och lägger in exempeldata om databasen är tom.
/// </summary>
public static class DatabaseInitializer
{
    public static void EnsureCreatedAndSeeded(DbContextOptions<ReceptDbContext> options)
    {
        using var db = new ReceptDbContext(options);

        // Skapar tabellerna om de inte finns. Gör inget om de redan finns.
        db.Database.EnsureCreated();

        // Seed bara om databasen är tom, så att data inte dubbleras vid nästa start.
        if (db.Categories.Any())
        {
            return;
        }

        var breakfast = new Category { Name = "Frukost" };
        var lunch = new Category { Name = "Lunch" };
        var dinner = new Category { Name = "Middag" };
        var dessert = new Category { Name = "Efterrätt" };
        var baking = new Category { Name = "Bakning" };
        var other = new Category { Name = Category.FallbackName };
        db.Categories.AddRange(breakfast, lunch, dinner, dessert, baking, other);

        var kim = new Chef { FirstName = "Kim" };
        db.Chefs.Add(kim);

        db.Recipes.Add(new Recipe
        {
            Name = "Pannkakor",
            Servings = 4,
            Category = dessert,
            Chef = kim,
            Ingredients =
            {
                new Ingredient { Name = "vetemjöl", Amount = 2.5m, Unit = "dl" },
                new Ingredient { Name = "mjölk", Amount = 6m, Unit = "dl" },
                new Ingredient { Name = "ägg", Amount = 3m, Unit = "st" },
                new Ingredient { Name = "salt", Amount = 0.25m, Unit = "tsk" },
            }
        });

        db.Recipes.Add(new Recipe
        {
            Name = "Tomatsoppa",
            Servings = 2,
            Category = dinner,
            Chef = kim,
            Ingredients =
            {
                new Ingredient { Name = "krossade tomater", Amount = 400m, Unit = "g" },
                new Ingredient { Name = "gul lök", Amount = 1m, Unit = "st" },
                new Ingredient { Name = "grönsaksbuljong", Amount = 3m, Unit = "dl" },
            }
        });

        db.SaveChanges();
    }
}
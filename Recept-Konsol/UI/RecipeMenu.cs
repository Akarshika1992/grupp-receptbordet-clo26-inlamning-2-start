using Recept.Models;
using Recept.Services;

namespace Recept.UI;

/// <summary>
/// Menyval för recept och kockar. Klassen sköter bara inmatning och utskrift;
/// all lagring går via IRecipeRepository och all räkning via IRecipeCalculator.
/// </summary>
public class RecipeMenu
{
    private readonly IRecipeRepository _repository;
    private readonly IRecipeCalculator _calculator;

    public RecipeMenu(IRecipeRepository repository, IRecipeCalculator calculator)
    {
        _repository = repository;
        _calculator = calculator;
    }

    public void ListRecipes()
    {
        List<Recipe> recipes = _repository.GetAllRecipes();
        if (recipes.Count == 0)
        {
            Console.WriteLine("Det finns inga recept än.");
            return;
        }

        foreach (Recipe recipe in recipes)
        {
            Console.WriteLine($"{recipe.Id}. {recipe.Name} ({recipe.Servings} portioner)");
        }
    }

    public void AddRecipe()
    {
        var recipe = new Recipe
        {
            Name = ConsoleInput.ReadRequiredText("Namn"),
            Servings = ConsoleInput.ReadInt("Antal portioner", min: 1, max: 100),
        };

        recipe.CategoryId = AskForCategory().Id;
        recipe.ChefId = AskForChefId();

        string note = ConsoleInput.ReadText("Anteckning (valfri)");
        recipe.Note = note.Length == 0 ? null : note;
        
        Console.WriteLine("Ingredienser. Lämna namnet tomt när du är klar.");
        while (true)
        {
            string name = ConsoleInput.ReadText("  Ingrediens");
            if (name.Length == 0)
            {
                break;
            }

            recipe.Ingredients.Add(new Ingredient
            {
                Name = name,
                Amount = ConsoleInput.ReadDecimal("  Mängd", min: 0),
                Unit = ConsoleInput.ReadRequiredText("  Enhet (dl, st, g ...)"),
            });
        }

        _repository.AddRecipe(recipe);
        Console.WriteLine($"Receptet \"{recipe.Name}\" är sparat.");
    }

    public void ShowRecipe()
    {
        Recipe? recipe = AskForRecipe();
        if (recipe is null)
        {
            return;
        }

        PrintRecipe(recipe, recipe.Ingredients, recipe.Servings);
    }

    public void ShowRecipeForServings()
    {
        Recipe? recipe = AskForRecipe();
        if (recipe is null)
        {
            return;
        }

        int servings = ConsoleInput.ReadInt("Antal portioner", min: 1, max: 100);
        List<Ingredient> scaled = _calculator.ScaleIngredients(recipe, servings);
        PrintRecipe(recipe, scaled, servings);
    }

    public void DeleteRecipe()
    {
        Recipe? recipe = AskForRecipe();
        if (recipe is null)
        {
            return;
        }

        // Önskemål 5: bekräfta innan något tas bort.
        if (!ConsoleInput.Confirm($"Är du säker på att du vill ta bort \"{recipe.Name}\"?"))
        {
            Console.WriteLine("Inget togs bort.");
            return;
        }

        _repository.DeleteRecipe(recipe.Id);
        Console.WriteLine($"\"{recipe.Name}\" är borttaget.");
    }

    public void SearchByIngredient()
    {
        string ingredient = ConsoleInput.ReadRequiredText("Sök på ingrediens");
        List<Recipe> hits = _repository.SearchByIngredient(ingredient);

        if (hits.Count == 0)
        {
            Console.WriteLine("Inga recept hittades.");
            return;
        }

        foreach (Recipe recipe in hits)
        {
            Console.WriteLine($"{recipe.Id}. {recipe.Name}");
        }
    }

    public void ListChefs()
    {
        foreach (Chef chef in _repository.GetAllChefs())
        {
            Console.WriteLine($"{chef.Id}. {chef.FirstName} ");
        }
    }

    public void AddChef()
    {
        // Fälten följer modellen Chef. Tar ni bort ett fält ur modellen, ta bort raden här också.
        var chef = new Chef
        {
            FirstName = ConsoleInput.ReadRequiredText("Förnamn"),
           
        };

        _repository.AddChef(chef);
        Console.WriteLine($"Kocken {chef.FirstName} är tillagd.");
    }

    private Recipe? AskForRecipe()
    {
        ListRecipes();
        int id = ConsoleInput.ReadInt("Receptets nummer", min: 1);
        Recipe? recipe = _repository.GetRecipe(id);

        if (recipe is null)
        {
            ConsoleInput.WriteWarning($"Det finns inget recept med nummer {id}.");
        }
        return recipe;
    }

        private void PrintRecipe(Recipe recipe, List<Ingredient> ingredients, int servings)
    {
        Console.WriteLine();
        Console.WriteLine($"{recipe.Name}, {servings} portioner");
        foreach (Ingredient ingredient in ingredients)
        {
            Console.WriteLine($"  {_calculator.FormatAmount(ingredient.Amount, ingredient.Unit)} {ingredient.Name}");
        }

        Console.WriteLine($"Kategori: {recipe.Category?.Name ?? "-"}");
        if (recipe.Chef is not null)
        {
            Console.WriteLine($"Kock: {recipe.Chef.FirstName}");
        }
        if (!string.IsNullOrWhiteSpace(recipe.Note))
        {
            Console.WriteLine($"Anteckning: {recipe.Note}");
        }
    }

    private Category AskForCategory()
    {
        List<Category> categories = _repository.GetAllCategories();
        foreach (Category category in categories)
        {
            Console.WriteLine($"{category.Id}. {category.Name}");
        }

        while (true)
        {
            int id = ConsoleInput.ReadInt("Kategorins nummer", min: 1);
            Category? chosen = categories.FirstOrDefault(c => c.Id == id);
            if (chosen is not null)
            {
                return chosen;
            }
            ConsoleInput.WriteWarning("Det finns ingen kategori med det numret.");
        }
    }

    private int? AskForChefId()
    {
        List<Chef> chefs = _repository.GetAllChefs();
        if (chefs.Count == 0)
        {
            Console.WriteLine("Det finns inga kockar än. Receptet sparas utan kock.");
            return null;
        }

        foreach (Chef chef in chefs)
        {
            Console.WriteLine($"{chef.Id}.{chef.FirstName}");
        }

        while (true)
        {
            int id = ConsoleInput.ReadInt("Kockens nummer (0 = ingen kock)", min: 0);
            if (id == 0)
            {
                return null;
            }
            if (chefs.Any(c => c.Id == id))
            {
                return id;
            }
            ConsoleInput.WriteWarning("Det finns ingen kock med det numret.");
        }
    }
}
            

using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Regler för kategorier. Själva sparandet sker i repositoryt.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IRecipeRepository _repository;

    public CategoryService(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public List<Category> GetAll() => _repository.GetAllCategories();

    public void Add(string name)
    {
        string trimmed = name.Trim();

        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Kategorins namn får inte vara tomt.");
        }

        if (_repository.GetCategoryByName(trimmed) is not null)
        {
            throw new ArgumentException($"Kategorin \"{trimmed}\" finns redan.");
        }

        _repository.AddCategory(new Category { Name = trimmed });
    }

    public void Delete(int categoryId)
    {
        Category category = _repository.GetCategory(categoryId)
            ?? throw new ArgumentException($"Det finns ingen kategori med nummer {categoryId}.");

        if (string.Equals(category.Name, Category.FallbackName, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Kategorin \"{Category.FallbackName}\" kan inte tas bort.");
        }

        Category fallback = _repository.GetCategoryByName(Category.FallbackName)
            ?? throw new InvalidOperationException($"Kategorin \"{Category.FallbackName}\" saknas i databasen.");

        // Recepten flyttas till "Övrigt" innan kategorin tas bort (önskemål 3).
        _repository.MoveRecipesAndDeleteCategory(categoryId, fallback.Id);
    }

    public void SetWeeklyLimit(int categoryId, int maxPerWeek)
    {
        if (maxPerWeek < 1)
        {
            throw new ArgumentException("Gränsen måste vara minst 1.");
        }

        if (_repository.GetCategory(categoryId) is null)
        {
            throw new ArgumentException($"Det finns ingen kategori med nummer {categoryId}.");
        }

        _repository.SetCategoryLimit(categoryId, maxPerWeek);
    }
}
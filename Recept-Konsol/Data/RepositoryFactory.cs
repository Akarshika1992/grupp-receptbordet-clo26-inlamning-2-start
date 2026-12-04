using Microsoft.EntityFrameworkCore;
using Recept.Services;

namespace Recept.Data;

/// <summary>
/// Factory: skapar rätt repository utifrån connectionstringen, så att Program.cs
/// inte behöver känna till databasklasserna.
/// </summary>
public static class RepositoryFactory
{
    public static IRecipeRepository Create(string? connectionString)
    {
        // Vakt: stanna tidigt med ett tydligt meddelande om hemligheten saknas.
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("DB_CONNECTION saknas. Se README, avsnittet om user-secrets.");
        }

        var options = new DbContextOptionsBuilder<ReceptDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        DatabaseInitializer.EnsureCreatedAndSeeded(options);
        return new EfRecipeRepository(options);
    }
}
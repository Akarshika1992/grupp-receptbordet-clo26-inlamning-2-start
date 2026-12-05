using Microsoft.EntityFrameworkCore;
using Recept.Models;

namespace Recept.Data;

/// <summary>
/// Beskriver för EF Core vilka tabeller databasen ska ha och hur de hänger ihop.
/// </summary>
public class ReceptDbContext : DbContext
{
    public ReceptDbContext(DbContextOptions<ReceptDbContext> options) : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Chef> Chefs => Set<Chef>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PlannedMeal> PlannedMeals => Set<PlannedMeal>();
    public DbSet<IssuedWarning> IssuedWarnings => Set<IssuedWarning>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Två kategorier med samma namn ska inte kunna finnas.
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // Databasen får inte radera recept i smyg när en kategori tas bort.
        // Tjänsten flyttar recepten till "Övrigt" först (önskemål 3).
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Category)
            .WithMany()
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Tas en kock bort behålls receptet, utan kock.
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Chef)
            .WithMany()
            .HasForeignKey(r => r.ChefId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Samma varning för samma kategori, vecka och nivå sparas bara en gång.
        modelBuilder.Entity<IssuedWarning>()
            .HasIndex(w => new { w.CategoryId, w.WeekYear, w.WeekNumber, w.Percent })
            .IsUnique();
    }
}
using Microsoft.EntityFrameworkCore;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Context;

/// <summary>
/// Application database context using SQLite.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Step> Steps => Set<Step>();
    public DbSet<PlannedMeal> PlannedMeals => Set<PlannedMeal>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.MarmitonId).IsUnique();
            entity.Property(r => r.Title).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.HasOne(i => i.Recipe)
                  .WithMany(r => r.Ingredients)
                  .HasForeignKey(i => i.RecipeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Step>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasOne(s => s.Recipe)
                  .WithMany(r => r.Steps)
                  .HasForeignKey(s => s.RecipeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PlannedMeal>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasOne(p => p.Recipe)
                  .WithMany(r => r.PlannedMeals)
                  .HasForeignKey(p => p.RecipeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.HasIndex(f => f.RecipeId).IsUnique();
            entity.HasOne(f => f.Recipe)
                  .WithMany(r => r.Favorites)
                  .HasForeignKey(f => f.RecipeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

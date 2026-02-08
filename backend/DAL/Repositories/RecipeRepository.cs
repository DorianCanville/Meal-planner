using Microsoft.EntityFrameworkCore;
using MealPlanner.Api.DAL.Context;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Repositories;

/// <summary>
/// Repository handling recipe persistence operations.
/// </summary>
public class RecipeRepository : IRecipeRepository
{
    private readonly AppDbContext _context;

    public RecipeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Recipe?> GetByMarmitonIdAsync(string marmitonId)
    {
        return await _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Steps)
            .Include(r => r.Favorites)
            .FirstOrDefaultAsync(r => r.MarmitonId == marmitonId);
    }

    public async Task<Recipe> CreateOrUpdateAsync(Recipe recipe)
    {
        var existing = await _context.Recipes
            .Include(r => r.Ingredients)
            .Include(r => r.Steps)
            .FirstOrDefaultAsync(r => r.MarmitonId == recipe.MarmitonId);

        if (existing != null)
        {
            existing.Title = recipe.Title;
            existing.ImageUrl = recipe.ImageUrl;
            existing.Url = recipe.Url;
            existing.PrepTime = recipe.PrepTime;
            existing.CookTime = recipe.CookTime;
            existing.Servings = recipe.Servings;
            existing.Difficulty = recipe.Difficulty;
            existing.Description = recipe.Description;

            // Replace ingredients and steps
            _context.Ingredients.RemoveRange(existing.Ingredients);
            _context.Steps.RemoveRange(existing.Steps);

            foreach (var ingredient in recipe.Ingredients)
            {
                ingredient.RecipeId = existing.Id;
                _context.Ingredients.Add(ingredient);
            }

            foreach (var step in recipe.Steps)
            {
                step.RecipeId = existing.Id;
                _context.Steps.Add(step);
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();
        return recipe;
    }

    public async Task<List<Recipe>> GetFavoritesAsync()
    {
        return await _context.Recipes
            .Include(r => r.Favorites)
            .Where(r => r.Favorites.Any())
            .ToListAsync();
    }
}

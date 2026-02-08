using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Interfaces;

public interface IRecipeRepository
{
    Task<Recipe?> GetByMarmitonIdAsync(string marmitonId);
    Task<Recipe> CreateOrUpdateAsync(Recipe recipe);
    Task<List<Recipe>> GetFavoritesAsync();
}

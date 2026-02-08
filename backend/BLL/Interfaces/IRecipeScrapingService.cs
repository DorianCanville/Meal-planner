using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.BLL.Interfaces;

public interface IRecipeScrapingService
{
    Task<List<RecipeSearchResultDto>> SearchRecipesAsync(string query);
    Task<RecipeDetailDto?> GetRecipeDetailAsync(string marmitonId);
}

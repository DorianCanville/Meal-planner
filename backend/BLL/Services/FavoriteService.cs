using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.DTOs;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.BLL.Services;

/// <summary>
/// Service handling favorite recipe management.
/// </summary>
public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IRecipeScrapingService _scrapingService;

    public FavoriteService(
        IFavoriteRepository favoriteRepository,
        IRecipeRepository recipeRepository,
        IRecipeScrapingService scrapingService)
    {
        _favoriteRepository = favoriteRepository;
        _recipeRepository = recipeRepository;
        _scrapingService = scrapingService;
    }

    public async Task<FavoriteDto> AddFavoriteAsync(string marmitonId)
    {
        // Ensure recipe exists locally
        var recipe = await _recipeRepository.GetByMarmitonIdAsync(marmitonId);

        if (recipe == null)
        {
            var detail = await _scrapingService.GetRecipeDetailAsync(marmitonId);
            if (detail == null)
                throw new InvalidOperationException($"Recipe '{marmitonId}' not found on Marmiton.");

            recipe = await _recipeRepository.GetByMarmitonIdAsync(marmitonId);
            if (recipe == null)
                throw new InvalidOperationException("Failed to persist recipe.");
        }

        // Check if already a favorite
        if (await _favoriteRepository.ExistsByRecipeIdAsync(recipe.Id))
            throw new InvalidOperationException("Recipe is already in favorites.");

        var favorite = new Favorite
        {
            RecipeId = recipe.Id,
            AddedAt = DateTime.UtcNow
        };

        var saved = await _favoriteRepository.AddAsync(favorite);

        return new FavoriteDto
        {
            Id = saved.Id,
            AddedAt = saved.AddedAt,
            RecipeMarmitonId = recipe.MarmitonId,
            RecipeTitle = recipe.Title,
            RecipeImageUrl = recipe.ImageUrl
        };
    }

    public async Task<bool> RemoveFavoriteAsync(string marmitonId)
    {
        var recipe = await _recipeRepository.GetByMarmitonIdAsync(marmitonId);
        if (recipe == null) return false;

        return await _favoriteRepository.RemoveByRecipeIdAsync(recipe.Id);
    }

    public async Task<List<FavoriteDto>> GetAllFavoritesAsync()
    {
        var favorites = await _favoriteRepository.GetAllAsync();

        return favorites.Select(f => new FavoriteDto
        {
            Id = f.Id,
            AddedAt = f.AddedAt,
            RecipeMarmitonId = f.Recipe.MarmitonId,
            RecipeTitle = f.Recipe.Title,
            RecipeImageUrl = f.Recipe.ImageUrl
        }).ToList();
    }
}

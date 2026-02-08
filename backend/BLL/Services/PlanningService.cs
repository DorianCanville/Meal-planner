using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.DTOs;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.BLL.Services;

/// <summary>
/// Service handling meal planning logic.
/// Orchestrates recipe retrieval and planned meal persistence.
/// </summary>
public class PlanningService : IPlanningService
{
    private readonly IPlannedMealRepository _plannedMealRepository;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IRecipeScrapingService _scrapingService;

    public PlanningService(
        IPlannedMealRepository plannedMealRepository,
        IRecipeRepository recipeRepository,
        IRecipeScrapingService scrapingService)
    {
        _plannedMealRepository = plannedMealRepository;
        _recipeRepository = recipeRepository;
        _scrapingService = scrapingService;
    }

    public async Task<PlannedMealDto> AddPlannedMealAsync(CreatePlannedMealDto dto)
    {
        // Ensure recipe exists in DB (scrape if needed)
        var recipe = await _recipeRepository.GetByMarmitonIdAsync(dto.MarmitonId);

        if (recipe == null)
        {
            // Scrape the recipe to persist it before planning
            var detail = await _scrapingService.GetRecipeDetailAsync(dto.MarmitonId);
            if (detail == null)
                throw new InvalidOperationException($"Recipe with Marmiton ID '{dto.MarmitonId}' not found.");

            recipe = await _recipeRepository.GetByMarmitonIdAsync(dto.MarmitonId);
            if (recipe == null)
                throw new InvalidOperationException("Failed to persist recipe.");
        }

        if (!Enum.TryParse<MealType>(dto.MealType, true, out var mealType))
            throw new ArgumentException($"Invalid meal type: '{dto.MealType}'.");

        var plannedMeal = new PlannedMeal
        {
            Date = dto.Date.Date,
            MealType = mealType,
            RecipeId = recipe.Id
        };

        var saved = await _plannedMealRepository.AddAsync(plannedMeal);

        return new PlannedMealDto
        {
            Id = saved.Id,
            Date = saved.Date,
            MealType = saved.MealType.ToString(),
            RecipeMarmitonId = recipe.MarmitonId,
            RecipeTitle = recipe.Title,
            RecipeImageUrl = recipe.ImageUrl
        };
    }

    public async Task<List<PlannedMealDto>> GetPlannedMealsAsync(DateTime start, DateTime end)
    {
        var meals = await _plannedMealRepository.GetByDateRangeAsync(start, end);

        return meals.Select(m => new PlannedMealDto
        {
            Id = m.Id,
            Date = m.Date,
            MealType = m.MealType.ToString(),
            RecipeMarmitonId = m.Recipe.MarmitonId,
            RecipeTitle = m.Recipe.Title,
            RecipeImageUrl = m.Recipe.ImageUrl
        }).ToList();
    }

    public async Task<bool> RemovePlannedMealAsync(int id)
    {
        return await _plannedMealRepository.DeleteAsync(id);
    }
}

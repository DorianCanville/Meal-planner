using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.BLL.Services;

/// <summary>
/// Service responsible for generating consolidated shopping lists
/// from planned meals over a given date range.
/// </summary>
public class ShoppingListService : IShoppingListService
{
    private readonly IPlannedMealRepository _plannedMealRepository;

    public ShoppingListService(IPlannedMealRepository plannedMealRepository)
    {
        _plannedMealRepository = plannedMealRepository;
    }

    public async Task<List<ShoppingListItemDto>> GenerateShoppingListAsync(DateTime start, DateTime end)
    {
        var meals = await _plannedMealRepository.GetByDateRangeAsync(start, end);

        // Consolidate ingredients: group by normalized name + unit, sum quantities
        var consolidated = meals
            .SelectMany(m => m.Recipe.Ingredients)
            .GroupBy(i => new
            {
                Name = NormalizeIngredientName(i.Name),
                Unit = NormalizeUnit(i.Unit)
            })
            .Select(g => new ShoppingListItemDto
            {
                Name = g.Key.Name,
                TotalQuantity = Math.Round(g.Sum(i => i.Quantity), 2),
                Unit = g.Key.Unit
            })
            .OrderBy(i => i.Name)
            .ToList();

        return consolidated;
    }

    /// <summary>
    /// Normalizes ingredient name for proper grouping.
    /// Lowercase + trim for consistent matching.
    /// </summary>
    private static string NormalizeIngredientName(string name)
    {
        return name.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Normalizes unit abbreviations for consistent grouping.
    /// </summary>
    private static string NormalizeUnit(string unit)
    {
        var normalized = unit.Trim().ToLowerInvariant();

        return normalized switch
        {
            "gramme" or "grammes" => "g",
            "kilogramme" or "kilogrammes" => "kg",
            "millilitre" or "millilitres" => "ml",
            "centilitre" or "centilitres" => "cl",
            "litre" or "litres" => "l",
            "cuillère à soupe" or "cuillères à soupe" => "cs",
            "cuillère à café" or "cuillères à café" => "cc",
            _ => normalized
        };
    }
}

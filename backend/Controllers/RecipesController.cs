using Microsoft.AspNetCore.Mvc;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.Controllers;

/// <summary>
/// Controller handling recipe search and detail endpoints.
/// Delegates all business logic to the BLL layer.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeScrapingService _scrapingService;

    public RecipesController(IRecipeScrapingService scrapingService)
    {
        _scrapingService = scrapingService;
    }

    /// <summary>
    /// Search recipes on Marmiton by query string.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<RecipeSearchResultDto>>> Search([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Search query cannot be empty.");

        var results = await _scrapingService.SearchRecipesAsync(query);
        return Ok(results);
    }

    /// <summary>
    /// Get full recipe detail by Marmiton ID.
    /// </summary>
    [HttpGet("{marmitonId}")]
    public async Task<ActionResult<RecipeDetailDto>> GetDetail(string marmitonId)
    {
        var recipe = await _scrapingService.GetRecipeDetailAsync(marmitonId);

        if (recipe == null)
            return NotFound($"Recipe '{marmitonId}' not found.");

        return Ok(recipe);
    }
}

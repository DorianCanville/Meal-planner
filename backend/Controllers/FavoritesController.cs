using Microsoft.AspNetCore.Mvc;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.Controllers;

/// <summary>
/// Controller managing recipe favorites.
/// No business logic — delegates to FavoriteService.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    /// <summary>
    /// Get all favorite recipes.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<FavoriteDto>>> GetAll()
    {
        var favorites = await _favoriteService.GetAllFavoritesAsync();
        return Ok(favorites);
    }

    /// <summary>
    /// Add a recipe to favorites by Marmiton ID.
    /// </summary>
    [HttpPost("{marmitonId}")]
    public async Task<ActionResult<FavoriteDto>> Add(string marmitonId)
    {
        try
        {
            var result = await _favoriteService.AddFavoriteAsync(marmitonId);
            return CreatedAtAction(nameof(GetAll), null, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>
    /// Remove a recipe from favorites by Marmiton ID.
    /// </summary>
    [HttpDelete("{marmitonId}")]
    public async Task<IActionResult> Remove(string marmitonId)
    {
        var removed = await _favoriteService.RemoveFavoriteAsync(marmitonId);

        if (!removed)
            return NotFound($"Favorite with Marmiton ID '{marmitonId}' not found.");

        return NoContent();
    }
}

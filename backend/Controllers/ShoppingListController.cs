using Microsoft.AspNetCore.Mvc;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.Controllers;

/// <summary>
/// Controller for shopping list generation.
/// Delegates consolidation logic to ShoppingListService.
/// </summary>
[ApiController]
[Route("api/shopping-list")]
public class ShoppingListController : ControllerBase
{
    private readonly IShoppingListService _shoppingListService;

    public ShoppingListController(IShoppingListService shoppingListService)
    {
        _shoppingListService = shoppingListService;
    }

    /// <summary>
    /// Generate a consolidated shopping list for a date range.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ShoppingListItemDto>>> GetShoppingList(
        [FromQuery] DateTime start,
        [FromQuery] DateTime end)
    {
        if (start > end)
            return BadRequest("Start date must be before end date.");

        var items = await _shoppingListService.GenerateShoppingListAsync(start, end);
        return Ok(items);
    }
}

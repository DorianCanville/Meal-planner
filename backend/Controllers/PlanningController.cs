using Microsoft.AspNetCore.Mvc;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.Controllers;

/// <summary>
/// Controller handling meal planning endpoints.
/// No business logic — delegates entirely to PlanningService.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlanningController : ControllerBase
{
    private readonly IPlanningService _planningService;

    public PlanningController(IPlanningService planningService)
    {
        _planningService = planningService;
    }

    /// <summary>
    /// Get planned meals for a date range.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<PlannedMealDto>>> GetPlanning(
        [FromQuery] DateTime start,
        [FromQuery] DateTime end)
    {
        if (start > end)
            return BadRequest("Start date must be before end date.");

        var meals = await _planningService.GetPlannedMealsAsync(start, end);
        return Ok(meals);
    }

    /// <summary>
    /// Add a recipe to the meal plan.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PlannedMealDto>> AddPlannedMeal([FromBody] CreatePlannedMealDto dto)
    {
        try
        {
            var result = await _planningService.AddPlannedMealAsync(dto);
            return CreatedAtAction(nameof(GetPlanning), null, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Remove a planned meal by ID.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemovePlannedMeal(int id)
    {
        var removed = await _planningService.RemovePlannedMealAsync(id);

        if (!removed)
            return NotFound($"Planned meal with ID {id} not found.");

        return NoContent();
    }
}

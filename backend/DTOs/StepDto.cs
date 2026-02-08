namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO representing a recipe step.
/// </summary>
public class StepDto
{
    public int Order { get; set; }
    public string Description { get; set; } = string.Empty;
}

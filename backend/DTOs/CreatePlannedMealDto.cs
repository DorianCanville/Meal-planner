namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO for creating a new planned meal.
/// </summary>
public class CreatePlannedMealDto
{
    public DateTime Date { get; set; }
    public string MealType { get; set; } = string.Empty;
    public string MarmitonId { get; set; } = string.Empty;
}

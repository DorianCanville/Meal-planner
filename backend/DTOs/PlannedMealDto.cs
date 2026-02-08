namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO for a planned meal entry in the calendar.
/// </summary>
public class PlannedMealDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string MealType { get; set; } = string.Empty;
    public string RecipeMarmitonId { get; set; } = string.Empty;
    public string RecipeTitle { get; set; } = string.Empty;
    public string RecipeImageUrl { get; set; } = string.Empty;
}

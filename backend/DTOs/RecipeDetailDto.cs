namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO returned when viewing a full recipe detail.
/// </summary>
public class RecipeDetailDto
{
    public string MarmitonId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int PrepTime { get; set; }
    public int CookTime { get; set; }
    public int Servings { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }

    public List<IngredientDto> Ingredients { get; set; } = new();
    public List<StepDto> Steps { get; set; } = new();
}

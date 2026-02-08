namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO returned when searching for recipes.
/// </summary>
public class RecipeSearchResultDto
{
    public string MarmitonId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int PrepTime { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
}

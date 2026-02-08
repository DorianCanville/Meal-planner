namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO for a favorite recipe entry.
/// </summary>
public class FavoriteDto
{
    public int Id { get; set; }
    public DateTime AddedAt { get; set; }
    public string RecipeMarmitonId { get; set; } = string.Empty;
    public string RecipeTitle { get; set; } = string.Empty;
    public string RecipeImageUrl { get; set; } = string.Empty;
}

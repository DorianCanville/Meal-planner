namespace MealPlanner.Api.Models;

/// <summary>
/// Represents a user's favorite recipe.
/// </summary>
public class Favorite
{
    public int Id { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}

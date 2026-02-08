namespace MealPlanner.Api.Models;

/// <summary>
/// Represents a step in a recipe's instructions.
/// </summary>
public class Step
{
    public int Id { get; set; }
    public int Order { get; set; }
    public string Description { get; set; } = string.Empty;

    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}

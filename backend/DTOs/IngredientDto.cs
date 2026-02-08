namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO representing a recipe ingredient.
/// </summary>
public class IngredientDto
{
    public string Name { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}

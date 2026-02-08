namespace MealPlanner.Api.DTOs;

/// <summary>
/// DTO representing a consolidated shopping list item.
/// Ingredients are grouped and quantities summed across planned meals.
/// </summary>
public class ShoppingListItemDto
{
    public string Name { get; set; } = string.Empty;
    public double TotalQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}

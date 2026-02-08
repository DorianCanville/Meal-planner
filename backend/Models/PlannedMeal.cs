namespace MealPlanner.Api.Models;

/// <summary>
/// Represents a recipe planned for a specific date and meal type.
/// </summary>
public class PlannedMeal
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public MealType MealType { get; set; }

    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}

public enum MealType
{
    Breakfast = 0,
    Lunch = 1,
    Dinner = 2,
    Snack = 3
}

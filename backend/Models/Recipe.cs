namespace MealPlanner.Api.Models;

/// <summary>
/// Represents a recipe scraped from Marmiton.
/// </summary>
public class Recipe
{
    public int Id { get; set; }
    public string MarmitonId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int PrepTime { get; set; }
    public int CookTime { get; set; }
    public int Servings { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    public ICollection<Step> Steps { get; set; } = new List<Step>();
    public ICollection<PlannedMeal> PlannedMeals { get; set; } = new List<PlannedMeal>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

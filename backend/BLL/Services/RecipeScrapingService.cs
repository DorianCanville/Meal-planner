using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.DTOs;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.BLL.Services;

/// <summary>
/// Service responsible for scraping recipes from Marmiton.
/// Handles search results parsing and full recipe detail extraction.
/// </summary>
public class RecipeScrapingService : IRecipeScrapingService
{
    private const string MARMITON_SEARCH_URL = "https://www.marmiton.org/recettes/recherche.aspx?aqt=";
    private const string MARMITON_BASE_URL = "https://www.marmiton.org";

    private readonly HttpClient _httpClient;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IFavoriteRepository _favoriteRepository;

    public RecipeScrapingService(
        HttpClient httpClient,
        IRecipeRepository recipeRepository,
        IFavoriteRepository favoriteRepository)
    {
        _httpClient = httpClient;
        _recipeRepository = recipeRepository;
        _favoriteRepository = favoriteRepository;
    }

    public async Task<List<RecipeSearchResultDto>> SearchRecipesAsync(string query)
    {
        var encodedQuery = WebUtility.UrlEncode(query);
        var url = $"{MARMITON_SEARCH_URL}{encodedQuery}";

        var html = await _httpClient.GetStringAsync(url);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var results = new List<RecipeSearchResultDto>();

        // Parse search result cards from Marmiton
        var recipeCards = doc.DocumentNode.SelectNodes(
            "//div[contains(@class, 'recipe-card')]") ?? Enumerable.Empty<HtmlNode>().ToList();

        foreach (var card in recipeCards)
        {
            var linkNode = card.SelectSingleNode(".//a[contains(@class, 'recipe-card-link')]");
            if (linkNode == null) continue;

            var href = linkNode.GetAttributeValue("href", "");
            var marmitonId = ExtractMarmitonId(href);
            if (string.IsNullOrEmpty(marmitonId)) continue;

            var titleNode = card.SelectSingleNode(".//h4") ?? card.SelectSingleNode(".//h3");
            var title = titleNode?.InnerText.Trim() ?? "";

            var imgNode = card.SelectSingleNode(".//img");
            var imageUrl = imgNode?.GetAttributeValue("src", "")
                        ?? imgNode?.GetAttributeValue("data-src", "") ?? "";

            var prepTimeNode = card.SelectSingleNode(".//*[contains(@class, 'recipe-card__duration')]");
            var prepTimeText = prepTimeNode?.InnerText.Trim() ?? "";
            var prepTime = ParseDuration(prepTimeText);

            var difficultyNode = card.SelectSingleNode(".//*[contains(@class, 'recipe-card__difficulty')]");
            var difficulty = difficultyNode?.InnerText.Trim() ?? "";

            // Check if this recipe is a favorite
            var existingRecipe = await _recipeRepository.GetByMarmitonIdAsync(marmitonId);
            var isFavorite = existingRecipe != null
                && await _favoriteRepository.ExistsByRecipeIdAsync(existingRecipe.Id);

            results.Add(new RecipeSearchResultDto
            {
                MarmitonId = marmitonId,
                Title = WebUtility.HtmlDecode(title),
                ImageUrl = imageUrl,
                Url = href.StartsWith("http") ? href : $"{MARMITON_BASE_URL}{href}",
                PrepTime = prepTime,
                Difficulty = difficulty,
                IsFavorite = isFavorite
            });
        }

        return results;
    }

    public async Task<RecipeDetailDto?> GetRecipeDetailAsync(string marmitonId)
    {
        // Try to get from DB first
        var existing = await _recipeRepository.GetByMarmitonIdAsync(marmitonId);

        // Scrape fresh data from Marmiton
        var url = $"{MARMITON_BASE_URL}/recettes/recette_{marmitonId}.aspx";
        string html;

        try
        {
            html = await _httpClient.GetStringAsync(url);
        }
        catch (HttpRequestException)
        {
            // If scraping fails, return cached version if available
            if (existing != null)
                return MapToDetailDto(existing);
            return null;
        }

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var recipe = ParseRecipeDetail(doc, marmitonId, url);
        if (recipe == null) return null;

        // Persist the scraped recipe
        var saved = await _recipeRepository.CreateOrUpdateAsync(recipe);

        var isFavorite = await _favoriteRepository.ExistsByRecipeIdAsync(saved.Id);

        var dto = MapToDetailDto(saved);
        dto.IsFavorite = isFavorite;
        return dto;
    }

    private Recipe? ParseRecipeDetail(HtmlDocument doc, string marmitonId, string url)
    {
        var titleNode = doc.DocumentNode.SelectSingleNode("//h1");
        if (titleNode == null) return null;

        var title = WebUtility.HtmlDecode(titleNode.InnerText.Trim());

        var imgNode = doc.DocumentNode.SelectSingleNode(
            "//div[contains(@class, 'recipe-media')]//img")
            ?? doc.DocumentNode.SelectSingleNode("//img[contains(@class, 'recipe-media')]");
        var imageUrl = imgNode?.GetAttributeValue("src", "")
                    ?? imgNode?.GetAttributeValue("data-src", "") ?? "";

        var descNode = doc.DocumentNode.SelectSingleNode(
            "//div[contains(@class, 'recipe-info__description')]//p");
        var description = WebUtility.HtmlDecode(descNode?.InnerText.Trim() ?? "");

        // Parse timing info
        var prepTime = ExtractTime(doc, "prep");
        var cookTime = ExtractTime(doc, "cook");

        // Parse servings
        var servingsNode = doc.DocumentNode.SelectSingleNode(
            "//*[contains(@class, 'recipe-infos__quantity')]");
        var servingsText = servingsNode?.InnerText.Trim() ?? "4";
        var servings = ParseNumber(servingsText, 4);

        // Parse difficulty
        var difficultyNode = doc.DocumentNode.SelectSingleNode(
            "//*[contains(@class, 'recipe-infos__difficulty')]");
        var difficulty = difficultyNode?.InnerText.Trim() ?? "";

        // Parse ingredients
        var ingredients = ParseIngredients(doc);

        // Parse steps
        var steps = ParseSteps(doc);

        return new Recipe
        {
            MarmitonId = marmitonId,
            Title = title,
            ImageUrl = imageUrl,
            Url = url,
            PrepTime = prepTime,
            CookTime = cookTime,
            Servings = servings,
            Difficulty = difficulty,
            Description = description,
            Ingredients = ingredients,
            Steps = steps
        };
    }

    private List<Ingredient> ParseIngredients(HtmlDocument doc)
    {
        var ingredients = new List<Ingredient>();

        var ingredientNodes = doc.DocumentNode.SelectNodes(
            "//ul[contains(@class, 'recipe-ingredients__list')]//li")
            ?? doc.DocumentNode.SelectNodes(
            "//div[contains(@class, 'ingredient')]");

        if (ingredientNodes == null) return ingredients;

        foreach (var node in ingredientNodes)
        {
            var text = WebUtility.HtmlDecode(node.InnerText.Trim());
            if (string.IsNullOrWhiteSpace(text)) continue;

            var (quantity, unit, name) = ParseIngredientText(text);

            ingredients.Add(new Ingredient
            {
                Name = name,
                Quantity = quantity,
                Unit = unit
            });
        }

        return ingredients;
    }

    private List<Step> ParseSteps(HtmlDocument doc)
    {
        var steps = new List<Step>();

        var stepNodes = doc.DocumentNode.SelectNodes(
            "//div[contains(@class, 'recipe-preparation__list')]//p")
            ?? doc.DocumentNode.SelectNodes(
            "//ol[contains(@class, 'recipe-steps')]//li");

        if (stepNodes == null) return steps;

        for (int i = 0; i < stepNodes.Count; i++)
        {
            var text = WebUtility.HtmlDecode(stepNodes[i].InnerText.Trim());
            if (string.IsNullOrWhiteSpace(text)) continue;

            steps.Add(new Step
            {
                Order = i + 1,
                Description = text
            });
        }

        return steps;
    }

    /// <summary>
    /// Extracts the marmiton recipe ID from a URL like /recettes/recette_12345.aspx
    /// </summary>
    private static string ExtractMarmitonId(string href)
    {
        var match = Regex.Match(href, @"recette_(\d+)");
        return match.Success ? match.Groups[1].Value : "";
    }

    /// <summary>
    /// Parses a duration string like "25 min" into minutes.
    /// </summary>
    private static int ParseDuration(string text)
    {
        var match = Regex.Match(text, @"(\d+)\s*(h|min)");
        if (!match.Success) return 0;

        var value = int.Parse(match.Groups[1].Value);
        return match.Groups[2].Value == "h" ? value * 60 : value;
    }

    private static int ExtractTime(HtmlDocument doc, string type)
    {
        var node = doc.DocumentNode.SelectSingleNode(
            $"//*[contains(@class, 'recipe-infos__{type}-time')]");
        return node != null ? ParseDuration(node.InnerText) : 0;
    }

    private static int ParseNumber(string text, int defaultValue)
    {
        var match = Regex.Match(text, @"(\d+)");
        return match.Success ? int.Parse(match.Groups[1].Value) : defaultValue;
    }

    /// <summary>
    /// Parses ingredient text into quantity, unit, and name components.
    /// Example: "200 g de farine" -> (200, "g", "farine")
    /// </summary>
    private static (double quantity, string unit, string name) ParseIngredientText(string text)
    {
        var match = Regex.Match(text, @"^([\d,./]+)\s*(g|kg|ml|cl|l|cs|cc|pincée|sachet)?\s*(?:de\s+|d')?(.+)$",
            RegexOptions.IgnoreCase);

        if (match.Success)
        {
            var quantityStr = match.Groups[1].Value.Replace(",", ".").Replace("/", ".");
            double.TryParse(quantityStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var quantity);

            return (quantity, match.Groups[2].Value.Trim(), match.Groups[3].Value.Trim());
        }

        return (0, "", text);
    }

    private static RecipeDetailDto MapToDetailDto(Recipe recipe)
    {
        return new RecipeDetailDto
        {
            MarmitonId = recipe.MarmitonId,
            Title = recipe.Title,
            ImageUrl = recipe.ImageUrl,
            Url = recipe.Url,
            PrepTime = recipe.PrepTime,
            CookTime = recipe.CookTime,
            Servings = recipe.Servings,
            Difficulty = recipe.Difficulty,
            Description = recipe.Description,
            Ingredients = recipe.Ingredients.Select(i => new IngredientDto
            {
                Name = i.Name,
                Quantity = i.Quantity,
                Unit = i.Unit
            }).ToList(),
            Steps = recipe.Steps.OrderBy(s => s.Order).Select(s => new StepDto
            {
                Order = s.Order,
                Description = s.Description
            }).ToList()
        };
    }
}

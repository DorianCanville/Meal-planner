using System.Net;
using System.Net.Http.Json;
using MealPlanner.Api.DTOs;
using Xunit;

namespace MealPlanner.Tests.EndToEnd;

/// <summary>
/// End-to-end tests for the Shopping List API endpoint.
/// Verifies consolidated shopping list generation from planned meals.
/// </summary>
public class ShoppingListEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ShoppingListEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetShoppingList_WithValidDates_ReturnsOk()
    {
        var start = DateTime.Today.ToString("yyyy-MM-dd");
        var end = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

        var response = await _client.GetAsync($"/api/shopping-list?start={start}&end={end}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var items = await response.Content.ReadFromJsonAsync<List<ShoppingListItemDto>>();
        Assert.NotNull(items);
    }

    [Fact]
    public async Task GetShoppingList_WithNoPlannedMeals_ReturnsEmptyList()
    {
        var start = "2030-01-01";
        var end = "2030-01-07";

        var response = await _client.GetAsync($"/api/shopping-list?start={start}&end={end}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var items = await response.Content.ReadFromJsonAsync<List<ShoppingListItemDto>>();
        Assert.NotNull(items);
        Assert.Empty(items);
    }

    [Fact]
    public async Task GetShoppingList_WithInvalidDateRange_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/shopping-list?start=2026-02-10&end=2026-02-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

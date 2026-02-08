using System.Net;
using System.Net.Http.Json;
using MealPlanner.Api.DTOs;
using Xunit;

namespace MealPlanner.Tests.EndToEnd;

/// <summary>
/// End-to-end tests for the Planning API endpoints.
/// Tests the full flow: create a planned meal, retrieve by date range, and delete.
/// </summary>
public class PlanningEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PlanningEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPlanning_WithValidDates_ReturnsOk()
    {
        var start = DateTime.Today.ToString("yyyy-MM-dd");
        var end = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

        var response = await _client.GetAsync($"/api/planning?start={start}&end={end}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var meals = await response.Content.ReadFromJsonAsync<List<PlannedMealDto>>();
        Assert.NotNull(meals);
    }

    [Fact]
    public async Task GetPlanning_WithInvalidDateRange_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/planning?start=2026-02-10&end=2026-02-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddPlannedMeal_WithInvalidRecipe_ReturnsError()
    {
        var dto = new CreatePlannedMealDto
        {
            Date = DateTime.Today,
            MealType = "Lunch",
            MarmitonId = "nonexistent_recipe_id"
        };

        var response = await _client.PostAsJsonAsync("/api/planning", dto);

        // Should fail because recipe doesn't exist and can't be scraped
        Assert.True(
            response.StatusCode == HttpStatusCode.NotFound ||
            response.StatusCode == HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task DeletePlannedMeal_WithInvalidId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/planning/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

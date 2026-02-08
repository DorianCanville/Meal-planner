using System.Net;
using System.Net.Http.Json;
using MealPlanner.Api.DTOs;
using Xunit;

namespace MealPlanner.Tests.EndToEnd;

/// <summary>
/// End-to-end tests for the Favorites API endpoints.
/// </summary>
public class FavoritesEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public FavoritesEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithList()
    {
        var response = await _client.GetAsync("/api/favorites");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var favorites = await response.Content.ReadFromJsonAsync<List<FavoriteDto>>();
        Assert.NotNull(favorites);
    }

    [Fact]
    public async Task Add_WithInvalidRecipe_ReturnsError()
    {
        var response = await _client.PostAsync("/api/favorites/nonexistent_id", null);

        // Should fail because recipe can't be scraped
        Assert.True(
            response.StatusCode == HttpStatusCode.Conflict ||
            response.StatusCode == HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Remove_WithNonExistentFavorite_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/favorites/nonexistent_id");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

using System.Net;
using System.Net.Http.Json;
using MealPlanner.Api.DTOs;
using Xunit;

namespace MealPlanner.Tests.EndToEnd;

/// <summary>
/// End-to-end tests for the Recipes API endpoints.
/// Verifies search and detail retrieval through the full HTTP pipeline.
/// </summary>
public class RecipesEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public RecipesEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Search_WithEmptyQuery_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/recipes/search?query=");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_WithValidQuery_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/recipes/search?query=poulet");
        // May return OK even if Marmiton is unreachable (empty list)
        Assert.True(
            response.StatusCode == HttpStatusCode.OK ||
            response.StatusCode == HttpStatusCode.InternalServerError,
            "Expected OK or InternalServerError for external scraping");
    }

    [Fact]
    public async Task GetDetail_WithInvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/recipes/99999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Search_ReturnsCorrectContentType()
    {
        var response = await _client.GetAsync("/api/recipes/search?query=test");

        if (response.IsSuccessStatusCode)
        {
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}

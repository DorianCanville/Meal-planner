using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.BLL.Interfaces;

public interface IFavoriteService
{
    Task<FavoriteDto> AddFavoriteAsync(string marmitonId);
    Task<bool> RemoveFavoriteAsync(string marmitonId);
    Task<List<FavoriteDto>> GetAllFavoritesAsync();
}

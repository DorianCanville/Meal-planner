using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Interfaces;

public interface IFavoriteRepository
{
    Task<Favorite> AddAsync(Favorite favorite);
    Task<bool> RemoveByRecipeIdAsync(int recipeId);
    Task<List<Favorite>> GetAllAsync();
    Task<bool> ExistsByRecipeIdAsync(int recipeId);
}

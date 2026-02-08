using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.BLL.Interfaces;

public interface IShoppingListService
{
    Task<List<ShoppingListItemDto>> GenerateShoppingListAsync(DateTime start, DateTime end);
}

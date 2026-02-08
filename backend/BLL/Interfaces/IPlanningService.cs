using MealPlanner.Api.DTOs;

namespace MealPlanner.Api.BLL.Interfaces;

public interface IPlanningService
{
    Task<PlannedMealDto> AddPlannedMealAsync(CreatePlannedMealDto dto);
    Task<List<PlannedMealDto>> GetPlannedMealsAsync(DateTime start, DateTime end);
    Task<bool> RemovePlannedMealAsync(int id);
}

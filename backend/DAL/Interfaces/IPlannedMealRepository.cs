using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Interfaces;

public interface IPlannedMealRepository
{
    Task<PlannedMeal> AddAsync(PlannedMeal plannedMeal);
    Task<List<PlannedMeal>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<bool> DeleteAsync(int id);
}

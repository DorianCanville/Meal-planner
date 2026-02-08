using Microsoft.EntityFrameworkCore;
using MealPlanner.Api.DAL.Context;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Repositories;

/// <summary>
/// Repository handling planned meal persistence operations.
/// </summary>
public class PlannedMealRepository : IPlannedMealRepository
{
    private readonly AppDbContext _context;

    public PlannedMealRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PlannedMeal> AddAsync(PlannedMeal plannedMeal)
    {
        _context.PlannedMeals.Add(plannedMeal);
        await _context.SaveChangesAsync();
        return plannedMeal;
    }

    public async Task<List<PlannedMeal>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _context.PlannedMeals
            .Include(p => p.Recipe)
                .ThenInclude(r => r.Ingredients)
            .Where(p => p.Date >= start.Date && p.Date <= end.Date)
            .OrderBy(p => p.Date)
            .ThenBy(p => p.MealType)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var meal = await _context.PlannedMeals.FindAsync(id);
        if (meal == null) return false;

        _context.PlannedMeals.Remove(meal);
        await _context.SaveChangesAsync();
        return true;
    }
}

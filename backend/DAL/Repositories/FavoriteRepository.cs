using Microsoft.EntityFrameworkCore;
using MealPlanner.Api.DAL.Context;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.Models;

namespace MealPlanner.Api.DAL.Repositories;

/// <summary>
/// Repository handling favorite persistence operations.
/// </summary>
public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Favorite> AddAsync(Favorite favorite)
    {
        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return favorite;
    }

    public async Task<bool> RemoveByRecipeIdAsync(int recipeId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.RecipeId == recipeId);

        if (favorite == null) return false;

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Favorite>> GetAllAsync()
    {
        return await _context.Favorites
            .Include(f => f.Recipe)
            .OrderByDescending(f => f.AddedAt)
            .ToListAsync();
    }

    public async Task<bool> ExistsByRecipeIdAsync(int recipeId)
    {
        return await _context.Favorites.AnyAsync(f => f.RecipeId == recipeId);
    }
}

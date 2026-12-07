using Menu.Data;
using Menu.Models;
using Microsoft.EntityFrameworkCore;

namespace Menu.Service;
public class FoodService
{
    private AppDbContext _appDbContext;
    public FoodService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<List<Food>> GetAllFoodAsync()
    {
        var foods = await _appDbContext.Food.ToListAsync();
        return foods;
    }
    public async Task<int> AddAsync(Food food)
    {
        _appDbContext.Add(food);
        var result = await _appDbContext.SaveChangesAsync();
        return result;
    }
}
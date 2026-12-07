using Menu.Service;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controllers;
public class FoodController : Controller
{
    private readonly FoodService _foodService;
    public FoodController(FoodService foodService)
    {
        _foodService = foodService;
    }
    public async Task<ActionResult> Index()
    {
        var allFood = await _foodService.GetAllFoodAsync();
        return View(allFood);
    }
}
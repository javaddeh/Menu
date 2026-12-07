using Menu.Models;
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
    
    [HttpPost]
    public async Task<IActionResult> Add(string name, string recipe)
    {
        var newFood = new Food{Name=name, Recipe=recipe};
        _foodService.AddAsync(newFood);
        return RedirectToAction("Index");
    }
}